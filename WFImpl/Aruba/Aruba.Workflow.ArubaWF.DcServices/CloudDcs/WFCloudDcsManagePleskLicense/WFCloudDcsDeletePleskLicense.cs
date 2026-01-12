using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Technorail.DAL;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.ArubaWF.DcServices.CloudDcs
{
    public class WFCloudDcsDeletePleskLicense : WorkflowBase<DTO.RequestTerminateKey, ReadModel.ResponseCreateProcessPleskLicense, NullWorkflowOperationValidator<DTO.RequestTerminateKey>>
    {
        public override bool CanReverse { get { return true; } }

        public override bool CanRetry { get { return true; } }

        public WFCloudDcsDeletePleskLicense(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();
            var operationPar = Parameter;

            ArubaTechnorailDAL dalTechnorail = new ArubaTechnorailDAL();
            DbContextTransaction technorailTransaction = dalTechnorail.ArubaTechnorailContext.Database.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);

            steps.Add(new OPCloudDcsDeletePleskLicense(operationPar));
            steps.Add(new OPCloudDcsDeletePleskLicenseFromServerScheda(new DTO.CloudDcsDeletePleskLicenseFromServerSchedaParameters()));

            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
            if (operation is OPCloudDcsDeletePleskLicenseFromServerScheda)
            {
                var currentStep = operation as OPCloudDcsDeletePleskLicenseFromServerScheda;
                var createProcessPleskLicenseResult = GetStepOperation<OPCloudDcsDeletePleskLicense>().Result;

                currentStep.Parameter.IdCreateProcessPleskLicense = createProcessPleskLicenseResult.IdCreateProcessPleskLicense;
                currentStep.Parameter.ServiceID = Parameter.ServiceID;
            }
        }
    }
}
