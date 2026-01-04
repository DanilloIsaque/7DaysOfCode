using ApiPokemon.Models;
using AutoMapper;
using System.Collections.Generic;
using System.Linq;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace ApiPokemon.Mapping
{
    public class AutoMapperProfile : Profile
    {
        public AutoMapperProfile()
        {
            CreateMap<Mascote, MascoteDto>()
                .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Name))
                .ForMember(dest => dest.Height, opt => opt.MapFrom(src => src.Height))
                .ForMember(dest => dest.Weight, opt => opt.MapFrom(src => src.Weight))
                .ForMember(dest => dest.Alimentacao, opt => opt.MapFrom(src => src.Alimentacao))
                .ForMember(dest => dest.Humor, opt => opt.MapFrom(src => src.Humor))
                .ForMember(dest => dest.Sono, opt => opt.MapFrom(src => src.Sono))
                .ForMember(dest => dest.Idade, opt => opt.MapFrom(src => src.Idade))
                // flatten nested abilities -> List<string>
                .ForMember(dest => dest.Abilities, opt => opt.MapFrom(src =>
                    src.Abilities == null
                        ? new List<string>()
                        : src.Abilities.Select(a => a.Ability.Name ?? "(desconhecida)").ToList()));
        }
    }
}