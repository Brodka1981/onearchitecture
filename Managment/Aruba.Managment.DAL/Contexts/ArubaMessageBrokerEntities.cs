using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Managment.DAL.Contexts
{
    public partial class ArubaMessageBrokerEntities
    {
        public const string Metadata = "res://*/Contexts.ArubaMessageBroker.csdl|res://*/Contexts.ArubaMessageBroker.ssdl|res://*/Contexts.ArubaMessageBroker.msl";

        public ArubaMessageBrokerEntities(string connectionString)
            : base(connectionString)
        { }
       
    }
}
