using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO
{
    public class CommercialContractSAPResetPreparaRequest
    {
        public int IDExport { get; set; }
        public int IDContratto { get; set; }
        public int IDVersione { get; set; }
    }
}
