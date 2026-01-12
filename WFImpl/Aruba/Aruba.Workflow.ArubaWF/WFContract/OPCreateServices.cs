////////using System;
////////using System.Collections.Generic;
////////using System.Linq;
////////using System.Text;
////////using System.Threading.Tasks;
////////using Aruba.Interfaces.Model;
////////using Aruba.Interfaces.ReadModel;
////////using Aruba.MessageBrokerSystem.Entities;
////////using DTO = Aruba.Business.DTO;

////////namespace Aruba.Workflow.ArubaWF.WFContract
////////{
////////    public class OPCreateServices : OperationBase<List<int>, List<KeyValuePair<int, int>>, NullWorkflowOperationValidator<List<int>>>
////////    {
////////        private List<int> servicesID;

////////        public override bool CanReverse
////////        {
////////            get { return true; }
////////        }

////////        public override bool CanRetry
////////        {
////////            get { return true; }
////////        }

////////        public OPCreateServices(List<int> parameter) : base(parameter) { }

////////        public override void Run()
////////        {
////////            try
////////            {
////////                var modelInterface = new SERV_ModelInterface(UserContext);
////////                var readModelInterface = new COMM_ReadModelInterface(UserContext);

////////                var provisioningData = readModelInterface.GetContractElementProvisioningParametersByContractID(Parameter);
////////                var internalProvisioningData = readModelInterface.GetProductInternalProvisioningParametersByContractID(Parameter);
////////                Result = modelInterface.InsertServices(provisioningData, internalProvisioningData);

////////                servicesID = Result.Select(x => x.Value).ToList();
////////            }
////////            catch (Exception e)
////////            {
////////                throw new WorkflowOperationException(MessageCodesContract.ERR_CONTRACT_ACTIVATE_CONTRACT_FAILED)
////////                {
////////                    SystemException = e
////////                };
////////            }
////////        }
        
////////        public override void Reverse()
////////        {
////////            if (servicesID != null)
////////            {
////////                try
////////                {
////////                    var modelInterface = new COMM_ModelInterface(UserContext);

////////                    modelInterface.ReverseCreateService(servicesID);
////////                }
////////                catch (Exception e)
////////                {
////////                    throw new WorkflowOperationException(MessageCodesContract.ERR_CONTRACT_REVERSE_CREATE_SERVICE_FAILED)
////////                    {
////////                        SystemException = e
////////                    };
////////                }
////////            }
////////        }
////////    }
////////}
