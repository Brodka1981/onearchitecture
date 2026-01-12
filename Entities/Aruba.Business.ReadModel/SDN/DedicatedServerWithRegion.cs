using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel.SDN
{
    public class DedicatedServerWithRegionResponse
    {
        public int IdServizio { get; set; }
        public string NomeServizio { get; set; }
        public string Region { get; set; }
        public Enums.MyDatacenterModuleType TipoServizio { get; set; }
        public string NomeServizioCustom { get; set; }
    }
}
