using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class CommercialContractSAPExportContractsPrepareAction
    {
        public int IDAction { get; set; }
        public int IDExport { get; set; }
        public int IDSequenza { get; set; }
        public string NomeSequenza { get; set; }
        public string ParametriRisposta { get; set; }
        public bool Eseguita { get; set; }
        public string ErroreOperazione { get; set; }
    }
}
