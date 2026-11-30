namespace CVSPharmacy_Backend.Core.DTOs.Salida;

public class RegistrarSalidaDto
{
    public string Motivo { get; set; } = string.Empty;
    public string? Observaciones { get; set; }
    public List<ProductoSalidaDto> Productos { get; set; } = [];
}

public record ProductoSalidaDto(int ProductoId, int Cantidad);
