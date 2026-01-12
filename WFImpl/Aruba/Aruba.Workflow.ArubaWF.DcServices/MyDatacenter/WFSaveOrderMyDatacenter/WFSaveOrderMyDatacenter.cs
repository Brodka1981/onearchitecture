using Aruba.Business.ReadModel;
using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Technorail.DAL;
using Aruba.Workflow.ArubaWF.DcServices.CloudDcs;
using Aruba.Workflow.ArubaWF.DcServices.Common;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.ArubaWF.DcServices.MyDatacenter
{

    public class WFSaveOrderMyDatacenter : WorkflowBase<DTO.MyDatacenterOrderInternal, ReadModel.PostOrderMyDatacenterResult, NullWorkflowOperationValidator<DTO.MyDatacenterOrderInternal>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public WFSaveOrderMyDatacenter(MessageBrokerRequest message) : base(message) { }

        private TECHNO_COMM_ModelInterface _technoCommModelInterface;
        private TECHNO_SERV_ModelInterface _technoServModelInterface;

        private TECHNO_COMM_ReadModelInterface _technoCommReadModelInterface;
        private TECHNO_SERV_ReadModelInterface _technoServReadModelInterface;

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            ArubaTechnorailDAL dalTechnorail = new ArubaTechnorailDAL();

            DbContextTransaction technorailTransaction = dalTechnorail.ArubaTechnorailContext.Database.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);

            _technoCommModelInterface = new TECHNO_COMM_ModelInterface(UserContext, dalTechnorail);
            _technoServModelInterface = new TECHNO_SERV_ModelInterface(UserContext, dalTechnorail);

            _technoCommReadModelInterface = new TECHNO_COMM_ReadModelInterface(UserContext, dalTechnorail);
            _technoServReadModelInterface = new TECHNO_SERV_ReadModelInterface(UserContext, dalTechnorail);

            var steps = new ObservableCollection<IOperationBase>();
            var operationPar = Parameter;

            //One step for each order type:
            steps.Add(new OPSaveOrdersServer(operationPar.ServerOrders, _technoCommModelInterface, _technoServModelInterface, _technoCommReadModelInterface, _technoServReadModelInterface, technorailTransaction));
            steps.Add(new OPSaveOrdersCloudBackup(operationPar.BackupOrders, _technoCommModelInterface, _technoServModelInterface, _technoCommReadModelInterface, _technoServReadModelInterface));
            steps.Add(new OPSaveOrdersFirewall(operationPar.FirewallOrders, _technoCommModelInterface, _technoServModelInterface, _technoCommReadModelInterface, _technoServReadModelInterface));
            steps.Add(new OPSaveOrdersSwitch(operationPar.SwitchOrders, _technoCommModelInterface, _technoServModelInterface, _technoCommReadModelInterface, _technoServReadModelInterface));
            steps.Add(new OPSaveOrdersBoxStorage(operationPar.BoxStorageOrders, _technoCommModelInterface, _technoServModelInterface, _technoCommReadModelInterface, _technoServReadModelInterface));

            //Generating Project or adding to existing one:
            steps.Add(new OPManageProject(operationPar.ProjectData, _technoServModelInterface, _technoServReadModelInterface));

            //Finalizing order (Generates multi-order ID):
            steps.Add(new OPFinalizeOrder(new DTO.MyDatacenterFinalizeOrderParameters(), _technoCommModelInterface, _technoServModelInterface, technorailTransaction));
            //check first order and correct services for ARU

            //skip if any upgrade
            steps.Add(new OPCloudDcsCreateARU(new DTO.CloudDcsCreateARU(), _technoCommModelInterface, _technoServModelInterface, _technoServReadModelInterface));

            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
            List<ReadModel.DcServiceOrderResult> serverOrdersResult = GetStepOperation<OPSaveOrdersServer>().Result;
            List<DTO.MyDatacenterStepResult> backupOrdersResult = GetStepOperation<OPSaveOrdersCloudBackup>().Result;
            List<DTO.MyDatacenterStepResult> firewallOrdersResult = GetStepOperation<OPSaveOrdersFirewall>().Result;
            List<DTO.MyDatacenterStepResult> switchOrdersResult = GetStepOperation<OPSaveOrdersSwitch>().Result;
            List<DTO.MyDatacenterStepResult> boxStorageOrdersResult = GetStepOperation<OPSaveOrdersBoxStorage>().Result;

            List<DTO.MyDatacenterModuleOrderIdentifier> serverModules = new List<DTO.MyDatacenterModuleOrderIdentifier>();
            List<DTO.MyDatacenterModuleOrderIdentifier> switchModules = new List<DTO.MyDatacenterModuleOrderIdentifier>();
            List<DTO.MyDatacenterModuleOrderIdentifier> firewallModules = new List<DTO.MyDatacenterModuleOrderIdentifier>();
            List<DTO.MyDatacenterModuleOrderIdentifier> backupModules = new List<DTO.MyDatacenterModuleOrderIdentifier>();
            List<DTO.MyDatacenterModuleOrderIdentifier> boxStorageModules = new List<DTO.MyDatacenterModuleOrderIdentifier>();

            if (operation is OPManageProject)
            {
                //Adding server modules:
                serverModules = serverOrdersResult.Select(x => new DTO.MyDatacenterModuleOrderIdentifier()
                {
                    ModuleType = DTO.Enums.MyDatacenterModuleType.Server,
                    ModuleId = x.ServiceID.Value,
                    IsRenewal = x.IsRenewal
                }).ToList();

                //Adding switch modules:
                switchModules = switchOrdersResult.Select(x => new DTO.MyDatacenterModuleOrderIdentifier()
                {
                    ModuleId = x.ServiceID.Value,
                    ModuleType = DTO.Enums.MyDatacenterModuleType.Switch,
                    IsRenewal = x.IsRenewal

                }).ToList();

                //Adding firewall modules:
                firewallModules = firewallOrdersResult.Select(x => new DTO.MyDatacenterModuleOrderIdentifier()
                {
                    ModuleId = x.ServiceID.Value,
                    ModuleType = DTO.Enums.MyDatacenterModuleType.Firewall,
                    IsRenewal = x.IsRenewal
                }).ToList();

                //Adding Backup modules:
                backupModules = backupOrdersResult.Select(x => new DTO.MyDatacenterModuleOrderIdentifier()
                {
                    ModuleId = x.ServiceID.Value,
                    ModuleType = DTO.Enums.MyDatacenterModuleType.CloudBackup,
                    IsRenewal = x.IsRenewal
                }).ToList();

                //Adding BoxStorage modules:
                boxStorageModules = boxStorageOrdersResult.Select(x => new DTO.MyDatacenterModuleOrderIdentifier()
                {
                    ModuleId = x.ServiceID.Value,
                    ModuleType = DTO.Enums.MyDatacenterModuleType.BoxStorage,
                    IsRenewal = x.IsRenewal
                }).ToList();

                //componing result:
                var manageProjectStep = operation as OPManageProject;

                if (manageProjectStep.Parameter.ProjectID.HasValue || !string.IsNullOrEmpty(manageProjectStep.Parameter.ProjectName))
                {
                    manageProjectStep.Parameter.Modules = new List<DTO.MyDatacenterModuleOrderIdentifier>();
                    manageProjectStep.Parameter.Modules.AddRange(serverModules);
                    manageProjectStep.Parameter.Modules.AddRange(switchModules);
                    manageProjectStep.Parameter.Modules.AddRange(firewallModules);
                    manageProjectStep.Parameter.Modules.AddRange(backupModules);
                    manageProjectStep.Parameter.Modules.AddRange(boxStorageModules);
                }
            }


            if (operation is OPFinalizeOrder)
            {
                var voucherModelInterface = new VOUCHER_ModelInterface(UserContext);

                int? manageProjectResult = GetStepOperation<OPManageProject>().Result;

                //parameter initialization:
                var multiOrderStep = operation as OPFinalizeOrder;
                multiOrderStep.Parameter.OrdersInserted = new List<DTO.MyDatacenterStepResult>();
                //var orderIDs = new List<int>();

                //Adding server orders to multiOrder:
                var serverOrderIDs = serverOrdersResult.Select(x => new DTO.MyDatacenterStepResult()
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
                    VoucherUsed = VoucherUtilities._MapToDTOVoucherDiscountUsed(x.VoucherUsed),
                    hasAIFrameworkOS = x.hasAIFrameworkOS
                }).ToList();

                multiOrderStep.Parameter.OrdersInserted.AddRange(serverOrderIDs);

                //Adding Backup orders to multiOrder:
                multiOrderStep.Parameter.OrdersInserted.AddRange(backupOrdersResult);

                //Adding firewall orders to multiOrder:
                multiOrderStep.Parameter.OrdersInserted.AddRange(firewallOrdersResult);

                //Adding switch orders to multiOrder:
                multiOrderStep.Parameter.OrdersInserted.AddRange(switchOrdersResult);

                //Adding boxStorage orders to multiOrder:
                multiOrderStep.Parameter.OrdersInserted.AddRange(boxStorageOrdersResult);

                multiOrderStep.Parameter.ProjectID = manageProjectResult;

                multiOrderStep.Parameter.EnableAutoRenew = Parameter.EnableAutoRenew;
                multiOrderStep.Parameter.BundleCode = Parameter.ProjectData.BundleCode;
                multiOrderStep.Parameter.BundleCustomerName = Parameter.ProjectData != null ? Parameter.ProjectData.ProjectName : "";
            }

            if (operation is OPCloudDcsCreateARU)
            {
                var op = operation as OPCloudDcsCreateARU;
                var finalizeOrderResult = new DTO.CloudDcsCreateARU(GetStepOperation<OPFinalizeOrder>().Result);
                op.Parameter.MultiOrderId = finalizeOrderResult.MultiOrderId;
                op.Parameter.ProjectID = finalizeOrderResult.ProjectID;
                op.Parameter.Login = UserContext.IDLoginTechnorail;
                op.Parameter.IDAnagrafica = (int)UserContext.IDAnagraficaTechnorail.Value;
            }
        }

        public override void ExecuteNextWorkflowAsync()
        {
            var stepManageProject = GetStepOperation<OPManageProject>().Parameter;
            var technoReadModelInterface = new TECHNO_SERV_ReadModelInterface(UserContext);
            var stepParameter = GetStepOperation<OPFinalizeOrder>().Parameter;
            var stepResult = GetStepOperation<OPFinalizeOrder>().Result;
            int customerID = 0;
            decimal orderVatValue = 0;

            if (customerID == 0 && Parameter.ServerOrders != null && Parameter.ServerOrders.Count > 0) { customerID = (int)Parameter.ServerOrders[0].CustomerID; };
            if (customerID == 0 && Parameter.SwitchOrders != null && Parameter.SwitchOrders.Count > 0) { customerID = (int)Parameter.SwitchOrders[0].CustomerID; };
            if (customerID == 0 && Parameter.FirewallOrders != null && Parameter.FirewallOrders.Count > 0) { customerID = (int)Parameter.FirewallOrders[0].CustomerID; };
            if (Parameter.BackupOrders != null && Parameter.BackupOrders.Count > 0) { customerID = (int)Parameter.BackupOrders[0].CustomerID; };
            if (Parameter.BoxStorageOrders != null && Parameter.BoxStorageOrders.Count > 0) { customerID = (int)Parameter.BoxStorageOrders[0].CustomerID; };

            if (stepParameter.OrdersInserted != null && stepParameter.OrdersInserted.Count > 0 && stepParameter.OrdersInserted[0] != null)
            {
                //isRenewal = stepParameter.OrdersInserted[0].IsRenewal; 
                orderVatValue = stepParameter.OrdersInserted[0].OrderVatValue;
            };

            var notRenewedModules = new List<MyDatacenterModule>();
            int? renewProjectId = null;
            string renewProjectName = null;

            if (Parameter.ProjectData != null && Parameter.ProjectData.RenewProjectId.HasValue)
            {
                renewProjectId = Parameter.ProjectData.RenewProjectId;
                var projectDetails = technoReadModelInterface.GetMyDataCenterProjectDetails(renewProjectId.Value);
                renewProjectName = projectDetails.Name;
                

                foreach (var IncludedModule in projectDetails.IncludedModules)
                {
                    if (!stepParameter.OrdersInserted.Any(oi => (int)oi.ModuleType == (int)IncludedModule.ModuleType && oi.ServiceID == IncludedModule.Id))
                    {
                        IncludedModule.ServiceArticleName = _technoServReadModelInterface.GetMyDatacenterServiceCommercialInfo(IncludedModule.Id, IncludedModule.ModuleType).ServiceDescription;
                        notRenewedModules.Add(IncludedModule);
                    }
                }
            }

            var myParameters = new DTO.MyDatacenterSendOrderEmailParameters()
            {
                MultiOrderID = stepResult.MultiOrderId,
                RenewProjectId = renewProjectId,
                RenewProjectName = renewProjectName,
                Orders = stepParameter.OrdersInserted,
                CustomerID = customerID,
                OrderVatValue = orderVatValue,
                NotRenewedModules = notRenewedModules,
                BundleCode = stepResult.BundleCode,
                BundleCustomerName = stepResult.BundleCustomerName ?? renewProjectName
            };

            base.ExecuteWorkflowAsync("Aruba.Workflow.ArubaWF.DcServices", "Aruba.Workflow.ArubaWF.DcServices.MyDatacenter.WFMyDatacenterSendOrderEmail", myParameters);

            var orders = new List<int>();
            orders = stepParameter.OrdersInserted.Where(x => x.OrderID != null).Select(x => (int)x.OrderID).ToList();

            var services = new List<DTO.InvoiceDataService>();
            services.AddRange(GetServiceInfo(stepParameter.OrdersInserted.Where(x => x.ModuleType == DTO.Enums.MyDatacenterModuleType.Server).ToList(), DTO.Enums.InvoiceServiceType.ServerDedicati));
            services.AddRange(GetServiceInfo(stepParameter.OrdersInserted.Where(x => x.ModuleType == DTO.Enums.MyDatacenterModuleType.Housing).ToList(), DTO.Enums.InvoiceServiceType.Housing));
            services.AddRange(GetServiceInfo(stepParameter.OrdersInserted.Where(x => x.ModuleType == DTO.Enums.MyDatacenterModuleType.CloudBackup).ToList(), DTO.Enums.InvoiceServiceType.ServerDedicati_Cloud_Backup));
            services.AddRange(GetServiceInfo(stepParameter.OrdersInserted.Where(x => x.ModuleType == DTO.Enums.MyDatacenterModuleType.Firewall).ToList(), DTO.Enums.InvoiceServiceType.ServerDedicati_Firewall));
            services.AddRange(GetServiceInfo(stepParameter.OrdersInserted.Where(x => x.ModuleType == DTO.Enums.MyDatacenterModuleType.Switch).ToList(), DTO.Enums.InvoiceServiceType.ServerDedicati_Switch));
            services.AddRange(GetServiceInfo(stepParameter.OrdersInserted.Where(x => x.ModuleType == DTO.Enums.MyDatacenterModuleType.BoxStorage).ToList(), DTO.Enums.InvoiceServiceType.ServerDedicati_Box_Storage));

            var login = ContextUserName;

            SetInvoiceData(login, services, orders);
        }

        private List<DTO.InvoiceDataService> GetServiceInfo(List<DTO.MyDatacenterStepResult> res, DTO.Enums.InvoiceServiceType invoiceServiceType)
        {
            return res.Select(x => new DTO.InvoiceDataService()
            {
                ServiceType = invoiceServiceType,
                IdService = x.ServiceID ?? 0,
                ServiceDescription = x.ServiceName,
            }).ToList();
        }

        private void SetInvoiceData(string login, List<DTO.InvoiceDataService> services, List<int> orders)
        {
            var invoiceParameter = new DTO.SetInvoicingDataRequest();
            invoiceParameter.CustomerInvoiceIdentity = Parameter.CustomerInvoiceIdentity;
            invoiceParameter.IDCompany = 1;
            invoiceParameter.AppName = Message.AppName;
            invoiceParameter.ClientIP = ClientIP;
            invoiceParameter.IDCompany = CompanyID ?? 1;
            invoiceParameter.Operator = UserContext.UserName;
            invoiceParameter.Login = login;
            invoiceParameter.Services = services;
            invoiceParameter.Orders = orders;

            base.ExecuteWorkflowAsync("Aruba.Workflow.ArubaWF", "Aruba.Workflow.ArubaWF.WFInvoice.WFSetInvoiceData", invoiceParameter);
        }

    }
}

