using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using System;
using System.Collections.Generic;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.ArubaWF.DcServices.MyDatacenter
{
    public class OPSetModuleCustomName : OperationBase<DTO.SetModuleCustomNameParameter, ReadModel.SetModuleCustomNameResult, NullWorkflowOperationValidator<DTO.SetModuleCustomNameParameter>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public OPSetModuleCustomName(DTO.SetModuleCustomNameParameter parameter) : base(parameter)
        {            
        }        
        
        public override void Run()
        {
            var technoServModelInterface = new TECHNO_SERV_ModelInterface(UserContext);
            technoServModelInterface.SetMyDatacenterModuleCustomName(Parameter.ModuleType,Parameter.ModuleId,Parameter.CustomName);
        }

        public override void Reverse()
        {

        }
        
    }
}
