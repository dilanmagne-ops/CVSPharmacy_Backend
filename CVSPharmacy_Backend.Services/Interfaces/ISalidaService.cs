using CVSPharmacy_Backend.Core.Dtos.Salida;
using CVSPharmacy_Backend.Core.CustomEntities;
using CVSPharmacy_Backend.Core.Entities;
using CVSPharmacy_Backend.Core.QueryFilters;

namespace CVSPharmacy_Backend.Services.Interfaces;

public interface ISalidaService
{
    Task<IEnumerable<ResumenSalida>> GetHistorialAsync(SalidaQueryFilters filtros);
    Task<SalidasInventario> GetDetalleAsync(int id);
    Task<SalidasInventario> RegistrarAsync(RegistrarSalidaDto solicitud, int usuarioId);
}
