using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using System;
using System.Collections.Generic;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.ArubaWF.DcServices.MyDatacenter
{
    public class OPSetModuleLinkedServers : OperationBase<DTO.SetModuleLinkedServersParameter, ReadModel.SetModuleLinkedServersResult, NullWorkflowOperationValidator<DTO.SetModuleLinkedServersParameter>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public OPSetModuleLinkedServers(DTO.SetModuleLinkedServersParameter parameter) : base(parameter)
        {            
        }        
        
        public override void Run()
        {
            var technoServModelInterface = new TECHNO_SERV_ModelInterface(UserContext);
            technoServModelInterface.SetMyDatacenterModuleLinkedServers(Parameter.ModuleServerId,Parameter.ModuleType,Parameter.ModuleId,Parameter.Active);
        }

        public override void Reverse()
        {

        }
        
    }
}
