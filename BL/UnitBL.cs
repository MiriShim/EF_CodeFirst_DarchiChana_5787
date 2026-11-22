 
using Entities;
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

        public IEnumerable<Unit> GetAllUnits()
        {
            return new DAL.UnitDAL().GetAll();
        }
    }
}
