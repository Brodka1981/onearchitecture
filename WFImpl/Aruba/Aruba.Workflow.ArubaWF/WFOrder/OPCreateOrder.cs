////////using System;
////////using System.Configuration;
////////using Aruba.Interfaces.ReadModel;
////////using Aruba.MessageBrokerSystem.Entities;
////////using Aruba.ServiceReferences.AnagraficaService;
////////using Aruba.Business.DTO.Enums;
////////using Aruba.ServiceReferences;
////////using Aruba.ServiceReferences.CerberoService;
////////using DTO = Aruba.Business.DTO;
////////using ReadModel = Aruba.Business.ReadModel;
////////using Aruba.Interfaces.Model;


////////namespace Aruba.Workflow.ArubaWF.WFOrder
////////{
////////    public class OPCreateOrder : OperationBase<DTO.OrderInternal, string, NullWorkflowOperationValidator<DTO.OrderInternal>>
////////    {
////////        private COMM_ModelInterface _modelInterface;
////////        private COMM_ReadModelInterface _readModelInterface;

////////        public override bool CanReverse { get { return true; } }
////////        public override bool CanRetry { get { return true; } }
////////        private int OrderID;

////////        public OPCreateOrder(DTO.OrderInternal parameter) : base(parameter) { }

////////        public override void Run()
////////        {
////////            try
////////            {
////////                _modelInterface = new COMM_ModelInterface(UserContext);
////////                _readModelInterface = new COMM_ReadModelInterface(UserContext);
////////                string orderCode;
////////                OrderID = _modelInterface.AddOrder(Parameter, ContextUserName,out orderCode);

////////                if (orderCode != null)
////////                {
////////                    Result = orderCode;
////////                }
////////                else
////////                {
////////                    throw new WorkflowOperationException(MessageCodesOrder.ERR_CREATE_ORDER_FAILED)
////////                    {
////////                        SystemException = new Exception("OPCreateOrder failed")
////////                    };
////////                }
////////            }
////////            catch (WorkflowOperationException wex)
////////            {
////////                throw wex;
////////            }
////////            catch (Exception e)
////////            {
////////                throw new WorkflowOperationException(MessageCodesOrder.ERR_CREATE_ORDER_FAILED)
////////                {
////////                    SystemException = e
////////                };
////////            }
////////        }

////////        public override void Reverse()
////////        {
////////            if (Result != null)
////////            {
////////                if (_modelInterface == null)
////////                    _modelInterface = new COMM_ModelInterface(UserContext);
////////                _modelInterface.DeleteOrder(OrderID);

////////            }
////////        }



////////    }
////////}
