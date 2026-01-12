using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Managment.DAL.Contexts
{
    public partial class ArubaNotificationEntities
    {
        public const string Metadata = "res://*/Contexts.ArubaNotification.csdl|res://*/Contexts.ArubaNotification.ssdl|res://*/Contexts.ArubaNotification.msl";

        public ArubaNotificationEntities(string connectionString)
            : base(connectionString)
        { }
       
    }
}
