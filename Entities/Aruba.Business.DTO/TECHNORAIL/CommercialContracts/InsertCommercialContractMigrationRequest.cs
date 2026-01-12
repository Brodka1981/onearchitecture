using System;
using System.Collections.Generic;

namespace Aruba.Business.DTO
{
    public class InsertCommercialContractMigrationRequest
    {

        public int ContractId { get; set; }
        public int NewLoginId { get; set; }
        public DateTime? MigrationDate { get; set; }

    public List<ContractCodeMapping> ContractCodeMappings { get; set; }

        public class ContractCodeMapping
        {

            public string CurrentContractCode { get; set; }
            public string NewContractCode { get; set; }
            public DateTime? MigrationDate { get; set; }

        }
    }
}