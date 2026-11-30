namespace CVSPharmacy_Backend.Core.DTOs.Auth;

public sealed record UsuarioAutenticadoDto(int Id, string NombreCompleto, string Email, string Rol);
