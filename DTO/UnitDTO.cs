using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO
{
    public  class UnitDTO
    {
        public int SerNumber { get; set; }
        
        public string Name { get; set; }
        public int Nessecery { get; set; }
         
        public int SubjectId { get; set; }
        public string SubjectName { get; set; }

        public int SubUnitsCount { get; set; }
    }
}
