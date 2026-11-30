namespace CVSPharmacy_Backend.Core.CustomEntities;

public sealed class ResumenSalida
{
    public int Id { get; set; }
    public DateTime FechaSalida { get; set; }
    public string Motivo { get; set; } = string.Empty;
    public int UsuarioId { get; set; }
    public string Responsable { get; set; } = string.Empty;
}
