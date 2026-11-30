using AutoMapper;
using CVSPharmacy_Backend.Core.CustomEntities;
using CVSPharmacy_Backend.Core.Dtos.Salida;
using CVSPharmacy_Backend.Core.Entities;

namespace CVSPharmacy_Backend.Infrastructure.Mappings;

public class SalidaProfile : Profile
{
    public SalidaProfile()
    {
        CreateMap<ResumenSalida, ResumenSalidaDto>();
        CreateMap<SalidasInventario, SalidaDto>()
            .ForMember(d => d.Detalles, o => o.MapFrom(s => s.DetalleSalida));
        CreateMap<DetalleSalida, DetalleSalidaDto>()
            .ForMember(d => d.ProductoId, o => o.MapFrom(s => s.Lote.ProductoId))
            .ForMember(d => d.NumeroLote, o => o.MapFrom(s => s.Lote.NumeroLote));
    }
}
