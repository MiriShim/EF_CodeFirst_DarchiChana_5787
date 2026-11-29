using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities
{
    public  class Unit
    {
        [Key] 
        public int SerNumber { get; set; }
        //public int Id { get; set; }
        [Required]
        public string UnitName { get; set; }
        public int  Nessecery { get; set; }

        [ForeignKey("Subjects") ]
        public int SubjectId { get; set; }
        public virtual Subject? Subject { get; set; }

        public ICollection<SubUnit>  SubUnits { get; set; }

    }
}
