namespace CVSPharmacy_Backend.Core.CustomEntities;

public class LoteFefo
{
    public int LoteId { get; set; }
    public string NumeroLote { get; set; } = string.Empty;
    public DateTime FechaVencimiento { get; set; }
    public int CantidadDisponible { get; set; }
    public int? CantidadAsignada { get; set; }
}
