using Aruba.Business.ReadModel;
using Aruba.Business.ReadModel.AttivazioniResults;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO
{
    public class CreatePleskLicensePhaseTwoDTO
    {
        public RequestCreateKey RequestCreateKey { get; set; }
        public LicensePleskResult LicensePleskResult { get; set; }
        public TypePleskLicenseDetail TypePleskLicenseDetail { get; set; }


    }
}
