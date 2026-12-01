using CVSPharmacy_Backend.Core.Entities;

namespace CVSPharmacy_Backend.Core.Interfaces;

public interface ISolicitudBajaRepository : IBaseRepository<SolicitudesBaja>
{
    Task<Lote?> BloquearLoteAsync(int loteId);
    Task<List<Lote>> BloquearVencidosConStockAsync();
    Task<SolicitudesBaja?> BloquearSolicitudAsync(int id);
    Task<int> ContarUnidadesPendientesAsync(int loteId);
    Task RecargarLoteAsync(Lote lote);
    Task<List<SolicitudesBaja>> ListarAsync(int? solicitanteId, string? estado, int? id);
}
