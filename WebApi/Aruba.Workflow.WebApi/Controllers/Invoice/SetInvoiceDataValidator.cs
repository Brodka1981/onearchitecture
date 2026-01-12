using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using System;
using DTO = Aruba.Business.DTO;

namespace Aruba.Workflow.WebApi.Controllers.Invoice
{
    public class SetInvoiceDataValidator : ApiControllerValidatorBase<DTO.SetInvoiceDataDto>
    {
        private readonly TECHNO_COMM_ReadModelInterface _technoCustReadModel;

        public SetInvoiceDataValidator(ApiControllerBase controller) : base(controller)
        {
            _technoCustReadModel = new TECHNO_COMM_ReadModelInterface(controller.UserContext);
        }

        public override void Validate(DTO.SetInvoiceDataDto body)
        {
            
            var idAnagrafica = Controller.UserContext.IDAnagraficaTechnorail;

            foreach(var orderId in body.Orders)
            {
                var orderDetails = _technoCustReadModel.GetOrderDetail(orderId);

                if (!idAnagrafica.HasValue || (idAnagrafica.HasValue && idAnagrafica.Value != orderDetails.IDAnagrafica.Value))
                {
                    throw new WorkflowOperationException(MessageCodesInvoice.ERR_SETINVOICEDATA_INVALID_ORDER.AddPar(Controller.UserContext.UserName, orderId));
                }
            }
        }
    }
}