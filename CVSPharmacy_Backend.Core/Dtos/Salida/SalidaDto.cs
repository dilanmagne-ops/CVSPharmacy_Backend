namespace CVSPharmacy_Backend.Core.Dtos.Salida;

public class SalidaDto
{
    public int Id { get; set; }
    public DateTime FechaSalida { get; set; }
    public int UsuarioId { get; set; }
    public string Motivo { get; set; } = string.Empty;
    public string? Observaciones { get; set; }
    public List<DetalleSalidaDto> Detalles { get; set; } = [];
}

public class DetalleSalidaDto
{
    public int ProductoId { get; set; }
    public int LoteId { get; set; }
    public string NumeroLote { get; set; } = string.Empty;
    public int Cantidad { get; set; }
}
