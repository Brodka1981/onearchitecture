using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.WebApi.Client;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.ArubaWF.DcServices.MyDatacenter
{
    //TODO: DedicatedServerOrder va sostituito com MyDatacenterOrder?
    public class OPPrepareMyDatacenterServerAutoRenew : OperationBase<DTO.MakeMyDatacenterAutoRenewParameter, DTO.DedicatedServerOrder, NullWorkflowOperationValidator<DTO.MakeMyDatacenterAutoRenewParameter>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        private WebApi.Entities.ApiRequest<ReadModel.DedicatedServerDetailsInfo> _apiRequest;

        public OPPrepareMyDatacenterServerAutoRenew(DTO.MakeMyDatacenterAutoRenewParameter parameter) : base(parameter) { }

        public override void Run()
        {
            var technoReadModelInterface = new TECHNO_SERV_ReadModelInterface(UserContext);
            var readModelInterface = new COMM_ReadModelInterface(UserContext);
            var technoCommRead = new TECHNO_COMM_ReadModelInterface(UserContext);

            Business.ReadModel.ServerBaseInfo serverInfo = null;
            List<ReadModel.ServerDetailsInfoElement> serverDetails = null;
            var autoEvadeArticles = new List<DTO.DcServiceAutoEvadeArticle>();

            switch (Parameter.ModuleType)
            {
                case DTO.Enums.MyDatacenterAutoRenewModuleType.DedicatedServer:
                    //DO NOT TOUCH: going through WEBAPI beacuase we need renew as is information.
                    var dedicatedServerInfo = GetServerDetails(Parameter.ServiceId);

                    if (dedicatedServerInfo != null)
                    {
                        serverInfo = dedicatedServerInfo;
                        serverDetails = dedicatedServerInfo.Attributes;

                        //AutoMigration products
                        if (dedicatedServerInfo.AutoMigrateProducts != null && dedicatedServerInfo.AutoMigrateProducts.Any() && !dedicatedServerInfo.RenewAsIs)
                        {
                            for (int k = 0; k < serverDetails.Count; k++)
                            {
                                var currentProd = serverDetails[k];
                                var prodToMigrate = dedicatedServerInfo.AutoMigrateProducts.FirstOrDefault(amp => amp.OldProductCodeToMigrate == currentProd.ProductCode);
                                if (prodToMigrate != null)
                                {
                                    serverDetails[k] = prodToMigrate.NewServerDetailsInfoElement;
                                    autoEvadeArticles.Add(new DTO.DcServiceAutoEvadeArticle { IdServerScheda = prodToMigrate.IdServerScheda, ArticleId = prodToMigrate.NewServerDetailsInfoElement.ArticleId });
                                }
                            }
                        }
                    }
                    break;
                case DTO.Enums.MyDatacenterAutoRenewModuleType.Housing:
                    var housingInfo = technoReadModelInterface.GetHousingDetails(Parameter.ServiceId);
                    if (housingInfo != null)
                    {
                        serverInfo = housingInfo;
                        serverDetails = housingInfo.Attributes;
                    }
                    break;
            }

            if (serverInfo == null)
            {
                throw new WorkflowOperationException(MessageCodesDedicatedServer.ERR_DCSERVICE_AUTORENEW_SERVICE_NOTFOUND.AddPar(Parameter.ModuleType, Parameter.ServiceId));
            }

            //Checking if customer is migrated
            var isCustomerMigrated = technoReadModelInterface.IsCustomerMyDatacenterMigrated(serverInfo.IdLogin.Value);
            
            if (!isCustomerMigrated)
            {
                //if user is not migrated, exiting the process otherwise will be made twice: once with the old service and once with this process.
                return;
            }

            //Mapping order
            DTO.OrderToDedicatedServerOrderMappingResult mappingResult = null;
            try
            {
                mappingResult = readModelInterface.MapOrderToDedicatedServerOrderRenewAsIs(serverInfo.OwnerIDAnagrafica.Value, Parameter.DurationRenew, serverDetails, (int)Parameter.ModuleType);
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesDedicatedServer.ERR_DCSERVICE_AUTORENEW_MAPPING_ERROR.AddPar(Parameter.ModuleType, Parameter.ServiceId, ex.ToString()));
            }

            var dedicatedServerOrder = mappingResult.DedicatedServerOrder;

            dedicatedServerOrder.LoginID = serverInfo.IdLogin;
            dedicatedServerOrder.ServerName = serverInfo.Name;
            dedicatedServerOrder.ServerID = serverInfo.LinkID;
            dedicatedServerOrder.IsActive1MonthOffer = serverInfo.IsActive1MonthOffer;
            
            dedicatedServerOrder.AutoEvadeArticles = autoEvadeArticles;

            var oneTimeArticleIDs = serverDetails.Where(item => item.Duration == 0).Select(item => item.ArticleId).ToList();
            if (oneTimeArticleIDs.Count > 0)
            {
                dedicatedServerOrder.ListOfProducts[0].Articles.ListOfArticles.RemoveAll(item => oneTimeArticleIDs.Contains(item.ProductID));
            }

            if (serverInfo != null && !string.IsNullOrEmpty(serverInfo.PriceListCode))
            {
                dedicatedServerOrder.PriceListCode = serverInfo.PriceListCode;
            }

            var internalOrder = new DTO.CustomerOrderInternal(mappingResult);

            var catalogServerDetailsProduct = serverDetails.Where(sd => !sd.FuturePrice.HasValue && !string.IsNullOrWhiteSpace(sd.ProductCode)).ToList();
            if (catalogServerDetailsProduct.Any())
            {
                var postOrderPriceModifier = technoReadModelInterface.PostOrderPriceModifier(internalOrder, readModelInterface, mappingResult, catalogServerDetailsProduct, dedicatedServerOrder.PriceListCode);
                if (postOrderPriceModifier != null)
                {
                    dedicatedServerOrder.AdditionalCost = postOrderPriceModifier.AdditionalCosts;
                    dedicatedServerOrder.AdditionalCostDuration = postOrderPriceModifier.AdditionalCostDuration;
                }

            }

            dedicatedServerOrder.AutoEvadeArticles = autoEvadeArticles;

            dedicatedServerOrder.SendMail = Parameter.SendOrderMail;
            Result = dedicatedServerOrder;
        }

        public override void Reverse()
        {

        }

        private ReadModel.DedicatedServerDetailsInfo GetServerDetails(int serverId)
        {
            var apiRequest = GetApiRequest();
            var result = new WebApiCaller(WebApiCaller.enWebApiUrlType.DcServices)
                .CallEncodedWebApiGet<ReadModel.DedicatedServerDetailsInfo>(apiRequest, "DedicatedServer", "GetServerDetails", new QueryParameter("serverId", serverId));

            if (result.Success)
            {
                return result.Body;
            }

            return null;
        }

        private WebApi.Entities.ApiRequest<ReadModel.DedicatedServerDetailsInfo> GetApiRequest()
        {
            if (_apiRequest == null)
            {
                var username = ConfigurationManager.AppSettings["AdminTokenOneArchitectureLogin"];
                var password = ConfigurationManager.AppSettings["AdminTokenOneArchitecturePassword"];
                var apiRequest = Aruba.WebApi.Client.Utilities.LoginAndGetApiRequest<ReadModel.DedicatedServerDetailsInfo>(username, password, "Aruba");
                _apiRequest = apiRequest;
            }

            return _apiRequest;
        }
    }
}
