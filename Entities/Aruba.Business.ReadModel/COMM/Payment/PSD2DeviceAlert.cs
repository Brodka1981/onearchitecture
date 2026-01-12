using Aruba.Business.ReadModel.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class PSD2DeviceAlert
    {
        public int DeviceId { get; set; }                
        public DeviceType DeviceType { get; set; }
        public DateTime? LastAuthenticateDate { get; set; }
        public Enums.PSD2AlertType AlertType { get; set; }
    }
}
