using Aruba.Business.DTO;
using Aruba.Business.ReadModel;
using Aruba.Interfaces.ReadModel;
using Aruba.WebApi.Client.Notifications;
using System;
using System.Collections.Generic;

namespace Aruba.Workflow.ESecurity.SubConservation
{
    public class OPNotifySuspension : OperationBase<ProcessSubConservationServices, ManageSubConservationServicesResult, NullWorkflowOperationValidator<ProcessSubConservationServices>>
    {
        private const string DateFormat = "dd/MM/yyyy";
        private readonly CUST_ReadModelInterface _custReadModelInterface;
        private readonly DELIVERY_ReadModelInterface _deliveryReadModelInterface ;

        public override bool CanRetry { get { return true; } }

        public override bool CanReverse { get { return true; } }
        
        public OPNotifySuspension(ProcessSubConservationServices parameter) : base(parameter) 
        {
            _custReadModelInterface = new CUST_ReadModelInterface(UserContext);
            _deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);
        }

        public override void Reverse() { }

        public override void Run()
        {
            foreach (var s in Parameter.OperationResults.Results)
            {
                if (s.Success)
                {
                    var srv = _deliveryReadModelInterface.GetSubConservationService(s.ServiceID);

                    NotificationsCaller.SendNotification(
                    serviceType: ServiceTypes.Conservazione,
                    notificationType: NotificationTypes.ServizioScadutoDisabilitato,
                    recipients: new List<Recipient>() {
                        new Recipient(
                            _custReadModelInterface.GetAnagraficaByIDAnagrafica(srv.CustomerID).Email ,
                            AddressTypes.Mail
                        )
                    },
                    parameters: new List<Parameter>()
                    {
                        new Parameter("DATASCADENZA", srv.ExpiresOnUtc.Value.ToString(DateFormat)),
                        new Parameter("USERNAME", srv.UserName)
                    },
                    additionalInfo: new AdditionalInfo
                    {
                        CustomerID = srv.CustomerID,
                        OrderID = srv.OrderID.ToString(),
                        ServiceID = srv.ServiceID,
                        CompanyID = srv.CompanyID,
                        UniqueContextCode = String.Format("DAYS_FROM_EXPIRATION:{0}:{1}", 1, srv.ExpiresOnUtc.Value.ToString(DateFormat))
                    });
                }
            }

            Result = Parameter.OperationResults;
        }
    }
}
