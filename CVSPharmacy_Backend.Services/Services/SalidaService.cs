using CVSPharmacy_Backend.Core.Dtos.Salida;
using CVSPharmacy_Backend.Core.Entities;
using CVSPharmacy_Backend.Core.CustomEntities;
using CVSPharmacy_Backend.Core.Exceptions;
using System.Net;
using CVSPharmacy_Backend.Core.Interfaces;
using CVSPharmacy_Backend.Core.QueryFilters;
using CVSPharmacy_Backend.Services.Interfaces;

namespace CVSPharmacy_Backend.Services.Services;

public class SalidaService(IUnitOfWork unitOfWork, IProductoService productos) : ISalidaService
{
    public Task<IEnumerable<ResumenSalida>> GetHistorialAsync(SalidaQueryFilters filtros) =>
        unitOfWork.SalidaRepository.GetHistorialAsync(filtros);

    public async Task<SalidasInventario> GetDetalleAsync(int id) =>
        await unitOfWork.SalidaRepository.GetDetalleAsync(id)
        ?? throw new BusinessException("Salida de inventario no encontrada.", HttpStatusCode.NotFound);

    public async Task<SalidasInventario> RegistrarAsync(RegistrarSalidaDto solicitud, int usuarioId)
    {
        var items = solicitud.Productos.OrderBy(p => p.ProductoId).ToList();
        foreach (var item in items)
            await productos.GetLotesFefoAsync(item.ProductoId, new LoteFefoQueryFilters { Cantidad = item.Cantidad });

        return await unitOfWork.EjecutarEnTransaccionAsync(async () =>
        {
            var salida = new SalidasInventario
            {
                UsuarioId = usuarioId, FechaSalida = DateTime.UtcNow,
                Motivo = solicitud.Motivo, Observaciones = solicitud.Observaciones
            };
            var hoy = DateTime.Today;
            foreach (var item in items)
            {
                var lotes = await unitOfWork.SalidaRepository.BloquearLotesVigentesAsync(item.ProductoId, hoy);
                AsignacionFefo.Distribuir(lotes, item.ProductoId, item.Cantidad, l => l.CantidadDisponible,
                    (lote, cantidad) =>
                    {
                        if (cantidad == 0) return;
                        lote.CantidadDisponible -= cantidad;
                        salida.DetalleSalida.Add(new DetalleSalida { Lote = lote, LoteId = lote.Id, Cantidad = cantidad });
                    }, bajoBloqueo: true);
            }
            await unitOfWork.SalidaRepository.Add(salida);
            await unitOfWork.SaveChangesAsync();
            return salida;
        });
    }
}
