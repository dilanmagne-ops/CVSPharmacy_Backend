namespace CVSPharmacy_Backend.Infrastructure.Queries;

internal static class Lotes
{
    internal const string VigentesPorProducto = """
        SELECT id AS LoteId, numero_lote AS NumeroLote,
               fecha_vencimiento AS FechaVencimiento, cantidad_disponible AS CantidadDisponible
        FROM lotes
        WHERE producto_id = @productoId AND fecha_vencimiento >= @hoy AND cantidad_disponible > 0
        ORDER BY fecha_vencimiento, id
        """;
    public const string VencidosConStock = """
    SELECT id AS Id,
           producto_id AS ProductoId,
           numero_lote AS NumeroLote,
           fecha_vencimiento AS FechaVencimiento,
           cantidad_disponible AS CantidadDisponible
    FROM lotes
    WHERE fecha_vencimiento < CURRENT_DATE()
      AND cantidad_disponible > 0
    ORDER BY fecha_vencimiento, id;
    """;
}
