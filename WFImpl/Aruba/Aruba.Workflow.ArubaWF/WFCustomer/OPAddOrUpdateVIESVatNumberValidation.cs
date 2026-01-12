using System;
using System.Configuration;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.ServiceReferences.AnagraficaService;
using Aruba.Business.DTO.Enums;
using Aruba.ServiceReferences;
using Aruba.ServiceReferences.CerberoService;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;
using Aruba.Interfaces.Model;
using Aruba.Business.DTO;

namespace Aruba.Workflow.ArubaWF.WFCustomer
{
    public class OPAddOrUpdateVIESVatNumberValidation : OperationBase<DTO.ValidationVatNumberVIES, bool, NullWorkflowOperationValidator<ValidationVatNumberVIES>>
    {        
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public OPAddOrUpdateVIESVatNumberValidation(DTO.ValidationVatNumberVIES parameter) : base(parameter) { }

        public override void Run()
        {
            var technoCustModelInterface = new TECHNO_CUST_ModelInterface(UserContext);
            technoCustModelInterface.AddOrUpdateVatNumberVIESValidationLog(Parameter);
            Result = true;
        }

        public override void Reverse()
        {
            
        }

        
    }
}
