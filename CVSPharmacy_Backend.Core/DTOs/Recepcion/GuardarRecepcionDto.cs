namespace CVSPharmacy_Backend.Core.DTOs.Recepcion;

public class GuardarRecepcionDto
{
    public string? NroRemision { get; set; }
    public string? Observaciones { get; set; }
    public List<LoteRecibidoDto> Items { get; set; } = new();
}
