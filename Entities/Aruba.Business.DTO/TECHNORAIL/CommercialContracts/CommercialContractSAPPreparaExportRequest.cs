using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO
{
    public class CommercialContractSAPPreparaExportRequest
    {
        public bool? IsToPrepare { get; set; }
        public bool? IsToExport { get; set; }
        public bool? IsToValidate { get; set; }
        public bool? IsCloudServices { get; set; }
        public bool? ProcessByCondition { get; set; }
        public List<int> ContractsIDToProcess { get; set; }
        public CommercialContractSAPSearchCondition SearchConditionToProcess { get; set; }
    }
    public class CommercialContractSAPSearchCondition
    {
        public string PartitaIva { get; set; }
        public string RagioneSociale { get; set; }
        public string Login { get; set; }
        public string ContractCode { get; set; }
        public string ContractCodeList { get; set; }
        public int? OrderId { get; set; }
        public string MultiOrderId { get; set; }
        public int? SalesOperatorAddressId { get; set; }
        public bool? IsCloudServices { get; set; }
        public string IDStatiPreparazione { get; set; }
        public string IDStatiExport { get; set; }
        public DateTime? ExportDateFrom { get; set; }
        public DateTime? ExportDateTo { get; set; }
    }
}
