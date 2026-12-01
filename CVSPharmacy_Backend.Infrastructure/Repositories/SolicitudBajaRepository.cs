using CVSPharmacy_Backend.Core.Entities;
using CVSPharmacy_Backend.Core.Interfaces;
using CVSPharmacy_Backend.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CVSPharmacy_Backend.Infrastructure.Repositories;

public sealed class SolicitudBajaRepository(FarmaciaDbContext context)
    : BaseRepository<SolicitudesBaja>(context), ISolicitudBajaRepository
{
    public async Task<Lote?> BloquearLoteAsync(int loteId)
    {
        var lotes = await _context.Set<Lote>()
            .FromSqlInterpolated($"SELECT * FROM lotes WHERE id = {loteId} FOR UPDATE")
            .AsTracking().ToListAsync();
        return lotes.SingleOrDefault();
    }

    public Task<List<Lote>> BloquearVencidosConStockAsync() =>
        _context.Set<Lote>().FromSqlRaw("""
            SELECT * FROM lotes
            WHERE fecha_vencimiento < CURRENT_DATE() AND cantidad_disponible > 0
            ORDER BY id
            FOR UPDATE
            """).AsTracking().ToListAsync();

    public async Task<SolicitudesBaja?> BloquearSolicitudAsync(int id)
    {
        var solicitudes = await _entities
            .FromSqlInterpolated($"SELECT * FROM solicitudes_baja WHERE id = {id} FOR UPDATE")
            .AsTracking().ToListAsync();
        return solicitudes.SingleOrDefault();
    }

    public Task<int> ContarUnidadesPendientesAsync(int loteId) =>
        _entities.Where(x => x.LoteId == loteId && x.Estado == "Pendiente")
            .SumAsync(x => x.Cantidad);

    public Task RecargarLoteAsync(Lote lote) => _context.Entry(lote).ReloadAsync();

    public Task<List<SolicitudesBaja>> ListarAsync(int? solicitanteId, string? estado, int? id)
    {
        var consulta = _entities.AsNoTracking().Include(x => x.Lote).ThenInclude(x => x.Producto).AsQueryable();
        if (solicitanteId.HasValue) consulta = consulta.Where(x => x.SolicitadoPor == solicitanteId);
        if (!string.IsNullOrWhiteSpace(estado)) consulta = consulta.Where(x => x.Estado == estado);
        if (id.HasValue) consulta = consulta.Where(x => x.Id == id);
        return consulta.OrderByDescending(x => x.Id).ToListAsync();
    }
}
