namespace CVSPharmacy_Backend.Core.DTOs.Usuario;

public sealed record UsuarioDto(int Id, string NombreCompleto, string Email, string Rol, bool Activo);
