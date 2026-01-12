using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Enums = Aruba.Business.ReadModel.Enums;

namespace Aruba.Business.ReadModel
{
    public class PleskLicenseKeyInfo
    {
        public PleskLicenseDetails Licenza { get; set; }
        public bool Success { get; set; }
        public MessageCode ErrorMessage { get; set; }
        public Enums.PleskMethods PleskMethods { get; set; }

    }
}
