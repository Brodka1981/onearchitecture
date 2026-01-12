using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using Aruba.Business.DTO;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;

namespace Aruba.WebApi.DcService.Controllers.MyDatacenter
{
    public class MyDatacenterValidator : ApiControllerValidatorBase<DTO.MyDatacenterOrder>
    {
        private COMM_ReadModelInterface _commReadModelInterface;
        private TECHNO_SERV_ReadModelInterface _technoServReadModelInterface;
        private List<ReadModel.CatalogRuleInfo> catalogRules = new List<ReadModel.CatalogRuleInfo>();
        private int? _loginID;

        private Dictionary<string, ReadModel.ProductInternal> orderProducts = new Dictionary<string, ReadModel.ProductInternal>();
        private Dictionary<string, int> orderProductIDs = new Dictionary<string, int>();
        private List<string> orderProductCodes = new List<string>();

        public MyDatacenterValidator(ApiControllerBase controller) : base(controller)
        {
            _commReadModelInterface = new COMM_ReadModelInterface(controller.UserContext);
            _technoServReadModelInterface = new TECHNO_SERV_ReadModelInterface(controller.UserContext);
            _loginID = (controller.UserContext != null) ? controller.UserContext.IDLoginTechnorail : null;
        }



        public override void Validate(MyDatacenterOrder order)
        {

            if (order.ModuleOrders == null || order.ModuleOrders.Count == 0)
            {
                throw new WorkflowOperationException(MessageCodesMyDatacenter.ERR_MYDC_NO_ORDERS);
            }

            if (order.ModuleOrders.Any(x => x.ServiceID.HasValue) && _loginID.HasValue)
            {
                //checking if user is trying to renew his own services
                var ordersToRenew = order.ModuleOrders.Where(x => x.ServiceID.HasValue).Select(x => new ReadModel.MyDatacenterModuleIdentifier(x.ServiceID.Value, (ReadModel.Enums.MyDatacenterModuleType)x.ModuleType)).ToList();
                ReadModel.CheckMyDatacenterOwnerResult checkOwner = _technoServReadModelInterface.CheckMyDatacenterServicesOwner(ordersToRenew, _loginID.Value);
                if (!checkOwner.Success)
                {
                    throw new WorkflowOperationException(MessageCodesMyDatacenter.ERR_MYDC_SERVICE_INACTIVE.AddPar(checkOwner.ErrorModule.ModuleId, checkOwner.ErrorModule.ModuleType));
                }
            }

            //check that each product is in catalogue (only for first purchase orders)
            TryToCheckCatalog(order);

            //NOTE: Server and Housing orders are validated with old DedicatedServer method;

            //Firewall, Backup and switch must have 1 element per order:
            var moduleOrders = order.ModuleOrders.Where(x => x.ModuleType != DTO.Enums.MyDatacenterModuleType.Server
                                                                && x.ModuleType != DTO.Enums.MyDatacenterModuleType.Housing);

            foreach (var moduleOrder in moduleOrders)
            {
                if ((moduleOrder.OrderElements == null || moduleOrder.OrderElements.Count == 0) && !moduleOrder.ServiceID.HasValue)
                {
                    throw new WorkflowOperationException(MessageCodesMyDatacenter.ERR_MYDC_NO_ORDERELEMENTS);
                }
                else if (moduleOrder.OrderElements != null && (moduleOrder.OrderElements.Count != 1 || (moduleOrder.OrderElements.Count == 1) && moduleOrder.OrderElements.First().ParentElementNumber != null))
                {
                    throw new WorkflowOperationException(MessageCodesMyDatacenter.ERR_MYDC_TOO_MANY_ORDERELEMENTS);
                }
            }
        }

        /// <summary>
        /// Check that each product is in the catalogue "linked" to the current user (only for first purchase orders) and raise an axception if it isn't (ERR_MYDC_PRODUCTS_OUT_OF_CATALOG)
        /// </summary>
        /// <param name="order"></param>
        public void TryToCheckCatalog(MyDatacenterOrder order)
        {
            if (order.ModuleOrders.FirstOrDefault()?.ServiceID.HasValue == false)
            {

                //if the user owner of this order is bound to a custom pricelist then retrieve the custom pricelist code and use this pricelist to execute the check for the products
                var customPriceListCode = _commReadModelInterface.GetCustomPriceListInfoByUser(Controller.UserContext.UserName, "DED-SRV")?.PriceListCode;

                var catalog = _commReadModelInterface.GetCatalog(null, "ARUBA", "DED-SRV", false, null, customPriceListCode /*can be null if usr is not bound to any cust pl*/);
                foreach (var product in order.ModuleOrders.SelectMany(m => m.OrderElements.Select(p => p)))
                {
                    if (!catalog.Products.Any(cp => cp.ProductCode == product.ProductCode) || catalog.Products.Any(cp => cp.ProductCode == product.ProductCode && cp.ProductPricings.Any(pp => pp.PricingTypeID == 2 && pp.ValidityEndUtc < DateTime.UtcNow)))
                    {
                        throw new WorkflowOperationException(MessageCodesMyDatacenter.ERR_MYDC_PRODUCTS_OUT_OF_CATALOG);
                    }
                }
            }
        }

        public void ValidateProject(PostSetMyDatacenterProjectParameter data)
        {
            var modulesToCheck = data.ModuleList.Select(x => new ReadModel.MyDatacenterModuleIdentifier(x.ModuleId, (ReadModel.Enums.MyDatacenterModuleType)x.ModuleType)).ToList();

            if (data.ProjectId.HasValue)
            {
                modulesToCheck.Add(new ReadModel.MyDatacenterModuleIdentifier(data.ProjectId.Value, ReadModel.Enums.MyDatacenterModuleType.Project));
            }

            ReadModel.CheckMyDatacenterOwnerResult checkOwner = _technoServReadModelInterface.CheckMyDatacenterServicesOwner(modulesToCheck, _loginID.Value);
            
            if (!checkOwner.Success)
            {
                throw new WorkflowOperationException(MessageCodesMyDatacenter.ERR_MYDC_SERVICE_INACTIVE.AddPar(checkOwner.ErrorModule.ModuleId, checkOwner.ErrorModule.ModuleType));
            }


            if (data.ModuleList == null || data.ModuleList.Count == 0)
            {
                throw new WorkflowOperationException(MessageCodesMyDatacenter.ERR_MYDC_NO_MODULES);
            }

            if (string.IsNullOrEmpty(data.ProjectName))
            {
                throw new WorkflowOperationException(MessageCodesMyDatacenter.ERR_MYDC_PROJECT_NAME_MISSING);
            }
        }


    }
}