using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Aruba.MessageBrokerSystem.Entities;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;
using Aruba.Business.DTO;
using Aruba.Business.DTO.Enums;
using System.Configuration;
using Aruba.Interfaces.ReadModel;
using Aruba.Business.ReadModel;

namespace Aruba.Workflow.ArubaWF.WFResetPassword
{
    public class WFResetPassword : WorkflowBase<DTO.PasswordResetDetailsSecure, PasswordResetInfo, PutPasswordResetValidator>
    { 
        
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public WFResetPassword(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();

            var operationPar = Parameter;
            steps.Add(new OPResetPassword(operationPar));

            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
        }

    }
}
