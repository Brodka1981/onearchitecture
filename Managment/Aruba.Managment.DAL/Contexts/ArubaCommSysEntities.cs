using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Managment.DAL.Contexts
{
    public partial class ArubaCommSysEntities
    {
        public const string Metadata = "res://*/Contexts.ArubaCommSys.csdl|res://*/Contexts.ArubaCommSys.ssdl|res://*/Contexts.ArubaCommSys.msl";

        public ArubaCommSysEntities(string connectionString)
            : base(connectionString)
        { }       
    }
}
