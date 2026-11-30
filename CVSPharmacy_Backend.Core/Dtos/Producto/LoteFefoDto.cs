namespace CVSPharmacy_Backend.Core.DTOs.Producto;

public class LoteFefoDto
{
    public int LoteId { get; set; }
    public string NumeroLote { get; set; } = string.Empty;
    public DateOnly FechaVencimiento { get; set; }
    public int CantidadDisponible { get; set; }
    public int? CantidadAsignada { get; set; }
}
