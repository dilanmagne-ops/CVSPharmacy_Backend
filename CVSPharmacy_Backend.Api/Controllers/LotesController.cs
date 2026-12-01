using AutoMapper;
using CVSPharmacy_Backend.Api.Response;
using CVSPharmacy_Backend.Api.Security;
using CVSPharmacy_Backend.Core.DTOs.Producto;
using CVSPharmacy_Backend.Core.Entities;
using CVSPharmacy_Backend.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CVSPharmacy_Backend.Api.Controllers
{
    [ApiController]
    [Authorize(Policy= PermisosFarmacia.PersonalFarmacia)]
    [Route("api/lotes")]
    [Route("api/lots")]
    public class LotesController : Controller
    {
        private readonly IProductoService _productos;
        private readonly IMapper _mapper;

        public LotesController(IProductoService productos, IMapper mapper)
        {
            _productos = productos;
            _mapper = mapper;
        }

        [HttpGet("expired")]
        public async Task<IActionResult> GetLotesVencidos()
        {
            var lotes = await _productos.GetLotesVencidosAsync();
            var lotesDto = _mapper.Map<IEnumerable<LoteVencidoDto>>(lotes);

            return Ok(new ApiResponse<IEnumerable<LoteVencidoDto>>(lotesDto));
        }
    }
}
