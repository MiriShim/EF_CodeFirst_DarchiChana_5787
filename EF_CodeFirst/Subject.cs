using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF_CodeFirst
{
    public  class Subject
    {
        public  int Id { get; set; }
        public string Name { get; set; } = string.Empty;

        public int? UserId { get; set; }
        public virtual  User? User { get; set; }
    }
}
