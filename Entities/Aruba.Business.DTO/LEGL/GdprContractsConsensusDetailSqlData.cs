using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO
{
    public class GdprContractsConsensusDetailSqlData
    {
        public int IDInformativa { get; set; }
        public int IDCanaleContatto { get; set; }
        public string CodiceTipoRiferimentoProdotto { get; set; }
        public int? IDRiferimentoProdotto { get; set; }
        public bool Consenso { get; set; }
    }
}
