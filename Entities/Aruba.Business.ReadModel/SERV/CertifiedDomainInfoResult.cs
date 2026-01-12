using System;
using System.Collections.Generic;

namespace Aruba.Business.ReadModel
{
    public class CertifiedDomainInfoResult
    {
        /// <summary>
        /// Gets or sets current page number
        /// </summary>
        public int? CurrentPage { get; set; }
        /// <summary>
        /// Total number of records
        /// </summary>
        public int TotRec { get; set; }
        /// <summary>
        /// Order info list
        /// </summary>
        public List<ReadModel.CertifiedDomainInfo> CertifiedDomainInfoList { get; set; }
    }
}
