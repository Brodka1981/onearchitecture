using Aruba.Business.ReadModel.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class NotificationParameter
    {
        public int NotificationID { get; set; }
        public string ParameterName { get; set; }
        public int ParameterTypeID { get; set; }
        public NotificationParameterType ParameterType { get; set; }
        public bool IsMandatory { get; set; }
        public DateTime? CreatedOnUtc { get; set; }
        public string CreatedBy { get; set; }
        public DateTime? ModifiedOnUtc { get; set; }
        public string ModifiedBy { get; set; }        
    }
}
