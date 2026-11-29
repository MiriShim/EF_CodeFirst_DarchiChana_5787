
using AutoMapper;
using BL.MappingProfiles;
using DTO;
using Entities;
using Microsoft.Extensions.Logging.Abstractions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL
{
    /// <summary>
    /// שינויים
    /// </summary>
    public  class UnitBL
    {
        public bool AddUnit(Unit unit)
        {

            return new DAL.UnitDAL().AddUnit (unit);    
        }

        public IEnumerable<UnitDTO> GetAllUnits()
        {

            List <Unit > entitiesList= new DAL.UnitDAL().GetAll();

            //  List<UnitDTO> DTOs = entitiesList.Select(a => Converters.Convert(a)).ToList();

            //  var DTOs1 = entitiesList.Select(a => a.SerNumber).ToList() ;
            // var DTOs2 = entitiesList.Select(a =>new { a.SerNumber,a.UnitName  }).ToList() ;


            var config = new MapperConfiguration(cfg =>
            {
                cfg.AddProfile<UnitMappingProfile>();
                cfg.AddProfile<SubUnitMappingProfile>();
            }, NullLoggerFactory.Instance);

            IMapper mapper = config.CreateMapper();

             var DTOs = entitiesList.Select(a=> mapper.Map<UnitDTO>(a))  ;
            return DTOs;    
        }
    }
}
