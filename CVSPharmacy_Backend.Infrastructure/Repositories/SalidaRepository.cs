using CVSPharmacy_Backend.Core.Entities;
using CVSPharmacy_Backend.Core.Interfaces;
using CVSPharmacy_Backend.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CVSPharmacy_Backend.Infrastructure.Repositories;

public class SalidaRepository(FarmaciaDbContext context)
    : BaseRepository<SalidasInventario>(context), ISalidaRepository
{
    public Task<List<Lote>> BloquearLotesVigentesAsync(int productoId, DateTime hoy) =>
        _context.Set<Lote>().FromSqlInterpolated($"""
            SELECT * FROM lotes
            WHERE producto_id = {productoId} AND fecha_vencimiento >= {hoy}
                AND cantidad_disponible > 0
            ORDER BY fecha_vencimiento, id
            FOR UPDATE
            """).AsTracking().ToListAsync();
}
