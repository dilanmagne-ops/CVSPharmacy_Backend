using System.Net;
using CVSPharmacy_Backend.Core.Exceptions;

namespace CVSPharmacy_Backend.Services.Services;

internal static class AsignacionFefo
{
    // Ambas consultas entregan los lotes por vencimiento e ID.
    internal static void Distribuir<T>(IEnumerable<T> lotes, int productoId, int cantidad,
        Func<T, int> disponible, Action<T, int> asignar, bool bajoBloqueo = false)
    {
        int restante = cantidad;
        foreach (var lote in lotes)
        {
            int asignada = Math.Min(restante, disponible(lote));
            asignar(lote, asignada);
            restante -= asignada;
        }
        if (restante > 0)
            throw new BusinessException(
                bajoBloqueo ? "El stock cambió durante la confirmación." : "Stock vigente insuficiente.",
                bajoBloqueo ? HttpStatusCode.Conflict : HttpStatusCode.UnprocessableEntity,
                new { productoId, solicitado = cantidad, disponible = cantidad - restante });
    }
}
