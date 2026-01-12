using Aruba.Business.ReadModel.SDN;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO
{
    public class CloudDcsSwaasCreateVirtualNetwork
    {
        [StringLength(40, ErrorMessage = "ERR_MYDC_SWAAS_VIRTUALNETWORK_MAXLENGTH")]
        public string FriendlyName { get; set; }
        public string Region { get; set; }
        public int Id { get; set; }

        public MyDatacenterSWAASPostVirtualNetwork ToMyDatacenterParameter()
        {
            var result = new MyDatacenterSWAASPostVirtualNetwork()
            {
                FriendlyName = FriendlyName,
                IdSwitch = Id,
                Region = Region
            };

            return result;

        }
    }
}
