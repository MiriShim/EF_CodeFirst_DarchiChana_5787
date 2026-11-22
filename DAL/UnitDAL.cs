 
using Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public  class UnitDAL
    {
        public bool AddUnit(Unit unit)
        {
            try
            {
                using DAL.SylabusDBContext ctx = new();
                ctx.Units.Add(unit);
                ctx.SaveChanges();
                return true;
                    
            }
            catch 
            {
                return false;
            }
            }

        public List<Unit> GetAll()
        {
            try
            {
                using DAL.SylabusDBContext ctx = new();
                return ctx.Units.ToList();
                

            }
            catch
            {
                return null ;
            }
        }
    }
    
}
