using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Technorail.DAL;
using System.Collections.ObjectModel;
using System.Data.Entity;
using DTO = Aruba.Business.DTO;
using RM = Aruba.Business.ReadModel;

namespace Aruba.Workflow.ArubaWF.DcServices
{
    public class WFProcessSDTuxCareELS : WorkflowBase<DTO.ProcessSDTuxCareELSParameter, RM.ProcessSDTuxCareELSResponse, NullWorkflowOperationValidator<DTO.ProcessSDTuxCareELSParameter>>
    {
        public override bool CanReverse { get { return true; } }

        public override bool CanRetry { get { return true; } }

        public WFProcessSDTuxCareELS(MessageBrokerRequest message) : base(message) { }

        private COMM_ReadModelInterface _commReadModelInterface;
        private TECHNO_COMM_ModelInterface _technoCommModelInterface;
        private TECHNO_COMM_ReadModelInterface _technoCommReadModelInterface;
        private TECHNO_SERV_ReadModelInterface _technoServReadModelInterface;

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            _commReadModelInterface = new COMM_ReadModelInterface(UserContext);
            _technoCommModelInterface = new TECHNO_COMM_ModelInterface(UserContext);
            _technoCommReadModelInterface = new TECHNO_COMM_ReadModelInterface(UserContext);
            _technoServReadModelInterface = new TECHNO_SERV_ReadModelInterface(UserContext);

            var steps = new ObservableCollection<IOperationBase>
            {
                new OPProcessSDTuxCareELS(Parameter, _commReadModelInterface, _technoCommModelInterface, _technoCommReadModelInterface, _technoServReadModelInterface),
            };

            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
        }
    }
}
