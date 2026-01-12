using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO
{
   public class InsertCommercialContractMigrationSAPRequest
    {

        public int ContractId { get; set; }
        public int NewLoginId { get; set; }
        public DateTime? MigrationDate { get; set; }

        public List<ContractCodeMappingSAP> ContractCodeMappings { get; set; }

        public class ContractCodeMappingSAP
        {

            public string CurrentContractCode { get; set; }
            public string NewContractCode { get; set; }
            public DateTime? MigrationDate { get; set; }
            public List<ServizioContrattoDettaglio> ServiziContratto { get; set; }
        }
    }
}
