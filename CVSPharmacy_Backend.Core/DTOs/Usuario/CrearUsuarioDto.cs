namespace CVSPharmacy_Backend.Core.DTOs.Usuario;

public sealed record CrearUsuarioDto(string NombreCompleto, string Email, string Password, string Rol);
