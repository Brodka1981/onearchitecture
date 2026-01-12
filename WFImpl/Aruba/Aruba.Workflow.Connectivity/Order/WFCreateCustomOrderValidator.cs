using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Connectivity.Common;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity.Order
{
    public class WFCreateCustomOrderValidator : WorkflowOperationValidatorBase<DTO.FiberServiceCreateCustomOrderRequest>
    {
        public override void Validate(DTO.FiberServiceCreateCustomOrderRequest request)
        {
            if (request == null)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_GENERIC_INVALIDREQUEST);
            }

            if (request.ServiceId < 1)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_FIBEROPERATION_SERVICENOTSPECIFIED);
            }

            if (string.IsNullOrWhiteSpace(request.OperatorName))
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_FIBEROPERATION_OPERATORNOTSPECIFIED);
            }

            var deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);
            var service = deliveryReadModelInterface.GetFiberService(request.ServiceId);
            if (service == null)
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_FIBEROPERATION_SERVICENOTEXIST);

            if (!request.Products.Any())
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_FIBERSERVICE_CREATE_ORDER_NOTARTICLESPECIFIED);
            }

            List<string> productCode = ConfigurationManager.AppSettings.Get("Fiber.CustomOrder.EnabledProductCodes").ToString().Split(';').ToList();            
            foreach (var product in request.Products)
            {
                if (string.IsNullOrEmpty(product.ProductCode))
                    throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_FIBERSERVICE_CREATE_ORDER_NOTPRODUCTCODESPECIFIED);

                if (!productCode.Contains(product.ProductCode))
                    throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_FIBERSERVICE_CREATE_ORDER_PRODUCTCODE_NOT_VALID);

                if (product.Price <= 0)
                    throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_FIBERSERVICE_CREATE_ORDER_PRICENOTSPECIFIED);
            }
        }
    }
}
