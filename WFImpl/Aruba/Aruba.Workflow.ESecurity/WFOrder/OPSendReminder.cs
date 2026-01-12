using Aruba.Business.DTO;
using Aruba.Business.DTO.ESecurity;
using Aruba.Business.ReadModel;
using Aruba.Interfaces.Esecurity.Interfaces;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using NTF = Aruba.WebApi.Client.Notifications;

namespace Aruba.Workflow.ESecurity
{
    public class OPSendReminder : OperationBase<PaymentReminderSetUp, List<PaymentReminderMailResult>, NullWorkflowOperationValidator<PaymentReminderSetUp>>
    {
        private readonly ISpidBusinessLayer _spidBusinessLayer;
        DELIVERY_ReadModelInterface _deliveryReadModelInterface;
        private readonly DELIVERY_ReadModelInterface _deliveryReadModel;
        private readonly TECHNO_CUST_ReadModelInterface _tECHNO_CUST_ReadModelInterface;

        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return true; } }
        public override void Reverse() { }

        public OPSendReminder(PaymentReminderSetUp parameter, ISpidBusinessLayer spidBusiness) : base(parameter)
        {
            _deliveryReadModel = new DELIVERY_ReadModelInterface(UserContext);
            _deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);
            _tECHNO_CUST_ReadModelInterface = new TECHNO_CUST_ReadModelInterface(UserContext);

            if (spidBusiness == null)
                throw new WorkflowOperationException(MessageCodesESecurity.ERR_OP_MISS_PARAM.AddPar(nameof(OPSendReminder), nameof(ISpidBusinessLayer)));

            _spidBusinessLayer = spidBusiness;
        }

        public override void Run()
        {
            if (Parameter.PaymentReminders == null || !Parameter.PaymentReminders.Any())
                return;

            var sendResults = new List<PaymentReminderMailResult>();

            foreach (var grpReminders in Parameter.PaymentReminders.GroupBy(o => new { o.OrderId, o.DaysFromOrder }))
            {
                var paymentReminder = grpReminders.First();

                var sendResult = new PaymentReminderMailResult()
                {
                    OrderId = paymentReminder.OrderId,
                    MultiOrderId = paymentReminder.MultiOrderId,
                    ServiceId = paymentReminder.ServiceId ?? 0,
                    AnagraficId = paymentReminder.AnagraficId,
                    Interval = paymentReminder.DaysFromOrder
                };

                try
                {
                    //Switch based on values of table COMM_ProductCategories.
                    switch (Parameter.ProductCategoryCode)
                    {
                        case "SUB-CONSERVATION":
                            SendSubConservationNotification(grpReminders.Select(r => r as SubConservationPaymentReminder).ToList());
                            break;
                        case "SPID":
                            SendSPIDNotification(paymentReminder as SpidPaymentReminder);
                            break;
                        default:
                            throw new WorkflowOperationException(MessageCodesESecurity.ERR_PAYMENTREMINDER_INVALID_PRODUCTCATEGORYCODE, string.Format("PRODUCTCATEGORYCODE:{0}", Parameter.ProductCategoryCode));
                    }

                    sendResult.Success = true;
                    sendResults.Add(sendResult);
                }
                catch (Exception e)
                {
                    sendResult.ErrorMessage = e.ToString();
                    sendResults.Add(sendResult);
                }
            }

            Result = sendResults;

            if (sendResults.Any(s => !s.Success))
            {
                var errors = string.Format("ORDER_IDS:{0}", string.Join(",", sendResults.Where(s => !s.Success).Select(s => string.Format("{0}({1})", s.OrderId, s.ErrorMessage))));
                throw new WorkflowOperationException(MessageCodesESecurity.ERR_PAYMENTREMINDER_SOME_ERRORS, errors);
            }
        }
        private void SendSPIDNotification(SpidPaymentReminder esPaymentReminder)
        {
            if (esPaymentReminder == null || !esPaymentReminder.ServiceId.HasValue)
                throw new Exception("SpidPaymentReminder not found.");

            var notificationType = Parameter.ReminderType.Equals(OrderType.FirstOrder)
                                   ? NTF.NotificationTypes.SollecitoPag 
                                   : NTF.NotificationTypes.SollecitoPagRinnovoUpgrade;

            var spidDetails = _spidBusinessLayer.GetSpidServiceDetail(esPaymentReminder.ServiceId.Value);

            if (spidDetails == null)
                throw new Exception("Spid details not found.");

            var anagraficaDetails = _spidBusinessLayer.GetAnagraficaDetails(esPaymentReminder.AnagraficId);

            if (anagraficaDetails == null)
                throw new Exception("anagraficaDetails not found.");

            var parameters = FillSpidParameters(esPaymentReminder, spidDetails, anagraficaDetails);

            NTF.NotificationsCaller.SendNotification(
                NTF.ServiceTypes.SPID,
                notificationType,
                recipients: new List<NTF.Recipient>() { new NTF.Recipient(esPaymentReminder.Email, NTF.AddressTypes.Mail) },
                parameters: parameters,
                languageIsoCode: "it",
                additionalInfo: new NTF.AdditionalInfo
                {
                    CustomerID = esPaymentReminder.AnagraficId,
                    OrderID = esPaymentReminder.OrderId.ToString(),
                    ServiceID = esPaymentReminder.ServiceId,
                    UniqueContextCode = string.Format("OID:{0}_DAYS:{1}", esPaymentReminder.OrderId, esPaymentReminder.DaysFromOrder)
                },
                customInfo: null
            );
        }

        private void SendSubConservationNotification(List<SubConservationPaymentReminder> reminderTypes)
        {
            var paymentReminderTyped = reminderTypes.First();

            if (paymentReminderTyped == null || !paymentReminderTyped.OrderDate.HasValue || !paymentReminderTyped.Cost.HasValue || !paymentReminderTyped.ServiceId.HasValue || !paymentReminderTyped.Duration.HasValue)
                throw new WorkflowOperationException(MessageCodesESecurity.ERR_PAYMENTREMINDER_INVALID_DATA);

            decimal total = reminderTypes.Sum(i => i.Cost.GetValueOrDefault() + i.CostVoucherOrder.GetValueOrDefault());
            var srv = _deliveryReadModelInterface.GetSubConservationService(paymentReminderTyped.ServiceId.Value);
            var orderDetails = Utilities.GetSubConsOrdDetails(reminderTypes.Select(i => new ESecurityOrderItemInternal
            {
                Duration = i.Duration,
                Renew = i.Renew ? 1 : 0,
                Price = i.Cost,
                SaleTypeID = i.SalesTypeId
            }).ToList());
         
            NTF.NotificationsCaller.SendNotification(
                NTF.ServiceTypes.Conservazione,
                NTF.NotificationTypes.SollecitoPag,
                addresses: new List<string>() { paymentReminderTyped.Email },
                parameters: new List<NTF.Parameter>()
                {
                    new NTF.Parameter("DATAORDINE", paymentReminderTyped.OrderDate.Value.ToString("dd/MM/yyyy")),
                    new NTF.Parameter("IDORDINE", paymentReminderTyped.OrderId.ToString()),
                    new NTF.Parameter("LOGIN", srv.Login),
                    new NTF.Parameter("TOTALE", total.ToString("N")),
                    new NTF.Parameter("TOTALEIVAINCLUSA", Utilities.VatValuePrice(total).ToString("N")),
                    new NTF.Parameter("DETTAGLI", orderDetails.Select(o => new
                        {
                            DESCRIZIONE = o.Description,
                            DURATA = o.Duration,
                            TOTALESERVIZIO = o.Total.ToString("N")
                        }).ToArray())

                },
                additionalInfo: new NTF.AdditionalInfo
                {
                    CustomerID = paymentReminderTyped.AnagraficId,
                    OrderID = paymentReminderTyped.OrderId.ToString(),
                    ServiceID = paymentReminderTyped.ServiceId,
                    UniqueContextCode = string.Format("DAYS_FROM_ORDER:{0}", paymentReminderTyped.DaysFromOrder)
                });
        }

        private List<NTF.Parameter> FillSpidParameters(
            SpidPaymentReminder paymentReminderTyped, 
            GetSpidServiceDetailResult spidDetails, 
            CustomerInfoContactData anagraficaDetails)
        {
            if (paymentReminderTyped == null || !paymentReminderTyped.OrderDate.HasValue)
                throw new WorkflowOperationException(MessageCodesESecurity.ERR_PAYMENTREMINDER_INVALID_DATA);

            decimal totalCost = 0;

            var parameters = new List<NTF.Parameter>();

            // blocco identita'
            if (paymentReminderTyped.OtpCost.HasValue)
            {
                totalCost += paymentReminderTyped.OtpCost.Value;
               
                var spidIdentityTypesDescription = spidDetails.SpidIdentityTypesDescription;
                if (string.IsNullOrWhiteSpace(spidIdentityTypesDescription) && spidDetails.ParentServiceID.HasValue)
                    spidIdentityTypesDescription = _spidBusinessLayer.GetSpidServiceDetail(spidDetails.ParentServiceID.Value)?.SpidIdentityTypesDescription;

                parameters.Add(new NTF.Parameter("CREDENZIALESPIDSECTION", "ON"));
                parameters.Add(new NTF.Parameter("NUMEROORDINEOTP", paymentReminderTyped.OtpOrderId.ToString()));
                parameters.Add(new NTF.Parameter("LIVELLOESUPPORTO", spidIdentityTypesDescription));
                parameters.Add(new NTF.Parameter("DURATASPID", string.Format("{0} anno/i", paymentReminderTyped.OtpDuration.Value / 12)));
                parameters.Add(new NTF.Parameter("IMPORTOSENZAIVA", paymentReminderTyped.OtpCost.Value.ToString("0.00")));
            }
            else
                parameters.Add(new NTF.Parameter("CREDENZIALESPIDSECTION", string.Empty));

            // devisu
            if (paymentReminderTyped.DeVisuCost.HasValue && paymentReminderTyped.DeVisuCost.Value > 0)
            {
                totalCost += paymentReminderTyped.DeVisuCost.Value;

                parameters.Add(new NTF.Parameter("RICONOSCIMENTODEVISUSECTION", "ON"));
                parameters.Add(new NTF.Parameter("NUMEROORDINEDEVISU", paymentReminderTyped.DeVisuOrderId.ToString()));
                parameters.Add(new NTF.Parameter("RICONOSCIMENTODEVISU", spidDetails.Description));
                parameters.Add(new NTF.Parameter("IMPORTOSENZAIVADEVISU", paymentReminderTyped.DeVisuCost.Value.ToString("0.00")));
            }
            else
                parameters.Add(new NTF.Parameter("RICONOSCIMENTODEVISUSECTION", string.Empty));

            // credenziali aggiuntive
            if (   paymentReminderTyped.OtpDisplayCardCost.HasValue 
                || paymentReminderTyped.OtpUsbCost.HasValue
                || paymentReminderTyped.OtpDisplayCost.HasValue 
                || paymentReminderTyped.CredentialL3Cost.HasValue)
            {
                parameters.Add(new NTF.Parameter("SUPPORTIAGGIUNTIVISECTION", "ON"));

                string ordersNumber;

                if (paymentReminderTyped.OtpDisplayCardOrderId.HasValue)
                {
                    parameters.Add(new NTF.Parameter("SUPPORTIAGGIUNTIVIDISPLAYCARDSECTION", "ON"));
                    ordersNumber = string.Format("{0}, ", paymentReminderTyped.OtpDisplayCardOrderId.Value);
                    ordersNumber = ordersNumber.Trim().Trim(',');

                    parameters.Add(new NTF.Parameter("NUMEROORDINESUPPORTICARD", ordersNumber));
                    parameters.Add(new NTF.Parameter("QUANTITASUPPORTICARD", string.Format("{0} ", paymentReminderTyped.OtpDisplayCardQuantity.Value)));
                    parameters.Add(new NTF.Parameter("DURATASUPPORTICARD", string.Format("{0} anno/i", paymentReminderTyped.OtpDisplayCardDuration.Value / 12)));
                    parameters.Add(new NTF.Parameter("IMPORTOSENZAIVASUPPORTICARD", paymentReminderTyped.OtpDisplayCardCost.Value.ToString("0.00")));

                    totalCost += paymentReminderTyped.OtpDisplayCardCost.Value;
                }
                else
                    parameters.Add(new NTF.Parameter("SUPPORTIAGGIUNTIVIDISPLAYCARDSECTION", string.Empty));

                if (paymentReminderTyped.OtpDisplayOrderId.HasValue)
                {
                    parameters.Add(new NTF.Parameter("SUPPORTIAGGIUNTIVIOTPSECTION", "ON"));
                    ordersNumber = string.Format("{0}, ", paymentReminderTyped.OtpDisplayOrderId.Value);
                    ordersNumber = ordersNumber.Trim().Trim(',');

                    parameters.Add(new NTF.Parameter("NUMEROORDINESUPPORTI", ordersNumber));
                    parameters.Add(new NTF.Parameter("QUANTITASUPPORTI", string.Format("{0} ", paymentReminderTyped.OtpDisplayQuantity.Value)));
                    parameters.Add(new NTF.Parameter("DURATASUPPORTI", string.Format("{0} anno/i", paymentReminderTyped.OtpDisplayDuration.Value / 12)));
                    parameters.Add(new NTF.Parameter("IMPORTOSENZAIVASUPPORTI", paymentReminderTyped.OtpDisplayCost.Value.ToString("0.00")));

                    totalCost += paymentReminderTyped.OtpDisplayCost.Value;
                }
                else
                    parameters.Add(new NTF.Parameter("SUPPORTIAGGIUNTIVIOTPSECTION", string.Empty));

                if (paymentReminderTyped.OtpUsbOrderId.HasValue)
                {

                    parameters.Add(new NTF.Parameter("SUPPORTIAGGIUNTIVIOTPUSBSECTION", "ON"));
                    ordersNumber = string.Format("{0}, ", paymentReminderTyped.OtpUsbOrderId.Value);
                    ordersNumber = ordersNumber.Trim().Trim(',');

                    parameters.Add(new NTF.Parameter("NUMEROORDINESUPPORTIOTPUSB", ordersNumber));
                    parameters.Add(new NTF.Parameter("QUANTITASUPPORTIOTPUSB", string.Format("{0} ", paymentReminderTyped.OtpUsbQuantity.Value)));
                    parameters.Add(new NTF.Parameter("DURATASUPPORTIOTPUSB", string.Format("{0} anno/i", paymentReminderTyped.OtpUsbDuration.Value / 12)));
                    parameters.Add(new NTF.Parameter("IMPORTOSENZAIVASUPPORTIOTPUSB", paymentReminderTyped.OtpUsbCost.Value.ToString("0.00")));

                    totalCost += paymentReminderTyped.OtpUsbCost.Value;
                }
                else
                    parameters.Add(new NTF.Parameter("SUPPORTIAGGIUNTIVIOTPUSBSECTION", string.Empty));

                if (paymentReminderTyped.CredentialL3OrderId.HasValue)
                {
                    parameters.Add(new NTF.Parameter("SUPPORTIAGGIUNTIVIL3SECTION", "ON"));
                    ordersNumber = string.Format("{0}, ", paymentReminderTyped.CredentialL3OrderId.Value);
                    ordersNumber = ordersNumber.Trim().Trim(',');

                    parameters.Add(new NTF.Parameter("NUMEROORDINESUPPORTIL3", ordersNumber));
                    parameters.Add(new NTF.Parameter("QUANTITASUPPORTIL3", string.Format("{0} ", paymentReminderTyped.CredentialL3Quantity.Value)));
                    parameters.Add(new NTF.Parameter("DURATASUPPORTIL3", string.Format("{0} anno/i", paymentReminderTyped.CredentialL3Duration.Value / 12)));
                    parameters.Add(new NTF.Parameter("IMPORTOSENZAIVASUPPORTIL3", paymentReminderTyped.CredentialL3Cost.Value.ToString("0.00")));

                    totalCost += paymentReminderTyped.CredentialL3Cost.Value;
                }
                else
                    parameters.Add(new NTF.Parameter("SUPPORTIAGGIUNTIVIL3SECTION", string.Empty));

            }
            else
            {
                parameters.Add(new NTF.Parameter("SUPPORTIAGGIUNTIVISECTION", string.Empty));
                parameters.Add(new NTF.Parameter("SUPPORTIAGGIUNTIVIDISPLAYCARDSECTION", string.Empty));
                parameters.Add(new NTF.Parameter("SUPPORTIAGGIUNTIVIOTPUSBSECTION", string.Empty));
                parameters.Add(new NTF.Parameter("SUPPORTIAGGIUNTIVIOTPSECTION", string.Empty));
                parameters.Add(new NTF.Parameter("SUPPORTIAGGIUNTIVIL3SECTION", string.Empty));
            }

            parameters.Add(new NTF.Parameter("IMPORTOSPEDIZIONESENZAIVASUPPORTI", paymentReminderTyped.DeliveryCost.GetValueOrDefault().ToString("0.00")));
            totalCost += paymentReminderTyped.DeliveryCost.GetValueOrDefault();
            totalCost += paymentReminderTyped.TotalDiscount.GetValueOrDefault(0);

            //parameters.Add(new NTF.Parameter("NUMEROORDINE", !string.IsNullOrWhiteSpace(paymentReminderTyped.MultiOrderId) ? paymentReminderTyped.MultiOrderId.Trim() : paymentReminderTyped.OrderId.ToString()));
            parameters.Add(new NTF.Parameter("DATAORDINE", paymentReminderTyped.OrderDate.Value.ToString("dd/MM/yyyy")));
            parameters.Add(new NTF.Parameter("IMPORTOIVAINCLUSA", (totalCost + (totalCost * Int32.Parse(ConfigurationManager.AppSettings["ESecurity.VatRate"]) / 100)).ToString("0.00")));

            //Concateno i servizi acquistati
            var spidServiceDesc = string.Join(", ", new[] {
                spidDetails.SpidIdentityTypesDescription,
                spidDetails.OTPServiceTypeDesc,
                spidDetails.L3ServiceTypeDesc
            }.Where(s => !string.IsNullOrEmpty(s)));

            parameters.Add(new NTF.Parameter("COGNOMEORRAGIONESOCIALE", anagraficaDetails.LastName));
            parameters.Add(new NTF.Parameter("IDMULTIORDINE", !string.IsNullOrEmpty(paymentReminderTyped.MultiOrderId) ? paymentReminderTyped.MultiOrderId : paymentReminderTyped.OrderId.ToString()));
            parameters.Add(new NTF.Parameter("LOGIN", spidDetails.Login));
            parameters.Add(new NTF.Parameter("NOME", anagraficaDetails.FirstName));
            parameters.Add(new NTF.Parameter("SERVIZIOACQUISTATO", spidServiceDesc));
            //parametro aggiunto per popolare la login nel master template
            parameters.Add(new NTF.Parameter("P:LOGIN", spidDetails.Login));

            return parameters;
        }
    }
}
