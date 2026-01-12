using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public enum CommContractsArticleType {
        Other = 0,
        DedicatedServerHardware = 1,
        Bandwidth = 2,
        OperatingSystem = 3,
        OneTimePayment = 100
    }

    public class CommercialContractServiceArticleTypeMap
    {
        public int? CategoryID { get; set; }
	    public int? SubCategoryID { get; set; }
	    public int? ArticleID { get; set; }
        public CommContractsArticleType ArticleType { get; set; }
        public int? ServiceType { get; set; }
        public int? CorrelationArticleID { get; set; }
        public string CorrelationArticleDes { get; set; }
        public bool IsValidForDiscount { get; set; }
    }
}
