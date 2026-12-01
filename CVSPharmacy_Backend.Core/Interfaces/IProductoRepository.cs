using CVSPharmacy_Backend.Core.CustomEntities;
using CVSPharmacy_Backend.Core.DTOs.Producto;
using CVSPharmacy_Backend.Core.Entities;

namespace CVSPharmacy_Backend.Core.Interfaces;

public interface IProductoRepository : IBaseRepository<Producto>
{
    Task<bool> ExisteAsync(int id);
    Task<IEnumerable<LoteFefo>> GetLotesVigentesAsync(int productoId, DateTime hoy);
    Task<List<Producto>> GetProductosAsync(IEnumerable<int> ids);
    Task<Producto?> GetProductoParaActualizarAsync(int id);

    Task<Producto?> GetProductoByCodigoAsync(string codigo);

    Task<IEnumerable<Producto>> GetProductosStockCriticoAsync();
    Task<IEnumerable<LoteVencido>> GetLotesVencidosAsync();

}
