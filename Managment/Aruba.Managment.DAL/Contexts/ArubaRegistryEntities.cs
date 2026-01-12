using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Managment.DAL.Contexts
{
    public partial class ArubaRegistryEntities
    {
        public const string Metadata = "res://*/Contexts.ArubaRegistry.csdl|res://*/Contexts.ArubaRegistry.ssdl|res://*/Contexts.ArubaRegistry.msl";

        public ArubaRegistryEntities(string connectionString)
            : base(connectionString)
        { }
       
    }
}
