using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class CommercialContractExpiredContractService
    {
        public int CommContractsServiceId { get; set; }
        public int ServiceId { get; set; }
        public string Description { get; set; }
        public int ServiceArticleId { get; set; }     
        public bool IsPrivateCloud { get; set; }
        public int StatusId { get; set; }
        public string Status { get; set; }
        public int ServiceTypeId { get; set; }
        public int? IdPosizioneSAP { get; set; }
        public bool CanCancel { get; set; }
        public bool CanMoveExternal { get; set; }
    }
}
