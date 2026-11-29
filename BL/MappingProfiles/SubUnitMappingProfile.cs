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
    internal class SubUnitMappingProfile : Profile
    {
        public SubUnitMappingProfile()
        {
            CreateMap<UnitDTO, Unit>().ReverseMap();
        }
    }
}
