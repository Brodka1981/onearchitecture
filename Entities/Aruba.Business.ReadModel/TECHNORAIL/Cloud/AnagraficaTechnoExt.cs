using Aruba.Technorail.DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class AnagraficaTechnoExt
    {
        public AnagraficaTechnoExt(USP_Cloud_GetAnagraficaByUserIDs_Result c)
        {
            UserID = c.UserID;
            IDAnagrafica = c.IDAnagrafica;
            PartitaIva = c.PartitaIva;
        }

        public string PartitaIva { get; set; }
        public int? UserID { get; private set; }
        public int? IDAnagrafica { get; private set; }
    }
}
