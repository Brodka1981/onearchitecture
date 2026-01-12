using System;
using Aruba.Business.ReadModel;

namespace Aruba.Business.DTO
{
    public class ESecurityOrder
    {
        public AnagraficaExtended AnagraphicData { get; set; }
        public SubConservationOrder SubConservationOrder { get; set; }
        public SpidOrder SpidOrder { get; set; }
        public Nullable<bool> SkipNotification { get; set; }
        public Nullable<bool> UseImportTemplateForNotification { get; set; }

        public string VoucherCode { get; set; }

        public SelectedPaymentType SelectedPayment { get; set; }
        public CustomerInvoiceIdentity CustomerInvoiceIdentity { get; set; }
        public bool IsPaidByThirdParty { get; set; }
        /// <summary>
        /// Serve per settare l'ordine come processato nella tabella ServiceOrdersToProcess
        /// </summary>
        public bool SetOrderProccessed { get; set; }

        public CustomerSubAccount SubAccount { get; set; }
    }
}
