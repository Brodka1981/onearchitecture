using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class NotificationEventParameter
    {
        public string ParameterName { get; set; }
        public string ParameterValue { get; set; }
        
        //From Parameters Table
        public bool? IsMandatory { get; set; }

        //From ParameterTypes Table
        public int? ParameterTypeID { get; set; }
        public string ParameterTypeDescription { get; set; }
    }
}
