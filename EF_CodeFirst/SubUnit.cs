using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF_CodeFirst
{
    public  class SubUnit
    {
        [DatabaseGenerated(DatabaseGeneratedOption.None )]
        
        public int Id { get; set; }
        [Column("Name") ]
        [MaxLength(10)]
        public string SubUnitName { get; set; }
         public int  ParentUnitId { get; set; }
        //[ForeignKey("Unit") ]
        //public int ParentUnit { get; set; }

        public virtual  Unit  ParentUnit { get; set; }
    }
}
