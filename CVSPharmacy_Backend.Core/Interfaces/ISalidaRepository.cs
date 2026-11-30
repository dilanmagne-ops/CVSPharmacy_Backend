using CVSPharmacy_Backend.Core.CustomEntities;
using CVSPharmacy_Backend.Core.Entities;
using CVSPharmacy_Backend.Core.QueryFilters;

namespace CVSPharmacy_Backend.Core.Interfaces;

public interface ISalidaRepository
{
    Task<IEnumerable<ResumenSalida>> GetHistorialAsync(SalidaQueryFilters filtros);
    Task<SalidasInventario?> GetDetalleAsync(int id);
    Task<List<Lote>> BloquearLotesVigentesAsync(int productoId, DateTime hoy);
    Task Add(SalidasInventario salida);
}
