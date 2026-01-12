using Aruba.Business.ReadModel.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class CloudRechargeOrder
    {
        public int OrderID { get; set; }
        public Nullable<System.DateTime> OrderDate { get; set; }
        public int ItemsID { get; set; }
        public Nullable<decimal> Cost { get; set; }
        public Nullable<int> PaymentsTypeID { get; set; }
        public int CloudComputingID { get; set; }
        public int LoginID { get; set; }
        public CloudServiceState CloudStatus { get; set; }
        public Nullable<decimal> SMSThreshold { get; set; }
        public string Login { get; set; }
        public CloudRechargeStatus RechargeStatus { get; set; }
        public CloudComputingServiceType CloudComputingServiceType { get; set; }
        public string ResellerTag { get; set; }
        public string ResellerName { get; set; }
        public string Language { get; set; }
        public int? CompanyID { get; set; }
        public int? ParentCompanyID { get; set; }
        public int CustomerCode { get; set; }
        public ValidationVatNumberVIESState ViesState { get; set; }
        public bool Rephrased { get; set; }
        public CloudRechargeContext RechargeContext { get; set; }
        public int? UserId { get; set; }
        public int? IDAreaVendita { get; set; }
        public string CodiceVoucher { get; set; }
        public int? IDServizioAddebitoAutomatico { get; set; }
        public int? IDArticoloItems { get; set; }
        public decimal ImportoDaRicaricare { get; set; }
    }

    public class CloudOrderItem
    {
        public int IDItems { get; set; }
        public int? IDOrdine { get; set; }
        public int? IDArticolo { get; set; }
        public int? IDAreaVendita { get; set; }
        public int? IDAnagFat { get; set; }
        public int? CodiceAnagrafico { get; set; }
        public string Descrizione { get; set; }
        public decimal? CostoUnitario { get; set; }
        public decimal? Costo { get; set; }
        public decimal? CostoFuturo { get; set; }
        public bool? FlagArticoloRinnovo { get; set; }
        public int Durata { get; set; }
        public int Quantita { get; set; }
        public bool FlagDisdetto { get; set; }
        public bool FlagEvaso { get; set; }
        public DateTime? DataEvasione { get; set; }
        public DateTime? DataInizioCompetenza { get; set; }
        public DateTime? DataFineCompetenza { get; set; }
        public int Rinnovo { get; set; }
        public int? IDStatusArticoli { get; set; }
        public int? IDCollegamento { get; set; }
        public string NomeTabCollegamento { get; set; }
        public int? IDPagamento { get; set; }
        public int? IDTipoPagamenti { get; set; }
        public bool FlagFatturaChiusura { get; set; }
        public short? TipoModifica { get; set; }
        public int? IDTipoConversione { get; set; }
        public int? IDTipoVendita { get; set; }
        public int? IDOffertaVendita { get; set; }
        public bool FlagPerditaCredito { get; set; }
        public int? IDPacchettoOrdinato { get; set; }

    }

    public class CloudOrderItemWithRechargeDetail : CloudOrderItem
    {
        public CloudOrderItemDetail Detail { get; set; }
    }


    public class CloudOrderItemDetail
    {
        public int OrderDetailId { get; set; }
        public int CloudComputingId { get; set; }
        public int ItemsId { get; set; }
        public int StatusId { get; set; }
        public DateTime? LastUdateDate { get; set; }
    }

    public class RephraseOrdersCloudResponse
    {
        private List<RephraseOrdersCloudResponseOrder> _orders;
        public List<RephraseOrdersCloudResponseOrder> Orders
        {
            get { return _orders ?? (_orders = new List<RephraseOrdersCloudResponseOrder>()); }
            set { _orders = value; }
        }

        public string LogInfo { get; set; }
    }

    public class RephraseOrdersCloudResponseOrder
    {
        public int CancelledOrder { get; set; }
        public int RephrasedOrder { get; set; }
        public int ServiceID { get; set; }
        public string Login { get; set; }
    }

}
