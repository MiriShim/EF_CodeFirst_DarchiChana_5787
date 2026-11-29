using DAL;
using DTO;
using Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL
{
    public class Converters
    {
        public static  Unit Convert(UnitDTO dto)
        {
            return new Unit()
            {
                SerNumber = dto.SerNumber,
                Nessecery = dto.Nessecery,
                SubjectId = dto.SubjectId,
                UnitName = dto.Name
            };
        }

        public static UnitDTO Convert(Unit entity)
        {
            return new UnitDTO()
            {
                SerNumber = entity.SerNumber,
                Nessecery = entity.Nessecery,
                SubjectId = entity.SubjectId,
                SubjectName = entity.Subject?.Name ?? "",
                SubUnitsCount = entity.SubUnits.Count()

            };
        }
    }
}
