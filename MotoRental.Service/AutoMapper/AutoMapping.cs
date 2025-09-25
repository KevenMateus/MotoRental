using AutoMapper;
using MotoRental.Domain.DTOs;
using MotoRental.Domain.Entities;
using MotoRental.Domain.Enums;

namespace MotoRental.Service.AutoMapper;

public class AutoMapping : Profile
{
    public AutoMapping()
    {
        // Moto mappings
        CreateMap<CreateMotoDto, Moto>()
            .ConstructUsing(src => new Moto(src.Identificador, src.Ano, src.Modelo, src.Placa));
        
        CreateMap<Moto, MotoDto>();

        // Entregador mappings
        CreateMap<CreateEntregadorDto, Entregador>()
            .ConstructUsing(src => new Entregador(src.Identificador, src.Nome, src.Cnpj, 
                src.DataNascimento, src.NumeroCnh, src.TipoCnh));
        
        CreateMap<Entregador, EntregadorDto>()
            .ForMember(dest => dest.ImagemCnh, opt => opt.MapFrom(src => src.ImagemCnhPath));

        // Locacao mappings
        CreateMap<CreateLocacaoDto, Locacao>()
            .ConstructUsing(src => new Locacao(
                Guid.NewGuid().ToString(),
                src.EntregadorId,
                src.MotoId,
                src.DataInicio,
                src.DataTermino,
                src.DataPrevisaoTermino,
                (PlanoLocacao)src.Plano));

        CreateMap<Locacao, LocacaoDto>();

        CreateMap<Locacao, LocacaoResponseDto>();
    }
}
