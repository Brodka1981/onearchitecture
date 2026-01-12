using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class CommContractsSAPContractsCloudComputingData
    {
        public int? CustomerID { get; set; }
        public string Login { get; set; }
        public string CloudLogin { get; set; }
        public string CodiceContratto { get; set; }
        public string Cloud_CodiceContratto { get; set; }
        public string Contr_CodiceContratto { get; set; }
        public int IDCloudComputing { get; set; }
        public int FlexibleContractID { get; set; }
        public int? CommContractsID { get; set; }
        public int idVersione { get; set; }
        public DateTime? DataContratto { get; set; }
        public DateTime? DataDecorrenza { get; set; }
        public DateTime? DataScadenza { get; set; }
        public int? MesiDurataContratto { get; set; }
        public bool AutoRinnovabile { get; set; }
        public int MesiDurataRinnovo { get; set; }
        public int? idTerminiPagamento { get; set; }
        public int? idTerminiPagamentoOneTime { get; set; }
        public string TipoPagamenti { get; set; }
        public int? idTipoFatturazione { get; set; }
        public int? Cloud_idTipoFatturazione { get; set; }
        public int? Contr_idTipoFatturazione { get; set; }
        public decimal? MonthlyCommitment { get; set; }
        public string Cli_email { get; set; }
        public string Cli_Telefono { get; set; }
        public string CodiceOfferta { get; set; }
        public string PurchaseOrder { get; set; }
        public string CodiceCIG { get; set; }
        public string CodiceOffertaCorrente { get; set; }
        public DateTime? InizioValidita { get; set; }
        public decimal? PrezzoNettoUnitarioUnaTantum { get; set; }
        public string Contr_BillingNote { get; set; }
        public string Cloud_Note_Utente { get; set; }
        public DateTime Cloud_Note_Timestamp { get; set; }
        public string Cloud_Note_NotaInterna { get; set; }
        public bool BloccoFatturazione { get; set; }
        public bool? Contr_BloccoFatturazione { get; set; }
        public int IDStato { get; set; }
        public bool? IsDisabled { get; set; }
        public bool? IsMigrated { get; set; }
        public string MigrationNote { get; set; }
        public DateTime? ContractExpirationDate { get; set; }
        public bool? Contr_NegotiationInProgress { get; set; }
        public bool? Contr_IsProcessing { get; set; }
        public DateTime? NextRenewServiceDate { get; set; }
        public bool? IsDraft { get; set; }
        public bool? HasPendingDraft { get; set; }
    }
}
