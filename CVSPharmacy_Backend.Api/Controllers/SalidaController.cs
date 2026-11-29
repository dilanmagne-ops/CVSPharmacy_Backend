using AutoMapper;
using CVSPharmacy_Backend.Api.Response;
using CVSPharmacy_Backend.Api.Security;
using CVSPharmacy_Backend.Core.Dtos.Salida;
using CVSPharmacy_Backend.Core.Exceptions;
using CVSPharmacy_Backend.Services.Interfaces;
using CVSPharmacy_Backend.Services.Validators.Salida;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CVSPharmacy_Backend.Api.Controllers;

[ApiController]
[Authorize(Policy = PermisosFarmacia.PersonalFarmacia)]
[Route("api/stock-outputs")]
public class SalidaController(ISalidaService service, RegistrarSalidaValidator validator, IMapper mapper) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> Registrar([FromBody] RegistrarSalidaDto? solicitud)
    {
        if (solicitud is null || !ModelState.IsValid)
            throw new BusinessException("El cuerpo de la salida es obligatorio y debe ser válido.");

        await validator.ValidateAndThrowAsync(solicitud);
        var salida = await service.RegistrarAsync(solicitud, User.ObtenerIdUsuario());
        return Created($"{Request.PathBase}/api/stock-outputs/{salida.Id}",
            new ApiResponse<SalidaDto>(mapper.Map<SalidaDto>(salida)));
    }
}
