using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Managment.DAL.Contexts
{
    public partial class GDPREntities
    {
        public const string Metadata = "res://*/Contexts.GDPR.csdl|res://*/Contexts.GDPR.ssdl|res://*/Contexts.GDPR.msl";

        public GDPREntities(string connectionString)
            : base(connectionString)
        { }       
    }
}
