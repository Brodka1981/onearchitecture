using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class AutoSetCustomerServicesContractsOFACTSResponse
    {
        public int CustomersWithServiceFound { get; set; }
        public int ContractConsensusFound { get; set; }
        public int ContractConsensusInserted { get; set; }
        public int ContractConsensusUpdated { get; set; }
        public List<AutoSetCustomerServicesContractsOFACTSError> Errors { get; set; }

        public int NumErrors
        {
            get
            {
                return Errors != null ? Errors.Count : 0;
            }
        }
    }

    public class AutoSetCustomerServicesContractsOFACTSError
    {
        public int ReferenceId { get; set; }
        public string Error { get; set; }
    }
}
