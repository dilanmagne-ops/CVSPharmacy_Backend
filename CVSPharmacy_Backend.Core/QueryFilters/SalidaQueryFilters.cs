namespace CVSPharmacy_Backend.Core.QueryFilters;

public sealed class SalidaQueryFilters
{
    public int? ProductoId { get; set; }
    public string? Motivo { get; set; }
    public DateOnly? FechaDesde { get; set; }
    public DateOnly? FechaHasta { get; set; }
}
