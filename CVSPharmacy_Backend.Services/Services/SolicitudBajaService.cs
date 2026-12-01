using System.Net;
using CVSPharmacy_Backend.Core.DTOs.Baja;
using CVSPharmacy_Backend.Core.Entities;
using CVSPharmacy_Backend.Core.Exceptions;
using CVSPharmacy_Backend.Core.Interfaces;

namespace CVSPharmacy_Backend.Services.Services;

public sealed class SolicitudBajaService(IUnitOfWork trabajo, ISolicitudBajaRepository solicitudes)
{
    private const string Pendiente = "Pendiente";
    private const string Aprobada = "Aprobada";
    private const string Rechazada = "Rechazada";
    private const string Cancelada = "Cancelada";

    public async Task<IReadOnlyList<SolicitudBajaRespuestaDto>> ListarAsync(int? operadorId, string? estado)
    {
        var resultado = await solicitudes.ListarAsync(operadorId, estado, null);
        return resultado.Select(Respuesta).ToArray();
    }

    public async Task<SolicitudBajaRespuestaDto> ObtenerAsync(int id, int? operadorId)
    {
        var resultado = await solicitudes.ListarAsync(operadorId, null, id);
        return Respuesta(resultado.SingleOrDefault()
            ?? throw new BusinessException("Solicitud no encontrada.", HttpStatusCode.NotFound));
    }

    public Task<SolicitudBajaRespuestaDto> CrearAsync(SolicitudBajaDto dto, int operadorId) =>
        trabajo.EjecutarEnTransaccionAsync(async () =>
        {
            var lote = await BloquearLoteAsync(dto.LoteId);
            if (lote.FechaVencimiento >= DateOnly.FromDateTime(DateTime.Today))
                throw new BusinessException("El lote todavía está vigente.", HttpStatusCode.UnprocessableEntity);

            var libres = lote.CantidadDisponible - await solicitudes.ContarUnidadesPendientesAsync(lote.Id);
            if (dto.Cantidad <= 0 || dto.Cantidad > libres)
                throw new BusinessException(
                    "La cantidad debe ser positiva y no superar las unidades libres.", HttpStatusCode.UnprocessableEntity);

            var solicitud = NuevaSolicitud(lote, dto.Cantidad, operadorId, dto.Observacion);
            await solicitudes.Add(solicitud);
            await trabajo.SaveChangesAsync();
            return Respuesta(solicitud);
        });

    public Task<IReadOnlyList<SolicitudBajaRespuestaDto>> CrearTodasAsync(int operadorId, string? observacion) =>
        trabajo.EjecutarEnTransaccionAsync<IReadOnlyList<SolicitudBajaRespuestaDto>>(async () =>
        {
            var creadas = new List<SolicitudesBaja>();
            foreach (var lote in await solicitudes.BloquearVencidosConStockAsync())
            {
                var libres = lote.CantidadDisponible - await solicitudes.ContarUnidadesPendientesAsync(lote.Id);
                if (libres <= 0) continue;

                var solicitud = NuevaSolicitud(lote, libres, operadorId, observacion);
                await solicitudes.Add(solicitud);
                creadas.Add(solicitud);
            }

            if (creadas.Count == 0)
                throw new BusinessException("No hay lotes vencidos con unidades libres.", HttpStatusCode.Conflict);

            await trabajo.SaveChangesAsync();
            return creadas.Select(Respuesta).ToArray();
        });

    public Task<IReadOnlyList<SolicitudBajaRespuestaDto>> AprobarAsync(
        IReadOnlyCollection<int> ids, int administradorId) =>
        trabajo.EjecutarEnTransaccionAsync<IReadOnlyList<SolicitudBajaRespuestaDto>>(async () =>
        {
            var pendientes = new List<SolicitudesBaja>(ids.Count);
            foreach (var id in ids.Order())
            {
                var solicitud = await BloquearSolicitudAsync(id);
                VerificarPendiente(solicitud);
                pendientes.Add(solicitud);
            }

            foreach (var grupo in pendientes.GroupBy(s => s.LoteId).OrderBy(g => g.Key))
            {
                var lote = await BloquearLoteAsync(grupo.Key);
                if (lote.FechaVencimiento >= DateOnly.FromDateTime(DateTime.Today)
                    || grupo.Sum(s => (long)s.Cantidad) > lote.CantidadDisponible)
                    throw new BusinessException(
                        $"El lote {lote.Id} ya no cumple las condiciones de baja.", HttpStatusCode.Conflict);

                foreach (var solicitud in grupo)
                    await RegistrarSalidaAsync(solicitud, lote, administradorId);
            }

            return pendientes.Select(Respuesta).ToArray();
        });

    public Task<SolicitudBajaRespuestaDto> RechazarAsync(int id, int administradorId, string motivo) =>
        CerrarSinSalidaAsync(id, administradorId, Rechazada, motivo);

    public Task<SolicitudBajaRespuestaDto> CancelarAsync(int id, int operadorId, string? motivo) =>
        CerrarSinSalidaAsync(id, operadorId, Cancelada, motivo);

    private Task<SolicitudBajaRespuestaDto> CerrarSinSalidaAsync(int id, int usuarioId, string estado, string? motivo) =>
        trabajo.EjecutarEnTransaccionAsync(async () =>
        {
            var solicitud = await BloquearSolicitudAsync(id);
            if (estado == Cancelada && solicitud.SolicitadoPor != usuarioId)
                throw new BusinessException("Solo el solicitante puede cancelar.", HttpStatusCode.Forbidden);

            VerificarPendiente(solicitud);
            solicitud.Lote = await BloquearLoteAsync(solicitud.LoteId);
            Resolver(solicitud, usuarioId, estado, motivo?.Trim());
            await trabajo.SaveChangesAsync();
            return Respuesta(solicitud);
        });

    private async Task RegistrarSalidaAsync(SolicitudesBaja solicitud, Lote lote, int administradorId)
    {
        var inicial = lote.CantidadDisponible;
        var esperado = inicial - solicitud.Cantidad;
        var salida = new SalidasInventario
        {
            UsuarioId = administradorId,
            FechaSalida = DateTime.UtcNow,
            Motivo = "Baja por vencimiento",
            Observaciones = solicitud.Observacion
        };
        salida.DetalleSalida.Add(new DetalleSalida { LoteId = lote.Id, Cantidad = solicitud.Cantidad });
        await trabajo.SalidaRepository.Add(salida);
        await trabajo.SaveChangesAsync();

        // El script original descuenta al insertar el detalle, pero algunos esquemas no tienen ese disparador.
        await solicitudes.RecargarLoteAsync(lote);
        if (lote.CantidadDisponible == inicial)
            lote.CantidadDisponible = esperado;
        else if (lote.CantidadDisponible != esperado)
            throw new BusinessException("El descuento del inventario no coincide con la baja.", HttpStatusCode.Conflict);

        solicitud.Lote = lote;
        solicitud.SalidaId = salida.Id;
        Resolver(solicitud, administradorId, Aprobada, null);
        await trabajo.SaveChangesAsync();
    }

    private async Task<Lote> BloquearLoteAsync(int id) =>
        await solicitudes.BloquearLoteAsync(id)
        ?? throw new BusinessException("Lote no encontrado.", HttpStatusCode.NotFound);

    private async Task<SolicitudesBaja> BloquearSolicitudAsync(int id) =>
        await solicitudes.BloquearSolicitudAsync(id)
        ?? throw new BusinessException($"Solicitud {id} no encontrada.", HttpStatusCode.NotFound);

    private static void VerificarPendiente(SolicitudesBaja solicitud)
    {
        if (solicitud.Estado != Pendiente)
            throw new BusinessException($"La solicitud {solicitud.Id} ya fue resuelta.", HttpStatusCode.Conflict);
    }

    private static SolicitudesBaja NuevaSolicitud(Lote lote, int cantidad, int operadorId, string? observacion) =>
        new()
        {
            Lote = lote, LoteId = lote.Id, Cantidad = cantidad,
            Estado = Pendiente, SolicitadoPor = operadorId,
            FechaSolicitud = DateTime.UtcNow, Observacion = observacion?.Trim()
        };

    private static void Resolver(SolicitudesBaja solicitud, int usuarioId, string estado, string? motivo)
    {
        solicitud.Estado = estado;
        solicitud.ResueltoPor = usuarioId;
        solicitud.FechaResolucion = DateTime.UtcNow;
        solicitud.MotivoResolucion = motivo;
    }

    private static SolicitudBajaRespuestaDto Respuesta(SolicitudesBaja solicitud) =>
        new(solicitud.Id, solicitud.LoteId, solicitud.Lote.ProductoId, solicitud.Lote.NumeroLote,
            solicitud.Lote.Producto?.Nombre, solicitud.Lote.FechaVencimiento, solicitud.Cantidad,
            solicitud.Estado, solicitud.SolicitadoPor, solicitud.FechaSolicitud, solicitud.Observacion,
            solicitud.ResueltoPor, solicitud.FechaResolucion, solicitud.MotivoResolucion, solicitud.SalidaId);
}
