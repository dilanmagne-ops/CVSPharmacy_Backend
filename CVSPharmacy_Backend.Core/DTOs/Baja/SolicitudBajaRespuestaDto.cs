namespace CVSPharmacy_Backend.Core.DTOs.Baja;

public sealed record SolicitudBajaRespuestaDto(
    int Id, int LoteId, int ProductoId, string NumeroLote, string? Producto,
    DateOnly FechaVencimiento, int Cantidad, string Estado, int SolicitadoPor,
    DateTime FechaSolicitud, string? Observacion, int? ResueltoPor,
    DateTime? FechaResolucion, string? MotivoResolucion, int? SalidaId);
