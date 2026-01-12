using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Aruba.Business.Infrastructure.Model.ReadModel.Notification
{
    public class NotificationParameter
    {
        public string ParameterName { get; set; }
        public bool IsMandatory { get; set; }
        public int ParameterTypeID { get; set; }
        public string ParameterTypeDescription { get; set; }
    }
}
