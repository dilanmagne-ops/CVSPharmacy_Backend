using AutoMapper;
using CVSPharmacy_Backend.Api.Response;
using CVSPharmacy_Backend.Api.Security;
using CVSPharmacy_Backend.Core.Dtos.Salida;
using CVSPharmacy_Backend.Core.Exceptions;
using CVSPharmacy_Backend.Services.Interfaces;
using CVSPharmacy_Backend.Services.Validators.Salida;
using FluentValidation;
using CVSPharmacy_Backend.Core.QueryFilters;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CVSPharmacy_Backend.Api.Controllers;

[ApiController]
[Authorize(Policy = PermisosFarmacia.PersonalFarmacia)]
[Route("api/stock-outputs")]
public class SalidaController(ISalidaService service, RegistrarSalidaValidator validator, IMapper mapper) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetHistorial([FromQuery] SalidaQueryFilters filtros,
        [FromServices] SalidaQueryFiltersValidator filtrosValidator)
    {
        if (!ModelState.IsValid)
            throw new BusinessException("Revise el ID del producto y las fechas de los filtros.");

        await filtrosValidator.ValidateAndThrowAsync(filtros);
        var salidas = await service.GetHistorialAsync(filtros);
        return Ok(new ApiResponse<IEnumerable<ResumenSalidaDto>>(mapper.Map<IEnumerable<ResumenSalidaDto>>(salidas)));
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetDetalle(int id)
    {
        var salida = await service.GetDetalleAsync(id);
        return Ok(new ApiResponse<SalidaDto>(mapper.Map<SalidaDto>(salida)));
    }

    [HttpPost]
    public async Task<IActionResult> Registrar([FromBody] RegistrarSalidaDto? solicitud)
    {
        if (solicitud is null || !ModelState.IsValid)
            throw new BusinessException("El cuerpo de la salida es obligatorio y debe ser válido.");

        await validator.ValidateAndThrowAsync(solicitud);
        var salida = await service.RegistrarAsync(solicitud, User.ObtenerIdUsuario());
        return CreatedAtAction(nameof(GetDetalle), new { id = salida.Id },
            new ApiResponse<SalidaDto>(mapper.Map<SalidaDto>(salida)));
    }
}
