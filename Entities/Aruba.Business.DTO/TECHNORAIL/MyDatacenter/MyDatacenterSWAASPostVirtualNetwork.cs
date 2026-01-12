using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO
{
    public class MyDatacenterSWAASPostVirtualNetwork
    {
        [StringLength(40,ErrorMessage = "ERR_MYDC_SWAAS_VIRTUALNETWORK_MAXLENGTH")]
        public string FriendlyName { get; set; }
        public string Region { get; set; }
        //public string CallbackUrl { get; set; }

        public int IdSwitch { get; set; }
        //public int IdLogin { get; set; }
    }

    public class MyDatacenterSWAASPostSDNVirtualNetwork
    {
        public string FriendlyName { get; set; }
        public string Region { get; set; }
        public string CallbackUrl { get; set; }
    }
}
