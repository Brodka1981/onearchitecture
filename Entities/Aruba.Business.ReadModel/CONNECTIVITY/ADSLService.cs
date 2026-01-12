using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class ADSLService
    {
        public int IDAdsl { get; set; }        
        public int? ServiceArticleId { get; set; }
        public string ServiceArticleDescription { get; set; }
        public string ServiceArticleCode { get; set; }        
        public string FirstNameActivation { get; set; }
        public string LastNameActivation { get; set; }
        public string FiscalCode { get; set; }
        public string VatNumber { get; set; }
        public string DistrictActivation { get; set; }
        public string NumberActivation { get; set; }                
        public string CityActivation { get; set; }
        public string IstatCodeActivation { get; set; }
        public string DistrictDeliveryClient { get; set; }
        public string NumberDeliveryClient { get; set; }
        public string DistrictFaxDeliveryClient { get; set; }
        public string NumberFaxDeliveryClient { get; set; }
        public string AddressTypeDeliveryClient { get; set; }
        public string AddressDeliveryClient { get; set; }
        public string AddressNumberDeliveryClient { get; set; }
        public string EmailDeliveryClient { get; set; }        
        public bool? FlagWithoutPhony { get; set; }                
        public string Notes { get; set; }
        public bool Cancelled { get; set; }
        public bool ActivedTelecom { get; set; }               
        public decimal? Month { get; set; }
        public bool ContractConfirm { get; set; }
        public DateTime? FirstAccess { get; set; }
        public string IPClientLan { get; set; }
        public string SubnetMask { get; set; }
        public string BaseIPNetLan { get; set; }
        public string SubnetMaskNetLan { get; set; }
        public bool? RidActived { get; set; }
        public int IdLogin { get; set; }
        public int? IdLoginTemp { get; set; }
        public DateTime? ActivationDate { get; set; }
        public DateTime? ExpireDate { get; set; }
        public DateTime? CancellationDate { get; set; }        
        public int? AutoRenewFrequency { get; set; }
        public bool AutoRenewEnabled { get; set; }
        public string Login { get; set; }
        public int CustomerId { get; set; }
        public int? FirstOrderId { get; set; }
        public DateTime? FirstOrderDate { get; set; }
        public int? LastOrderId { get; set; }
        public DateTime? LastOrderDate { get; set; }
        public string ActivationBuildingId { get; set; }
        public string ActivationAddress { get; set; }
        public string ActivationAddressNumber { get; set; }
        public string ActivationCity { get; set; }
        public string MigrationCode { get; set; }
    }
}
