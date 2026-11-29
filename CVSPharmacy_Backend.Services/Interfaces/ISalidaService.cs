using CVSPharmacy_Backend.Core.Dtos.Salida;
using CVSPharmacy_Backend.Core.Entities;

namespace CVSPharmacy_Backend.Services.Interfaces;

public interface ISalidaService
{
    Task<SalidasInventario> RegistrarAsync(RegistrarSalidaDto solicitud, int usuarioId);
}
