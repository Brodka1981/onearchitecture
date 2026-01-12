using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Technorail.DAL;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.ArubaWF.DcServices.MyDatacenter
{
    public class WFMyDatacenterSetServiceDisposed : WorkflowBase<DTO.MyDatacenterBoxStorageSetServiceDisposedParameter, bool, NullWorkflowOperationValidator<DTO.MyDatacenterBoxStorageSetServiceDisposedParameter>>
    {
        private TECHNO_SERV_ModelInterface _technoServModelInterface;
        private TECHNO_SERV_ReadModelInterface _technoServReadModelInterface;

        public WFMyDatacenterSetServiceDisposed(MessageBrokerRequest message) : base(message) { }

        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            ArubaTechnorailDAL dalTechnorail = new ArubaTechnorailDAL();

            _technoServModelInterface = new TECHNO_SERV_ModelInterface(UserContext, dalTechnorail);
            _technoServReadModelInterface = new TECHNO_SERV_ReadModelInterface(UserContext, dalTechnorail);

            var steps = new ObservableCollection<IOperationBase>();

            var operationPar = Parameter;
            switch (Parameter.ServiceType)
            {
                case DTO.Enums.MyDatacenterModuleType.BoxStorage:
                    {
                        DbContextTransaction technorailTransaction = dalTechnorail.ArubaTechnorailContext.Database.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
                        steps.Add(new OPMyDatacenterSetBoxStorageDisposed(operationPar, _technoServModelInterface, _technoServReadModelInterface, technorailTransaction));

                        break;
                    }
            }

            return steps;
        }

        public override bool GetResult()
        {
            var result = GetStepOperation<OPMyDatacenterBoxStorageStartExpiredServiceDeletion>().Result;
            return result.Success;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
        }
    }
}
