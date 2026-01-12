using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.Notifications.Model.ReadModel
{
    public class NotificationParameter
    {
        public string ParameterName { get; set; }
        public string ParameterValue { get; set; }
        public int ParameterTypeID { get; set; }
        public bool ToObfuscate { get; set; }
    }
}
