using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class IntranetOrderResult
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
        /// Total cost of all orders
        /// </summary>
        public decimal TotalCost { get; set; }

        /// <summary>
        /// Total cost of evaded orders
        /// </summary>
        public decimal TotalCostEvadedOrders { get; set; }

        /// <summary>
        /// Total cost of awaiting payment orders
        /// </summary>
        public decimal TotalCostWaitingOrders { get; set; }

        /// <summary>
        /// Intranet Order List
        /// </summary>
        public List<IntranetOrder> IntranetOrderList { get; set; }
    }

    public class IntranetOrder
    {
        public string Login { get; set; }
        public int IdAnagrafica { get; set; }
        public decimal ImportoRicarica { get; set; }
        public string CodicePromozione { get; set; }
        public TipoPagamento TipoPagamento { get; set; }
        public Owner DettagliIntestatario { get; set; }
        public string IPAddressRequest { get; set; }
        public int IDRivAna { get; set; }
        public AreaVendita AreaVendita { get; set; }
        public STD_TipoUtente TipoUtente { get; set; }
        public int? IDCoupon { get; set; }
        public CloudUserType UserType { get; set; }
        public string FriendCode { get; set; }
        public int IDCloud { get; set; }
        public int IDOrdine { get; set; }
        public DateTime DataOrdine { get; set; }
        public int? StatoOrdine { get; set; }
        public int StatoPagamento { get; set; }
        public DateTime? DataPagamento { get; set; }
        public int StatoCloud { get; set; }
        public int IDPagamento { get; set; }
        public int? UserID { get; set; }
        public string Country { get; set; }
        public LanguageType? Language { get; set; }
        public DateTime? DataEvasione { get; set; }
        public bool IsFirstOrder { get; set; }
        public bool IsCommercialOrder { get; set; }
        public int ContractId { get; set; }
        public decimal? VatRate { get; set; }
        public string VoucherCode { get; set; }
        public bool IsAutoRecharge { get; set; }
        public int? IdItems { get; set; }
        public bool? Annullato { get; set; }
        public bool IsFinalBalance { get; set; }
        public bool BloccoFatturazione { get; set; }
        public string OrderType { get; set; }
        public int? CloudCouponTypeID { get; set; }
        public decimal? CouponValue { get; set; }
    }
}