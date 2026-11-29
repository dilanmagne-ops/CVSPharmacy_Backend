using CVSPharmacy_Backend.Core.Entities;

namespace CVSPharmacy_Backend.Core.Interfaces;

public interface ISalidaRepository
{
    Task<List<Lote>> BloquearLotesVigentesAsync(int productoId, DateTime hoy);
    Task Add(SalidasInventario salida);
}
