using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Managment.DAL.Contexts
{
    public partial class ArubaConfigEntities
    {
        public const string Metadata = "res://*/Contexts.ArubaConfig.csdl|res://*/Contexts.ArubaConfig.ssdl|res://*/Contexts.ArubaConfig.msl";

        public ArubaConfigEntities(string connectionString)
            : base(connectionString)
        { }
       
    }
}
