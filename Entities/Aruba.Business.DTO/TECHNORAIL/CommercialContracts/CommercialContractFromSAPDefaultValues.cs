using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO
{
    public class CommercialContractFromSAPDefaultValues
    {
        public int IdTerminiPagamento { get; set; }
        public int IdTerminiPagamentoOneTime { get; set; }
        public int IdTipoFatturazione { get; set; }        
        public int FrequenzaMensileFatturazione { get; set; }
        public int CompanyId { get; set; }
        public int BrandId { get; set; }
        public bool SendMailToCustomer { get; set; }
        public bool IsBillingBody { get; set; }
        public bool IsBillingLocked { get; set; }
        public bool IsBillingPostponed { get; set; }
        public bool IsBillingManually { get; set; }
        public List<DTO.CommercialContractNote> Notes { get; set; }
        public List<DTO.CommercialContractAttachmentInfo> Attachments { get; set; }

    }
}
