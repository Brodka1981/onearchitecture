using Aruba.Business.ReadModel;
using Aruba.Business.ReadModel.AttivazioniResults;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO
{
    public class TerminatePleskLicensePhaseTwo
    {
        public RequestTerminateKey RequestTerminateKey { get; set; }
        public TerminateLicensePleskResult TerminateLicensePleskResult { get; set; }

    }
}
