using CVSPharmacy_Backend.Core.Entities;
using CVSPharmacy_Backend.Core.CustomEntities;
using CVSPharmacy_Backend.Core.Interfaces;
using CVSPharmacy_Backend.Core.QueryFilters;
using CVSPharmacy_Backend.Infrastructure.Queries;
using CVSPharmacy_Backend.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CVSPharmacy_Backend.Infrastructure.Repositories;

public class SalidaRepository(FarmaciaDbContext context, IDapperContext dapper)
    : BaseRepository<SalidasInventario>(context), ISalidaRepository
{
    public Task<IEnumerable<ResumenSalida>> GetHistorialAsync(SalidaQueryFilters filtros) =>
        dapper.QueryAsync<ResumenSalida>(Salidas.Historial, new
        {
            filtros.ProductoId,
            Motivo = filtros.Motivo?.Trim(),
            Desde = filtros.FechaDesde?.ToDateTime(TimeOnly.MinValue),
            Hasta = filtros.FechaHasta?.ToDateTime(new TimeOnly(23, 59, 59))
        });

    public Task<SalidasInventario?> GetDetalleAsync(int id) =>
        _entities.AsNoTracking()
            .Include(s => s.DetalleSalida.OrderBy(d => d.Id))
            .ThenInclude(d => d.Lote)
            .SingleOrDefaultAsync(s => s.Id == id);

    public Task<List<Lote>> BloquearLotesVigentesAsync(int productoId, DateTime hoy) =>
        _context.Set<Lote>().FromSqlInterpolated($"""
            SELECT * FROM lotes
            WHERE producto_id = {productoId} AND fecha_vencimiento >= {hoy}
                AND cantidad_disponible > 0
            ORDER BY fecha_vencimiento, id
            FOR UPDATE
            """).AsTracking().ToListAsync();
}
