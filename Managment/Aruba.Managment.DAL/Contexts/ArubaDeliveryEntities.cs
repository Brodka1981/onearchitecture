using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Managment.DAL.Contexts
{
    public partial class ArubaDeliveryEntities
    {
        public const string Metadata = "res://*/Contexts.ArubaDelivery.csdl|res://*/Contexts.ArubaDelivery.ssdl|res://*/Contexts.ArubaDelivery.msl";

        public ArubaDeliveryEntities(string connectionString)
            : base(connectionString)
        { }
       
    }
}
