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
using System.Collections.Generic;
using System.Linq;

namespace Aruba.Workflow.ArubaWF.WFOrder
{
    public class OPModifyOrder : OperationBase<DTO.ModifiedOrderStatus, bool, ModifyOrderValidator>
    {
        private COMM_ModelInterface modelInterface;

        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return true; } }

        public OPModifyOrder(DTO.ModifiedOrderStatus parameter) : base(parameter) { }

        public override void Run()
        {
            try
            {
                modelInterface = new COMM_ModelInterface(UserContext);
                modelInterface.UpdateOrderStatus(Parameter, ContextUserName);

                Result = true;
            }
            catch (WorkflowOperationException wex)
            {
                throw wex;
            }
            catch (Exception e)
            {
                throw new WorkflowOperationException(MessageCodesOrder.ERR_UPDATE_ORDER_FAILED)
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
