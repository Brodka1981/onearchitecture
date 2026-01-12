using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Technorail.DAL;
using Aruba.Workflow.ArubaWF.DcServices.WFOrder;
using Aruba.Workflow.ArubaWF.WFInvoice;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data.Entity;
using System.Linq;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;


namespace Aruba.Workflow.ArubaWF.DcServices.MyDatacenter
{
    public class WFMakeMyDatacenterAutoRenew : WorkflowBase<DTO.MakeMyDatacenterAutoRenewParameter, ReadModel.MakeMyDatacenterAutoRenewResult, NullWorkflowOperationValidator<DTO.MakeMyDatacenterAutoRenewParameter>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return false; } }

        public WFMakeMyDatacenterAutoRenew(MessageBrokerRequest message) : base(message) { }

        private TECHNO_COMM_ModelInterface _technoCommModelInterface;
        private TECHNO_SERV_ModelInterface _technoServModelInterface;

        private TECHNO_COMM_ReadModelInterface _technoCommReadModelInterface;
        private TECHNO_SERV_ReadModelInterface _technoServReadModelInterface;
        private DbContextTransaction _technorailTransaction;
        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();

            var operationPar = Parameter;

            switch (Parameter.ModuleType)
            {
                case DTO.Enums.MyDatacenterAutoRenewModuleType.DedicatedServer:
                case DTO.Enums.MyDatacenterAutoRenewModuleType.Housing:
                    steps.Add(new OPPrepareMyDatacenterServerAutoRenew(operationPar));
                    break;
                case DTO.Enums.MyDatacenterAutoRenewModuleType.Switch:
                    steps.Add(new OPPrepareMyDatacenterSwitchAutoRenew(operationPar));
                    break;
                case DTO.Enums.MyDatacenterAutoRenewModuleType.Firewall:
                    steps.Add(new OPPrepareMyDatacenterFirewallAutoRenew(operationPar));
                    break;
                case DTO.Enums.MyDatacenterAutoRenewModuleType.CloudBackup:
                    steps.Add(new OPPrepareMyDatacenterCloudBackupAutoRenew(operationPar));
                    break;
                case DTO.Enums.MyDatacenterAutoRenewModuleType.BoxStorage:
                    steps.Add(new OPPrepareMyDatacenterBoxStorageAutoRenew(operationPar));
                    break;
            }

            if (!Parameter.OrderIdRenew.HasValue)
            {
                //leave here or more in scope inside the switch case?
                ArubaTechnorailDAL dalTechnorail = new ArubaTechnorailDAL();
                _technorailTransaction = dalTechnorail.ArubaTechnorailContext.Database.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);

                _technoCommModelInterface = new TECHNO_COMM_ModelInterface(UserContext, dalTechnorail);
                _technoServModelInterface = new TECHNO_SERV_ModelInterface(UserContext, dalTechnorail);

                _technoCommReadModelInterface = new TECHNO_COMM_ReadModelInterface(UserContext, dalTechnorail);
                _technoServReadModelInterface = new TECHNO_SERV_ReadModelInterface(UserContext, dalTechnorail);

                switch (Parameter.ModuleType)
                {
                    case DTO.Enums.MyDatacenterAutoRenewModuleType.DedicatedServer:
                    case DTO.Enums.MyDatacenterAutoRenewModuleType.Housing:
                        steps.Add(new OPSaveOrdersServer(new List<DTO.MyDatacenterServerOrderInternal>(), 
                            _technoCommModelInterface, 
                            _technoServModelInterface, 
                            _technoCommReadModelInterface, 
                            _technoServReadModelInterface, 
                            _technorailTransaction));
                        break;

                    case DTO.Enums.MyDatacenterAutoRenewModuleType.Switch:
                        steps.Add(new OPSaveOrdersSwitch(new List<DTO.MyDatacenterSwitchOrderInternal>(),
                            _technoCommModelInterface,
                            _technoServModelInterface,
                            _technoCommReadModelInterface,
                            _technoServReadModelInterface,
                            _technorailTransaction));
                        break;

                    case DTO.Enums.MyDatacenterAutoRenewModuleType.Firewall:
                        steps.Add(new OPSaveOrdersFirewall(new List<DTO.MyDatacenterFirewallOrderInternal>(),
                            _technoCommModelInterface,
                            _technoServModelInterface,
                            _technoCommReadModelInterface,
                            _technoServReadModelInterface,
                            _technorailTransaction));
                        break;

                    case DTO.Enums.MyDatacenterAutoRenewModuleType.CloudBackup:
                        steps.Add(new OPSaveOrdersCloudBackup(new List<DTO.MyDatacenterCloudBackupOrderInternal>(),
                            _technoCommModelInterface,
                            _technoServModelInterface,
                            _technoCommReadModelInterface,
                            _technoServReadModelInterface,
                            _technorailTransaction));
                        break;

                    case DTO.Enums.MyDatacenterAutoRenewModuleType.BoxStorage:
                        steps.Add(new OPSaveOrdersBoxStorage(new List<DTO.MyDatacenterBoxStorageOrderInternal>(),
                            _technoCommModelInterface,
                            _technoServModelInterface,
                            _technoCommReadModelInterface,
                            _technoServReadModelInterface,
                            _technorailTransaction));
                        break;
                }

                //Generating MultiOrderID and closing the transaction (SaveOrder is completed):
                steps.Add(new OPFinalizeOrder(new DTO.MyDatacenterFinalizeOrderParameters(),
                                _technoCommModelInterface,
                                _technoServModelInterface,
                                _technorailTransaction));

                steps.Add(new OPSetInvoiceData(new DTO.SetInvoicingDataRequest()));
            }

            steps.Add(new OPPayMyDatacenterAutoRenew(new DTO.PayMyDatacenterAutoRenewParameter()));

            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
            if (operation is OPSaveOrdersServer)
            {
                //Service Dedicated Server
                var currentStep = operation as OPSaveOrdersServer;
                var prepareOrderStepResult = GetStepOperation<OPPrepareMyDatacenterServerAutoRenew>().Result;
                var newOrder = new DTO.MyDatacenterServerOrderInternal();

                newOrder.AdditionalCostDuration = prepareOrderStepResult.AdditionalCostDuration;
                newOrder.CustomerID = prepareOrderStepResult.CustomerID;
                newOrder.Duration = prepareOrderStepResult.Duration;
                newOrder.IsRenewal = prepareOrderStepResult.IsRenewal;
                newOrder.ListOfProducts = prepareOrderStepResult.ListOfProducts;
                newOrder.LoginAttributes = prepareOrderStepResult.LoginAttributes;
                newOrder.OrderAttributes = prepareOrderStepResult.OrderAttributes;
                newOrder.PaymentID = prepareOrderStepResult.PaymentID;
                newOrder.PriceListCode = prepareOrderStepResult.PriceListCode;
                newOrder.RootServerCategory = prepareOrderStepResult.RootServerCategory;
                newOrder.SendMail = prepareOrderStepResult.SendMail;
                newOrder.ServerID = prepareOrderStepResult.ServerID;
                newOrder.ServerName = prepareOrderStepResult.ServerName;
                newOrder.Signatures = prepareOrderStepResult.Signatures;
                newOrder.VoucherCode = prepareOrderStepResult.VoucherCode;
                newOrder.LoginID = prepareOrderStepResult.LoginID;
                newOrder.IsActive1MonthOffer = prepareOrderStepResult.IsActive1MonthOffer;
                newOrder.AutoEvadeArticles = prepareOrderStepResult.AutoEvadeArticles;

                currentStep.Parameter.Add(newOrder);
            }

            else if (operation is OPSaveOrdersSwitch)
            {
                var currentStep = operation as OPSaveOrdersSwitch;
                var prepareOrderStepResult = GetStepOperation<OPPrepareMyDatacenterSwitchAutoRenew>().Result;
                currentStep.Parameter.Add(prepareOrderStepResult);
            }

            else if (operation is OPSaveOrdersFirewall)
            {
                var currentStep = operation as OPSaveOrdersFirewall;
                var prepareOrderStepResult = GetStepOperation<OPPrepareMyDatacenterFirewallAutoRenew>().Result;
                currentStep.Parameter.Add(prepareOrderStepResult);
            }

            else if (operation is OPSaveOrdersCloudBackup)
            {
                var currentStep = operation as OPSaveOrdersCloudBackup;
                var prepareOrderStepResult = GetStepOperation<OPPrepareMyDatacenterCloudBackupAutoRenew>().Result;
                currentStep.Parameter.Add(prepareOrderStepResult);
            }

            else if (operation is OPSaveOrdersBoxStorage)
            {
                var currentStep = operation as OPSaveOrdersBoxStorage;
                var prepareOrderStepResult = GetStepOperation<OPPrepareMyDatacenterBoxStorageAutoRenew>().Result;
                currentStep.Parameter.Add(prepareOrderStepResult);
            }

            else if (operation is OPFinalizeOrder)
            {
                var currentStep = operation as OPFinalizeOrder;
                List<DTO.MyDatacenterStepResult> orderResults = new List<DTO.MyDatacenterStepResult>();
                switch (Parameter.ModuleType)
                {
                    case DTO.Enums.MyDatacenterAutoRenewModuleType.DedicatedServer:
                    case DTO.Enums.MyDatacenterAutoRenewModuleType.Housing:
                        var serverOrders = GetStepOperation<OPSaveOrdersServer>().Result;
                        orderResults = serverOrders.Select(x => new DTO.MyDatacenterStepResult()
                        {
                            ServiceID = x.ServiceID,
                            ModuleType = x.DcServiceType == ReadModel.Enums.DcServiceType.Housing ? DTO.Enums.MyDatacenterModuleType.Housing : DTO.Enums.MyDatacenterModuleType.Server,
                            OrderID = x.OrderID,
                            TotalAmount = x.TotalAmount,
                            ActivationAmount = x.ActivationAmount,
                            VoucherAmount = (x.VoucherDetails != null ? x.VoucherDetails.TotalDiscountAmount : 0),
                            DiscountAmount = x.DiscountAmount,
                            OrderVatValue = x.OrderVatValue,
                            Duration = x.Duration,
                            IsRenewal = x.IsRenewal,
                            ExpiringDate = x.ExpiringDate,
                            ConguaglioAmount = x.ConguaglioAmount,
                            ServiceArticleName = x.ServiceArticleName,
                            ServiceName = x.ServerName,//added for service name
                        }).ToList();

                        break;

                    case DTO.Enums.MyDatacenterAutoRenewModuleType.Switch:
                        orderResults = GetStepOperation<OPSaveOrdersSwitch>().Result;
                        break;

                    case DTO.Enums.MyDatacenterAutoRenewModuleType.Firewall:
                        orderResults = GetStepOperation<OPSaveOrdersFirewall>().Result;
                        break;

                    case DTO.Enums.MyDatacenterAutoRenewModuleType.CloudBackup:
                        orderResults = GetStepOperation<OPSaveOrdersCloudBackup>().Result;
                        break;

                    case DTO.Enums.MyDatacenterAutoRenewModuleType.BoxStorage:
                        orderResults = GetStepOperation<OPSaveOrdersBoxStorage>().Result;
                        break;
                }

                currentStep.Parameter.OrdersInserted = orderResults;
            }

            else if (operation is OPSetInvoiceData)
            {
                var currentStep = operation as OPSetInvoiceData;
                var invoiceDataRequest = GetSetInvoicingDataRequest();
                if (invoiceDataRequest != null)
                {
                    currentStep.Parameter.IDCompany = invoiceDataRequest.IDCompany;
                    currentStep.Parameter.AppName = invoiceDataRequest.AppName;
                    currentStep.Parameter.ClientIP = invoiceDataRequest.ClientIP;
                    currentStep.Parameter.IDCompany = invoiceDataRequest.IDCompany;
                    currentStep.Parameter.Operator = invoiceDataRequest.Operator;
                    currentStep.Parameter.Login = invoiceDataRequest.Login;
                    currentStep.Parameter.Services = invoiceDataRequest.Services;
                    currentStep.Parameter.IsAutoRenew = invoiceDataRequest.IsAutoRenew;
                    currentStep.Parameter.Orders = invoiceDataRequest.Orders;
                }
            }

            else if (operation is OPPayMyDatacenterAutoRenew)
            {
                var currentStep = operation as OPPayMyDatacenterAutoRenew;
                switch(Parameter.ModuleType)
                {
                    case DTO.Enums.MyDatacenterAutoRenewModuleType.Housing:
                    case DTO.Enums.MyDatacenterAutoRenewModuleType.DedicatedServer:
                            var prepareOrderStepServerResult = GetStepOperation<OPPrepareMyDatacenterServerAutoRenew>().Result;
                            currentStep.Parameter.CustomerId = prepareOrderStepServerResult.CustomerID;
                            currentStep.Parameter.LoginId = prepareOrderStepServerResult.LoginID.Value;
                            break;

                    case DTO.Enums.MyDatacenterAutoRenewModuleType.Switch:
                        var prepareOrderStepSwitchResult = GetStepOperation<OPPrepareMyDatacenterSwitchAutoRenew>().Result;
                        currentStep.Parameter.CustomerId = prepareOrderStepSwitchResult.CustomerID.Value;
                        currentStep.Parameter.LoginId = prepareOrderStepSwitchResult.LoginID.Value;
                        break;
 
                    case DTO.Enums.MyDatacenterAutoRenewModuleType.Firewall:
                        var prepareOrderStepFirewallResult = GetStepOperation<OPPrepareMyDatacenterFirewallAutoRenew>().Result;
                        currentStep.Parameter.CustomerId = prepareOrderStepFirewallResult.CustomerID.Value;
                        currentStep.Parameter.LoginId = prepareOrderStepFirewallResult.LoginID.Value;
                        break;

                    case DTO.Enums.MyDatacenterAutoRenewModuleType.CloudBackup:
                        var prepareOrderStepCloudBackupResult = GetStepOperation<OPPrepareMyDatacenterCloudBackupAutoRenew>().Result;
                        currentStep.Parameter.CustomerId = prepareOrderStepCloudBackupResult.CustomerID.Value;
                        currentStep.Parameter.LoginId = prepareOrderStepCloudBackupResult.LoginID.Value;
                        break;

                    case DTO.Enums.MyDatacenterAutoRenewModuleType.BoxStorage:
                        var prepareOrderStepBoxStorageResult = GetStepOperation<OPPrepareMyDatacenterBoxStorageAutoRenew>().Result;
                        currentStep.Parameter.CustomerId = prepareOrderStepBoxStorageResult.CustomerID.Value;
                        currentStep.Parameter.LoginId = prepareOrderStepBoxStorageResult.LoginID.Value;
                        break;
                }

                currentStep.Parameter.ModuleId = Parameter.ServiceId;
                currentStep.Parameter.ModuleType = Parameter.ModuleType;
                currentStep.Parameter.NextRenewDate = Parameter.NextRenewDate;
                currentStep.Parameter.CloudDcsUsername = Parameter.CloudDcsUsername;

                currentStep.Parameter.OrderId = GetOrderId();
            }

        }

        private DTO.SetInvoicingDataRequest GetSetInvoicingDataRequest()
        {
            int? loginID = null;
            string moduleName = null;
            DTO.Enums.InvoiceServiceType serviceType = DTO.Enums.InvoiceServiceType.ServerDedicati;

            if (!Parameter.OrderIdRenew.HasValue)
            {

                //Save Invoice Data
                var technoCustReadModelInterface = new Interfaces.ReadModel.TECHNO_CUST_ReadModelInterface(UserContext);
                switch (Parameter.ModuleType)
                {
                    case DTO.Enums.MyDatacenterAutoRenewModuleType.DedicatedServer:
                        var prepareOrderServer_StepResult = GetStepOperation<OPSaveOrdersServer>().Result.First();
                        loginID = prepareOrderServer_StepResult.IdLogin;
                        moduleName = prepareOrderServer_StepResult.ServerName;
                        serviceType = DTO.Enums.InvoiceServiceType.ServerDedicati;
                        break;

                    case DTO.Enums.MyDatacenterAutoRenewModuleType.Housing:
                        var prepareOrderHousing_StepResult = GetStepOperation<OPSaveOrdersServer>().Result.First();
                        loginID = prepareOrderHousing_StepResult.IdLogin;
                        moduleName = prepareOrderHousing_StepResult.ServerName;
                        serviceType = DTO.Enums.InvoiceServiceType.Housing;
                        break;

                    case DTO.Enums.MyDatacenterAutoRenewModuleType.Switch:
                        var prepareOrderSwitch_StepResult = GetStepOperation<OPSaveOrdersSwitch>().Result.First();
                        loginID = prepareOrderSwitch_StepResult.IDLogin;
                        moduleName = prepareOrderSwitch_StepResult.ServiceName;
                        serviceType = DTO.Enums.InvoiceServiceType.ServerDedicati_Switch;
                        break;

                    case DTO.Enums.MyDatacenterAutoRenewModuleType.Firewall:
                        var prepareOrderFirewall_StepResult = GetStepOperation<OPSaveOrdersFirewall>().Result.First();
                        loginID = prepareOrderFirewall_StepResult.IDLogin;
                        moduleName = prepareOrderFirewall_StepResult.ServiceName;
                        serviceType = DTO.Enums.InvoiceServiceType.ServerDedicati_Firewall;
                        break;

                    case DTO.Enums.MyDatacenterAutoRenewModuleType.CloudBackup:
                        var prepareOrderCloudBackup_StepResult = GetStepOperation<OPSaveOrdersCloudBackup>().Result.First();
                        loginID = prepareOrderCloudBackup_StepResult.IDLogin;
                        moduleName = prepareOrderCloudBackup_StepResult.ServiceName;
                        serviceType = DTO.Enums.InvoiceServiceType.ServerDedicati_Cloud_Backup;
                        break;

                    case DTO.Enums.MyDatacenterAutoRenewModuleType.BoxStorage:
                        var prepareOrderBoxStorage_StepResult = GetStepOperation<OPSaveOrdersBoxStorage>().Result.First();
                        loginID = prepareOrderBoxStorage_StepResult.IDLogin;
                        moduleName = prepareOrderBoxStorage_StepResult.ServiceName;
                        serviceType = DTO.Enums.InvoiceServiceType.ServerDedicati_Box_Storage;
                        break;
                }


                if (loginID.HasValue)
                {
                    var loginInfo = technoCustReadModelInterface.GetLoginByLoginId(loginID.Value);

                    if (loginInfo != null)
                    {
                        var serviceId = Parameter.ServiceId;
                        var orderId = GetOrderId();
                        if (serviceId > 0 && orderId > 0)
                        {
                            var services = new System.Collections.Generic.List<DTO.InvoiceDataService>() {
                                new DTO.InvoiceDataService()
                                {
                                    IdService = serviceId,
                                    ServiceType = serviceType,
                                    ServiceDescription = moduleName
                                }
                            };

                            var orders = new List<int>() { orderId };

                            var invoiceParameter = new DTO.SetInvoicingDataRequest();
                            invoiceParameter.IDCompany = 1;
                            invoiceParameter.AppName = Message.AppName;
                            invoiceParameter.ClientIP = ClientIP;
                            invoiceParameter.IDCompany = CompanyID ?? 1;
                            invoiceParameter.Operator = (UserContext == null) ? "operator" : UserContext.UserName;
                            invoiceParameter.Login = loginInfo.Login;
                            invoiceParameter.Services = services;
                            invoiceParameter.IsAutoRenew = true;
                            invoiceParameter.Orders = orders;

                            return invoiceParameter;
                        }
                    }
                }
            }

            return null;
        }

        private int GetOrderId()
        {
            int result = 0;

            if (Parameter.OrderIdRenew.HasValue)
            {
                result = Parameter.OrderIdRenew.Value;
            }
            else
            {
                switch (Parameter.ModuleType)
                {
                    case DTO.Enums.MyDatacenterAutoRenewModuleType.DedicatedServer:
                    case DTO.Enums.MyDatacenterAutoRenewModuleType.Housing:
                        var orderServerStepResult = GetStepOperation<OPSaveOrdersServer>().Result;
                        var insertedServerOrder = orderServerStepResult.FirstOrDefault();
                        result = insertedServerOrder != null ? insertedServerOrder.OrderID : 0;
                        break;

                    case DTO.Enums.MyDatacenterAutoRenewModuleType.Switch:
                        var orderSwitchStepResult = GetStepOperation<OPSaveOrdersSwitch>().Result;
                        var insertedSwitchOrder = orderSwitchStepResult.FirstOrDefault();
                        result = insertedSwitchOrder != null ? insertedSwitchOrder.OrderID.Value : 0;
                        break;

                    case DTO.Enums.MyDatacenterAutoRenewModuleType.Firewall:
                        var orderFirewallStepResult = GetStepOperation<OPSaveOrdersFirewall>().Result;
                        var insertedFirewallOrder = orderFirewallStepResult.FirstOrDefault();
                        result = insertedFirewallOrder != null ? insertedFirewallOrder.OrderID.Value : 0;
                        break;

                    case DTO.Enums.MyDatacenterAutoRenewModuleType.CloudBackup:
                        var orderCloudBackupStepResult = GetStepOperation<OPSaveOrdersCloudBackup>().Result;
                        var insertedCloudBackupOrder = orderCloudBackupStepResult.FirstOrDefault();
                        result = insertedCloudBackupOrder != null ? insertedCloudBackupOrder.OrderID.Value : 0;
                        break;

                    case DTO.Enums.MyDatacenterAutoRenewModuleType.BoxStorage:
                        var orderBoxStorageStepResult = GetStepOperation<OPSaveOrdersBoxStorage>().Result;
                        var insertedBoxStorageOrder = orderBoxStorageStepResult.FirstOrDefault();
                        result = insertedBoxStorageOrder != null ? insertedBoxStorageOrder.OrderID.Value : 0;
                        break;
                }
            }

            return result;
        }
    }
}
