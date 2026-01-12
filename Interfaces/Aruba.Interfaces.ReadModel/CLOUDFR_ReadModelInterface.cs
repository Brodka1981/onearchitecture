using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Aruba.Interfaces.Common;
using Aruba.CloudFr.DAL;
using Aruba.Business.ReadModel;

namespace Aruba.Interfaces.ReadModel
{
    public class CLOUDFR_ReadModelInterface : ModelInterfaceBase
    {
        ArubaCloudFrDAL dal = new ArubaCloudFrDAL();

        public CLOUDFR_ReadModelInterface(UserContext userContext) : base(userContext) { }

        public FrescomOrderResult GetOrders(int cloudUserID)
        {
            var result = new FrescomOrderResult();
            var user = dal.ArubaCloudFrContext.GetUser(cloudUserID);

            if (user == null)
                throw new Exception(string.Format("Cannot find user with cloudUserID {0}", cloudUserID));

            var orders = dal.ArubaCloudFrContext.GetOrders(user.id);

            result.FrescomOrderList = orders.Select(o =>
            {
                var payment = o.Pagamenti.FirstOrDefault();

                return new FrescomOrder()
                {
                    FirstOrder = o.isPrimoOrdine,
                    Id = o.id,
                    NetValue = o.importo,
                    OrderDate = o.DataCreazione,
                    Payed = payment != null, 
                    PayedValue = o.totale, 
                    PaymentDate = payment != null ? (DateTime?)payment.DataPagamento: null,
                    PaymentId = payment != null ? (int?)payment.id : null,
                    Status = o.OrdiniStato.descrizione,
                    PaymentReference = payment != null ? payment.RifPagamento : "",
                    PaymentType = payment != null ? payment.PagamentiTipoPagamento.descrizione : "",
                    VatPercent = o.percIva,
                    VatExempt = o.utente.isVatExempt,
                    VoucherCode = o.Voucher != null ? o.Voucher.codice : null,
                };
            }).ToList();

            return result;
        }
    }
}
