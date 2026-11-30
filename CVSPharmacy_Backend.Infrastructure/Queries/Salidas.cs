namespace CVSPharmacy_Backend.Infrastructure.Queries;

internal static class Salidas
{
    internal const string Historial = """
        SELECT s.id AS Id, s.fecha_salida AS FechaSalida, s.motivo AS Motivo,
               s.usuario_id AS UsuarioId, u.nombre_completo AS Responsable
        FROM salidas_inventario AS s
        JOIN usuarios AS u ON u.id = s.usuario_id
        WHERE (@motivo IS NULL OR s.motivo = @motivo)
          AND (@desde IS NULL OR s.fecha_salida >= @desde)
          AND (@hasta IS NULL OR s.fecha_salida <= @hasta)
          AND (@productoId IS NULL OR EXISTS (
              SELECT 1
              FROM detalle_salida AS d
              JOIN lotes AS l ON l.id = d.lote_id
              WHERE d.salida_id = s.id AND l.producto_id = @productoId
          ))
        ORDER BY s.fecha_salida DESC, s.id DESC
        """;
}
