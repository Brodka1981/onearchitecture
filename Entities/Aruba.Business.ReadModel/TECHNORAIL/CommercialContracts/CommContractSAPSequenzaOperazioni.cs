using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class CommContractSAPSequenzaOperazioni
    {
        public int TotaleOperazioni { get; set; }
        public List<CommContractSAPOperazione> Operazioni { get; set; }      
    }
    public class CommContractSAPOperazione
    {
        public int IDSequenza { get; set; }
        public string NomeSequenza { get; set; }
    }
}
