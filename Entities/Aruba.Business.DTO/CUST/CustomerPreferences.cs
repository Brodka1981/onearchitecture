using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO
{
    public class CustomerPreferences
    {
        public string CustomerCode {get;set;}
        public List<CustomerPreferenceValue> CustomerPreferenceValues { get; set; }
    }
}
