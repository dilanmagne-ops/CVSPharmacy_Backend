using CVSPharmacy_Backend.Core.CustomEntities;
using CVSPharmacy_Backend.Core.Entities;
using CVSPharmacy_Backend.Core.QueryFilters;

namespace CVSPharmacy_Backend.Services.Interfaces;

public interface IProductoService
{
    Task<IEnumerable<Producto>> GetAllProductosAsync(ProductoQueryFilters filters);
    Task<IEnumerable<LoteFefo>> GetLotesFefoAsync(int id, LoteFefoQueryFilters filters);
    Task<Producto> GetProductoByIdAsync(int id);
    Task<IEnumerable<Producto>> GetProductosStockCriticoAsync();
    Task<Producto> CrearProductoAsync(Producto producto);
    Task<Producto> ActualizarProductoAsync(int id, Producto cambios);
    Task<bool> CambiarEstadoProductoAsync(int id, bool activo);
    Task<IEnumerable<LoteVencido>> GetLotesVencidosAsync();
}
