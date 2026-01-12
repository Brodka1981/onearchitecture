using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class CommercialContractSAPOperazioni
    {
        public int IDOperazione { get; set; }
        public int CodiceOperazione { get; set; }
        public string Operazione { get; set; }
        public string DescrizioneEstesa { get; set; }
        public int MaxTentativi { get; set; }
    }
}
