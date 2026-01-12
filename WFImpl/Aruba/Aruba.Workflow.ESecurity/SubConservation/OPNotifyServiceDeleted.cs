using Aruba.MessageBrokerSystem.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;
using NTF = Aruba.WebApi.Client.Notifications;
using Aruba.Interfaces.ReadModel;

namespace Aruba.Workflow.ESecurity.SubConservation
{
    public class OPNotifyServiceDeleted : OperationBase<DTO.ProcessSubConservationServices, ReadModel.ManageSubConservationServicesResult, NullWorkflowOperationValidator<DTO.ProcessSubConservationServices>>
    {
      
        public OPNotifyServiceDeleted(DTO.ProcessSubConservationServices parameter) : base(parameter)
        {
        }

        public override bool CanRetry
        { get { return true; } }

        public override bool CanReverse
        { get { return true; } }

        public override void Reverse()
        {
          
        }

        public override void Run()
        {

            var _deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);
            var _custReadModelInterface = new CUST_ReadModelInterface(UserContext);
            foreach (var s in Parameter.OperationResults.Results)
            {                
                if (s.Success)
                {
                   var srv = _deliveryReadModelInterface.GetSubConservationService(s.ServiceID, true);
                  
                   NTF.NotificationsCaller.SendNotification(
                   NTF.ServiceTypes.Conservazione,
                   NTF.NotificationTypes.CancellazioneContenuti,
                   addresses: new List<string>() { _custReadModelInterface.GetAnagraficaByIDAnagrafica(srv.CustomerID).Email },
                   parameters: new List<NTF.Parameter>()
                   {
                    new NTF.Parameter("DATASCADENZA", srv.ExpiresOnUtc.Value.ToString("dd/MM/yyyy")),
                    new NTF.Parameter("USERNAME", srv.UserName)                   
                   },
                   additionalInfo: new NTF.AdditionalInfo
                   {
                       CustomerID = srv.CustomerID,
                       OrderID = s.OrderID.HasValue ? s.OrderID.Value.ToString() : string.Empty,
                       ServiceID = srv.ServiceID,
                       CompanyID  = srv.CompanyID                       
                   });

                }
            }

            Result = Parameter.OperationResults;
        }
    }
}
