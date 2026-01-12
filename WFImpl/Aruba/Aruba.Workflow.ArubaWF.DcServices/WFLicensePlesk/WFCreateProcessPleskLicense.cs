using Aruba.MessageBrokerSystem.Entities;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.ArubaWF.DcServices
{
    public class WFCreateProcessPleskLicense : WorkflowBase<DTO.RequestCreateProcessPleskLicense, ReadModel.ResponseCreateProcessPleskLicense, WFCreateProcessPleskLicenseValidator>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public WFCreateProcessPleskLicense(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();

            var operationPar = Parameter;
            steps.Add(new OPCreateProcessPleskLicense(operationPar));

            if (Parameter.PleskMethods == ReadModel.Enums.PleskMethods.TerminateKey)
            {
                steps.Add(new OPRemovePleskFromServerScheda(new DTO.RequestRemovePleskFromServerScheda()));
            }
            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
            if (operation is OPRemovePleskFromServerScheda)
            {
                var currentStep = operation as OPRemovePleskFromServerScheda;
                var createProcessPleskLicenseResult = GetStepOperation<OPCreateProcessPleskLicense>().Result;

                currentStep.Parameter.IdCreateProcessPleskLicense = createProcessPleskLicenseResult.IdCreateProcessPleskLicense;
                currentStep.Parameter.ServiceID = Parameter.RequestTerminateKey.ServiceID;
            }
        }

        public override ReadModel.ResponseCreateProcessPleskLicense GetResult()
        {
            return GetStepOperation<OPCreateProcessPleskLicense>().Result;
        }
    }
}
