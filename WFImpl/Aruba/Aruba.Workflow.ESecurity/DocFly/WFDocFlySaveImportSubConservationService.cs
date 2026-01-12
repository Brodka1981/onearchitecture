using Aruba.Interfaces.Model;
using Aruba.MessageBrokerSystem.Entities;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using DTO = Aruba.Business.DTO.ESecurity;

namespace Aruba.Workflow.ESecurity.DocFly
{
    public class WFDocFlySaveImportSubConservationService :  WorkflowBase<DTO.SaveDocFlyImportSubConservationServiceRequest, DTO.SaveDocFlyImportSubConservationServiceResponse, NullWorkflowOperationValidator<DTO.SaveDocFlyImportSubConservationServiceRequest>>
    {
        DELIVERY_ModelInterface _deliveryModelInterface;
        public override bool CanRetry
        {
            get
            {
                return false;
            }
        }

        public override bool CanReverse
        {
            get
            {
                return false;
            }
        }

        public WFDocFlySaveImportSubConservationService(MessageBrokerRequest message): base(message)
        {
        }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            _deliveryModelInterface = new DELIVERY_ModelInterface(UserContext);

            var steps = new ObservableCollection<IOperationBase>();
            steps.Add(new OPDocFlySaveImportSubConservationService(Parameter, _deliveryModelInterface));
            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {

        }
        public override void ExecuteNextWorkflowAsync()
        {

            var invoiceParameter = new Aruba.Business.DTO.SetInvoicingDataRequest() {
                    AppName = Message.AppName,
                    ClientIP = ClientIP,
                    IDCompany = CompanyID ?? 1,
                    Operator = UserContext.UserName,
                    CustomerInvoiceIdentity = Parameter.CustomerInvoiceIdentity,
                    Login = Parameter.Login,
                    InvoicePec = Parameter.CustomerInvoiceIdentity.InvoicePec,
                    SdiCode = Parameter.CustomerInvoiceIdentity.SdiCode,
                    Services = new List<Business.DTO.InvoiceDataService>(){
                            new Business.DTO.InvoiceDataService() {
                                    IdService = GetResult().ServiceId,
                                    ServiceDescription = "Conservazione Sostitutiva",
                                    ServiceType = Aruba.Business.DTO.Enums.InvoiceServiceType.ConservazioneSostitutiva
                                    }
                            },
                    Orders = new List<int>()
                    };

            base.ExecuteWorkflowAsync("Aruba.Workflow.ArubaWF", "Aruba.Workflow.ArubaWF.WFInvoice.WFSetInvoiceData", invoiceParameter);
        }



        public override DTO.SaveDocFlyImportSubConservationServiceResponse GetResult()
        {
            var docFlySaveImportSubConservationService = GetStepOperation<OPDocFlySaveImportSubConservationService>();

            return docFlySaveImportSubConservationService.Result;
        }
    }
}
