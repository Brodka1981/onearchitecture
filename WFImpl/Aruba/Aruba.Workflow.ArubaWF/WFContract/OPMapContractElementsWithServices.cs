////////using System;
////////using System.Collections.Generic;
////////using System.Linq;
////////using System.Text;
////////using System.Threading.Tasks;
////////using Aruba.Interfaces.Model;
////////using Aruba.MessageBrokerSystem.Entities;
////////using DTO = Aruba.Business.DTO;

////////namespace Aruba.Workflow.ArubaWF.WFContract
////////{
////////    public class OPMapContractElementsWithServices : OperationBase<List<KeyValuePair<int, int>>, bool, NullWorkflowOperationValidator<List<KeyValuePair<int, int>>>>
////////    {
////////        private List<KeyValuePair<int, int>> ContractsWithServices = null;

////////        public override bool CanReverse
////////        {
////////            get { return true; }
////////        }

////////        public override bool CanRetry
////////        {
////////            get { return true; }
////////        }

////////        public OPMapContractElementsWithServices(List<KeyValuePair<int, int>> parameter) : base(parameter) { }

////////        public override void Run()
////////        {
////////            //From Sprint 12 "leave COMM_ContractElementServices empty"
////////            /*
////////            var modelInterface = new COMM_ModelInterface(UserContext);

////////            foreach (var contractsWithService in Parameter)
////////            {
////////                modelInterface.MapContractElementWithService(contractsWithService.Key, contractsWithService.Value);
////////            }

////////            ContractsWithServices = Parameter;
////////            */ 
////////            Result = true;
////////        }

////////        public override void Reverse()
////////        {
////////            if (ContractsWithServices != null)
////////            {
////////                try
////////                {
////////                    var modelInterface = new COMM_ModelInterface(UserContext);
////////                    modelInterface.ReverseMapContractElementWithService(ContractsWithServices);
////////                }
////////                catch (Exception e)
////////                {
////////                    throw new WorkflowOperationException(MessageCodesContract.ERR_CONTRACT_REVERSE_MAP_CONTRACT_SERVICES_FAILED)
////////                    {
////////                        SystemException = e
////////                    };
////////                }
////////            }
////////        }
////////    }
////////}