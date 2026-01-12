using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Aruba.Business.DTO.Enums;

namespace Aruba.Business.DTO.ESecurity.Request
{
    public class WFSpidChangeOwnerAndTypeRequest
    {
        /// <summary>
        /// Customer data for new owner
        /// </summary>
        public SpidImportDemographicData NewCustomerData { get; set; }
        /// <summary>
        /// New identity data, set new activation and expiration data for existing identity
        /// </summary>
        public IdentityService NewIdentityService { get; set; }

        /// <summary>
        /// Contracts agreed by new owner
        /// </summary>
        public List<ContractConsensus> Contracts { get; set; }
        /// <summary>
        /// Send notification for new account
        /// </summary>
        public bool SendMailNewCustomerCredentials { get; set; }
        /// <summary>
        /// Client Ip caller
        /// </summary>
        public string RequestClientIp { get; set; }

    }

}
