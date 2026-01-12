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


namespace Aruba.Workflow.ArubaWF.WFServiceContract
{
    public class OPPostServiceContractNoteAdmin : OperationBase<DTO.ServiceContractNote, bool, NullWorkflowOperationValidator<DTO.ServiceContractNote>>
    {
        private COMM_ModelInterface _modelInterface;
        private COMM_ReadModelInterface _readModelInterface;

        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public OPPostServiceContractNoteAdmin(DTO.ServiceContractNote parameter) : base(parameter) { }

        public override void Run()
        {
            try
            {
                _modelInterface = new COMM_ModelInterface(UserContext);
                _readModelInterface = new COMM_ReadModelInterface(UserContext);
                try
                {
                    _modelInterface.InsertServiceContractNoteAdmin(Parameter);
                }
                catch (Exception e)
                {
                    throw e;
                }

                Result = true;              
            }
            catch (WorkflowOperationException wex)
            {
                throw wex;
            }
            catch (Exception e)
            {
                throw new WorkflowOperationException(MessageCodesServiceContract.ERR_POST_SERVICECONTRACTNOTE_FAILED)
                {
                    SystemException = e
                };
            }
        }

        public override void Reverse()
        {
          
        }
    }
}
