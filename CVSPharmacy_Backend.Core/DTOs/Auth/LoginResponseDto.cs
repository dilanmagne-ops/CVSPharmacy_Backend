namespace CVSPharmacy_Backend.Core.DTOs.Auth;

public sealed record LoginResponseDto(string Token, DateTime ExpiraEn, UsuarioAutenticadoDto Usuario);
