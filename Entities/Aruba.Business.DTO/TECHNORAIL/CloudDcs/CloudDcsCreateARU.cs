using Aruba.Business.DTO.Enums;
using Aruba.ServiceReferences.OceanoAnagraficaService;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO
{
    public class CloudDcsCreateARU : ReadModel.PostOrderMyDatacenterResult
    {
        //public int? CloudCompanyID { get; set; }
        //public int? CloudParentCompanyID { get; set; }
        //public int CustomerID { get; set; }
        //public string RechargeCreditProductCode { get; set; }
        //public decimal? RechargeCredit { get; set; }
        //public string VoucherCode { get; set; }
        //public string FriendCode { get; set; }
        //public bool? SendMail { get; set; }
        //public CloudComputingUserType UserType { get; set; }
        //public ResellerInfo ResellerInfo { get; set; }
        //public int? PaymentTypeId { get; set; }
        //public int? IdRivAna { get; set; }
        public int? Login { get; set; }
        //public ServiceOwnerData ResellerOwnerData { get; set; }
        //public bool? ForceDefaultVatRate { get; set; }
        //public CustomerInvoiceIdentity CustomerInvoiceIdentity { get; set; }
        //public bool NoDiscount { get; set; }
        //public bool IsRedeemCouponOrder { get; set; }
        //public int? IdAreaVendita { get; set; }
        //public List<OrderElement> OrderElements { get; set; }
        //public decimal? CommitmentAdjustment { get; set; }


        public int IDAnagrafica { get; set; }

       //public string MultiOrderId { get; set; }         

        public CloudDcsCreateARU(ReadModel.PostOrderMyDatacenterResult p)
        {
            MultiOrderId = p.MultiOrderId;
            ProjectID = p.ProjectID;
        }

        public CloudDcsCreateARU()
        {

        }
    }
}
