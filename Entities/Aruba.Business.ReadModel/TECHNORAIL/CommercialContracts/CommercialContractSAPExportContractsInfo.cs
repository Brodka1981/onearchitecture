using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class CommercialContractSAPExportContractsInfo
    {
        public int CommContractsID { get; set; }
        public int IDVersione { get; set; }
        public int? IDCloudComputing { get; set; }
        public int CustomerID { get; set; }
        public int LoginID { get; set; }
        public string ContractCode { get; set; }
        public bool NegotiationInProgress { get; set; }
        public DateTime? ContractDate { get; set; }
        public DateTime? ContractEffectiveDate { get; set; }
        public int? ContractDurationMonth { get; set; }
        public DateTime? ContractExpirationDate { get; set; }
        public bool? IsExpired { get; set; }
        public int? ContractEvasionStatusID { get; set; }
        public bool? HasPartialEvadedVersions { get; set; }
        public string EvasionFlowStatus { get; set; }
        public bool? IsToEvade { get; set; }
        public string CompanyName { get; set; }
        public string PartitaIva { get; set; }
        public string Email { get; set; }
        public string Address { get; set; }
        public string Comune { get; set; }
        public bool IsDraft { get; set; }
        public bool IsAutoRenew { get; set; }
        public bool IsInvoicingDepartmentOK { get; set; }
        public bool IsCloudServices { get; set; }
        public bool IsFlexible { get; set; }
        public int? IDExport { get; set; }
        public DateTime? DataAccodamento { get; set; }
        public int? IDStatoPreparazione { get; set; }
        public string ErrorePreparazione { get; set; }
        public DateTime? DataRichiestaPreparazione { get; set; }
        public DateTime? DataPreparazione { get; set; }
        public int? IDStatoExport { get; set; }
        public string ErroreExport { get; set; }
        public DateTime? DataRichiestaExport { get; set; }
        public DateTime? DataExport { get; set; }
        public int? prep_IDDetail { get; set; }
        public DateTime? prep_DataInizio { get; set; }
        public DateTime? prep_DataPreparazione { get; set; }
        public int? exp_IDDetail { get; set; }
        public DateTime? exp_DataInizio { get; set; }
        public DateTime? exp_DataExport { get; set; }
        public string StatoPreparazione { get; set; }
        public string StatoExport { get; set; }
        public int? NumeroTentativiPreparazione { get; set; }
        public int? NumeroTentativiExport { get; set; }
        public string NoteExport { get; set; }
        public string Login { get; set; }

    }
}
