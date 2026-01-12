using Aruba.Business.DTO;
using Aruba.Business.ReadModel;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using DTO = Aruba.Business.DTO;
using NTF = Aruba.WebApi.Client.Notifications;

namespace Aruba.Workflow.ArubaWF.WFPayment
{
    public class WFCancelPaymentOrderSdd : WorkflowBase<DTO.CancelPaymentOrderSDDRequest, CancelPaymentOrderSDDResponse, NullWorkflowOperationValidator<DTO.CancelPaymentOrderSDDRequest>>
    {
        public override bool CanReverse => false;
        public override bool CanRetry => false;

        public WFCancelPaymentOrderSdd(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();
            steps.Add(new OPCancelPaymentOrderSdd(Parameter));

            return steps;
        }

        public override void ExecuteNextWorkflowAsync()
        {
            sendMail();
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation) { }

        private void sendMail()
        {
            var anagrafica = GetAnagrafica(UserContext.IDAnagraficaTechnorail);

            var recipients = new List<NTF.Recipient>()
            {
                new NTF.Recipient(anagrafica.Anagrafica.Email,NTF.AddressTypes.Mail)
            };

            var parameters = new List<NTF.Parameter>()
            {
                new NTF.Parameter("ORDERID", Parameter.OrderId.ToString()),
                new NTF.Parameter("ID_MANDATO", GetMandateId(Parameter))
            };

            NTF.NotificationsCaller.SendNotification(
                serviceType: NTF.ServiceTypes.DCSERVICE,
                notificationType: NTF.NotificationTypes.Pagamento_Annullato_Ok,
                recipients: recipients,
                parameters: parameters,
                languageIsoCode: anagrafica.DatiAggiuntivi != null ? anagrafica.DatiAggiuntivi.CommLanguage : string.Empty,
                additionalInfo: new NTF.AdditionalInfo()
                {
                    CompanyID = UserContext.CompanyID,
                    CustomerID = UserContext.IDAnagraficaTechnorail
                }
            );

        }

        private AnagraficaExtended GetAnagrafica(int? IdAnagrafica)
        {
            var custReadModelInterface = new CUST_ReadModelInterface(UserContext);
            AnagraficaExtended anagraphicData = null;

            if (IdAnagrafica.HasValue)
            {
                anagraphicData = custReadModelInterface.GetAnagraficaExtendedByIDAnagrafica(IdAnagrafica.Value);
            }
            else
            {
                throw new WorkflowOperationException(MessageCodesPayment.ERR_PAYMENT_IDANAGRAFICA_ISNULL);
            }

            if (anagraphicData == null || anagraphicData.Anagrafica == null)
            {
                throw new WorkflowOperationException(MessageCodesPayment.ERR_PAYMENT_IDANAGRAFICA_NOT_FOUND.AddPar(IdAnagrafica));
            }

            return anagraphicData;
        }

        private static int? GetMandateId(CancelPaymentOrderSDDRequest par)
        {
            var technorailReadModelInterface = new TECHNO_SERV_ReadModelInterface(null);
            int? idMandato;
            try
            {
                idMandato = technorailReadModelInterface.GetPagamentiSDD(iDOrdine: par.OrderId)
                                                        .Where(pagSDD => pagSDD.RejectedDate == null)
                                                        ?.OrderByDescending(pSDD => pSDD.ReceivedDate)
                                                        ?.FirstOrDefault()
                                                        ?.IDMandato;
            }
            catch (System.Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesPayment.ERR_PAYMENT_GETPAGAMENTISDD_BYORDERID, ex);
            }

            return idMandato;
        }
    }
}
