using AutoMapper;
using DTO;
using Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.MappingProfiles
{
    internal class UnitMappingProfile : Profile
    {
        public UnitMappingProfile()
        {
            CreateMap<UnitDTO, Unit>()
                .ForMember(dest => dest.UnitName,
                    opt => opt.MapFrom(src => src.Name));

              //  .ReverseMap()
             CreateMap<Unit, UnitDTO>()
                .ForMember(dest => dest.Name,
                    opt => opt.MapFrom(src => src.UnitName))
                .ForMember(dest => dest.SubjectName,
                    opt => opt.MapFrom(src => src.Subject != null
                        ? src.Subject.Name : ""))
                .ForMember(dest => dest.SubUnitsCount,
                    opt => opt.MapFrom(src => src.SubUnits.Count()));
        }
    }
}
