using CVSPharmacy_Backend.Api.Response;
using CVSPharmacy_Backend.Api.Security;
using CVSPharmacy_Backend.Core.DTOs.Baja;
using CVSPharmacy_Backend.Core.Enums;
using CVSPharmacy_Backend.Core.Exceptions;
using CVSPharmacy_Backend.Services.Services;
using CVSPharmacy_Backend.Services.Validators.Baja;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace CVSPharmacy_Backend.Api.Controllers;

[ApiController]
[Authorize(Policy = PermisosFarmacia.PersonalFarmacia)]
[Route("api/expiration-writeoff-requests")]
public sealed class SolicitudesBajaController(
    SolicitudBajaService servicio, SolicitudBajaDtoValidator validador) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Listar([FromQuery] string? estado)
    {
        var resultado = await servicio.ListarAsync(FiltroOperador(), estado);
        return Ok(new ApiResponse<IReadOnlyList<SolicitudBajaRespuestaDto>>(resultado));
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> Obtener(int id)
    {
        var resultado = await servicio.ObtenerAsync(id, FiltroOperador());
        return Ok(new ApiResponse<SolicitudBajaRespuestaDto>(resultado));
    }

    [HttpPost]
    [Authorize(Roles = nameof(RoleType.Operador))]
    public async Task<IActionResult> Crear([FromBody] SolicitudBajaDto? dto)
    {
        VerificarCuerpo();
        if (dto is null) throw new BusinessException("Indique el lote y la cantidad.");
        await validador.ValidateAndThrowAsync(dto);
        var resultado = await servicio.CrearAsync(dto, User.ObtenerIdUsuario());
        return CreatedAtAction(nameof(Obtener), new { id = resultado.Id },
            new ApiResponse<SolicitudBajaRespuestaDto>(resultado));
    }

    [HttpPost("bulk")]
    [Authorize(Roles = nameof(RoleType.Operador))]
    public async Task<IActionResult> CrearTodas(
        [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] CrearEnBloqueDto? dto)
    {
        VerificarCuerpo();
        ValidarLongitud(dto?.Observacion);
        var resultado = await servicio.CrearTodasAsync(User.ObtenerIdUsuario(), dto?.Observacion);
        return CreatedAtAction(nameof(Listar), new { estado = "Pendiente" },
            new ApiResponse<IReadOnlyList<SolicitudBajaRespuestaDto>>(resultado));
    }

    [HttpPatch("{id:int}/approve")]
    [Authorize(Roles = nameof(RoleType.Administrador))]
    public async Task<IActionResult> Aprobar(int id)
    {
        var resultado = await servicio.AprobarAsync(new[] { id }, User.ObtenerIdUsuario());
        return Ok(new ApiResponse<SolicitudBajaRespuestaDto>(resultado.Single()));
    }

    [HttpPatch("bulk/approve")]
    [Authorize(Roles = nameof(RoleType.Administrador))]
    public async Task<IActionResult> AprobarEnBloque([FromBody] AprobarEnBloqueDto? dto)
    {
        VerificarCuerpo();
        if (dto?.Ids is not { Length: > 0 } ids || ids.Any(id => id <= 0) || ids.Distinct().Count() != ids.Length)
            throw new BusinessException("Indique IDs de solicitudes válidos y sin duplicados.");

        var resultado = await servicio.AprobarAsync(ids, User.ObtenerIdUsuario());
        return Ok(new ApiResponse<IReadOnlyList<SolicitudBajaRespuestaDto>>(resultado));
    }

    [HttpPatch("{id:int}/reject")]
    [Authorize(Roles = nameof(RoleType.Administrador))]
    public async Task<IActionResult> Rechazar(int id, [FromBody] MotivoBajaDto? dto)
    {
        VerificarCuerpo();
        if (string.IsNullOrWhiteSpace(dto?.Motivo)) throw new BusinessException("Indique el motivo del rechazo.");
        ValidarLongitud(dto.Motivo);
        var resultado = await servicio.RechazarAsync(id, User.ObtenerIdUsuario(), dto.Motivo);
        return Ok(new ApiResponse<SolicitudBajaRespuestaDto>(resultado));
    }

    [HttpPatch("{id:int}/cancel")]
    [Authorize(Roles = nameof(RoleType.Operador))]
    public async Task<IActionResult> Cancelar(int id,
        [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] MotivoBajaDto? dto)
    {
        VerificarCuerpo();
        ValidarLongitud(dto?.Motivo);
        var resultado = await servicio.CancelarAsync(id, User.ObtenerIdUsuario(), dto?.Motivo);
        return Ok(new ApiResponse<SolicitudBajaRespuestaDto>(resultado));
    }

    private int? FiltroOperador() =>
        User.IsInRole(nameof(RoleType.Administrador)) ? null : User.ObtenerIdUsuario();

    private void VerificarCuerpo()
    {
        if (!ModelState.IsValid) throw new BusinessException("Revise el cuerpo de la solicitud.");
    }

    private static void ValidarLongitud(string? texto)
    {
        if (texto?.Trim().Length > 255) throw new BusinessException("El texto admite hasta 255 caracteres.");
    }

    public sealed record CrearEnBloqueDto(string? Observacion);
    public sealed record AprobarEnBloqueDto(int[]? Ids);
    public sealed record MotivoBajaDto(string? Motivo);
}
