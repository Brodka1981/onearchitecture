using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Aruba.Business.ReadModel.Enums;

namespace Aruba.Business.ReadModel
{
    public class CloudOperazioniPleskAutomation
    {
        public int IdCloudOperazioniPlesk { get; set; }
        public int AutomaticProcessID { get; set; }
        public PleskAutomationProcessType AutomaticProcessType { get; set; }
    }
}
