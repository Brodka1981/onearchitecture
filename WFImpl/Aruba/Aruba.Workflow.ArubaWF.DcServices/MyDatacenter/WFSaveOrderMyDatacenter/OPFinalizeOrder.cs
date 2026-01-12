using Aruba.Business.DTO;
using Aruba.Interfaces.Common.Extensions;
using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.ArubaWF.DcServices.Common;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.ArubaWF.DcServices.MyDatacenter
{
    public class OPFinalizeOrder : OperationBase<DTO.MyDatacenterFinalizeOrderParameters, ReadModel.PostOrderMyDatacenterResult, NullWorkflowOperationValidator<DTO.MyDatacenterFinalizeOrderParameters>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        COMM_ReadModelInterface _commReadModelInterface;
        TECHNO_COMM_ModelInterface _technoCommModelInterface;
        TECHNO_COMM_ReadModelInterface _technoCommReadModelInterface;
        TECHNO_SERV_ModelInterface _technoServModelInterface;
        TECHNO_SERV_ReadModelInterface _technoServReadModelInterface;
        private DbContextTransaction _transactionToBeClosed;

        bool orderSaved = false;
        List<int> distinctOrders = new List<int>();

        public OPFinalizeOrder(DTO.MyDatacenterFinalizeOrderParameters parameter, TECHNO_COMM_ModelInterface technoCommModelInterface, TECHNO_SERV_ModelInterface technoServModelInterface, DbContextTransaction transactionToBeClosed) : base(parameter)
        {
            _technoCommModelInterface = technoCommModelInterface;
            _technoServModelInterface = technoServModelInterface;
            _technoCommReadModelInterface = new TECHNO_COMM_ReadModelInterface(UserContext);
            _technoServReadModelInterface = new TECHNO_SERV_ReadModelInterface(UserContext);
            _commReadModelInterface = new COMM_ReadModelInterface(UserContext);
            _transactionToBeClosed = transactionToBeClosed;
        }

        public override void Run()
        {
            if (Parameter == null)
            {
                return;
            }

            if (Parameter.OrdersInserted != null && Parameter.OrdersInserted.Any())
            {
                //Create multiorder
                distinctOrders = Parameter.OrdersInserted.Where(x => x.OrderID != null).Select(x => x.OrderID.Value).Distinct().ToList();
                if (distinctOrders.Count >= 1)
                {
                    var multiOrderId = _technoCommReadModelInterface.GetNewIdMultiOrdine();
                    _technoCommModelInterface.InsertMultiorder(distinctOrders, multiOrderId);
                    Result = new ReadModel.PostOrderMyDatacenterResult(multiOrderId, Parameter.ProjectID);
                    Result.BundleCode = Parameter.BundleCode;
                    Result.BundleCustomerName = Parameter.BundleCustomerName;
                }
                else
                {
                    throw new WorkflowOperationException(MessageCodesMyDatacenter.ERR_MYDC_NO_ORDERS);
                }

                TryToValidateCustomPricelistPolicies();

                //if it's an autoRenew, i dont' have the userContext, so it's better to check it before doing this operation.
                if (UserContext != null && UserContext.IDLoginTechnorail.HasValue)
                {
                    _technoCommModelInterface.SetMyDatacenterEnabledUser(UserContext.IDLoginTechnorail.Value);
                }
                //else
                //{
                //    throw new WorkflowOperationException(MessageCodesMyDatacenter.ERR_MYDC_IDLOGIN_MISSING);
                //}

                //group by voucherId - this solution allows to use more vouchers in one single multi-order, but now we expect only one single voucher for multiorder
                //                   - the orders grouped by the same voucherId will be assigned with the current MultiorderID, furthermore we assume that all the grouped orders share the same base infos except the order items.
                var vouchersUsed = Parameter.OrdersInserted
                                    .Where(o => o.VoucherUsed != null)
                                    .Select(o => o.VoucherUsed)
                                    .GroupBy(v => v.VoucherID)
                                    .Select(g => new DTO.Voucher.VoucherDiscountUsed {
                                          VoucherID = g.Key,
                                          VoucherVersion = g.First().VoucherVersion,
                                          UseID = Guid.NewGuid(),   
                                          Order = new DTO.Voucher.Order {
                                              Code = Result.MultiOrderId,     
                                              Items = g.SelectMany(v => v.Order.Items).ToList(),
                                              VoucherCode = g.First().Order.VoucherCode, 
                                              CompanyCode = g.First().Order.CompanyCode,
                                              Username = g.First().Order.Username,
                                              SalesAreaCode = g.First().Order.SalesAreaCode
                                          }
                                    }).ToList();

                if (vouchersUsed.Count > 0) {
                    var voucherModelInterface = new VOUCHER_ModelInterface(UserContext);

                    //Iterate through each used voucher to register their use
                    foreach (var voucherUsed in vouchersUsed) {
                        var voucherResult = voucherModelInterface.CreateVoucherDiscountUsed(voucherUsed);
                    }
                }

                if (_transactionToBeClosed != null)
                {
                    _transactionToBeClosed.Commit();
                    _transactionToBeClosed.Dispose();
                }

                orderSaved = true;

                //if current user is a reseller's customer then execute payment immediately 
                if (UserContext != null && UserContext.IsCloudResellerCustomerUser())
                {
                    try
                    {
                        var device = GetWalletDevice();

                        var devicePaymentInternal = new DevicePaymentInternal();

                        devicePaymentInternal.DeviceID = device.ID;
                        devicePaymentInternal.DeviceType = DTO.Enums.DeviceType.WalletArubaCloud;
                        devicePaymentInternal.OrderId = Result.MultiOrderId;
                        devicePaymentInternal.ServiceType = DTO.Enums.ServiceType.DedicatedServer;

                        if (Parameter.EnableAutoRenew.HasValue && Parameter.EnableAutoRenew.Value)
                        {
                            var customInfo = new List<string>();

                            customInfo.AddRange(new[] {
                                "JoinCardService=5",
                                "dont_send_autorenew_enabled_email",
                                "EnableMyDatacenterAutoRenew=true",
                                "FrequencyAutoRenewDuration=1"
                            });

                            devicePaymentInternal.CustomInfo = customInfo.ToArray();
                        }

                        var result = ExecuteWorkflow("Aruba.Workflow.ArubaWF", "Aruba.Workflow.ArubaWF.WFPayment.WFPostDevicePayment", devicePaymentInternal, false);

                        //if errors then cancel the order 
                        if (!result.Success || result.GetResultValue<ReadModel.DevicePaymentResult>()?.PaymentState == ReadModel.DevicePaymentResult.DevicePaymentState.NotPaid) {
                            //not paid state returned by CBA could refere also to already paid orders, to avoid cancel a pid order let's check the payment status 
                            var order = _technoCommReadModelInterface.GetOrderTotal(Result.MultiOrderId);
                            if(order != null && !order.PaymentId.HasValue) {
                                CancelMultiOrder(Result.MultiOrderId);
                                throw new Exception($"Error paying with Wallet order {Result.MultiOrderId}.");
                            }
                        }
                    } catch (Exception ex) {
                        CancelMultiOrder(Result.MultiOrderId);
                        throw new WorkflowOperationException(MessageCodesMyDatacenter.ERR_MYDC_CLOUDRSCST_WALLETPAYMENT_ERRORS.AddPar(ex.Message), ex);
                    }
                }
            }
        }

        /// <summary>
        /// Raises a WorkflowOperationException with message <see cref="MessageCodesMyDatacenter.ERR_MYDC_CUSTOMPRICELIST_POLICY_VIOLATION"/> if custom pricelist policies violations occur
        /// </summary>
        private void TryToValidateCustomPricelistPolicies()
        {
            if (Parameter.OrdersInserted.Any(o => o.ModuleType == DTO.Enums.MyDatacenterModuleType.Housing) || Parameter.OrdersInserted.Any(o => o.ModuleType == DTO.Enums.MyDatacenterModuleType.Project))
                return;

            //Validate custom pricelist policies if any
            try
            {
                var isRenewal = Parameter.OrdersInserted.Any(o => o.IsRenewal);
                if (isRenewal)
                {
                    //Renewal case
                    foreach (var order in Parameter.OrdersInserted)
                    {
                        //retrieve custom pricelist by serviceid 
                        var cplInfo = _technoServReadModelInterface.GetCustomPriceListInfoFromServiceDetails(order.ServiceID.Value, ToReadModelServiceType(order.ModuleType), _commReadModelInterface);

                        //check configuration validity 
                        if (cplInfo == null || cplInfo.IsConfigurationExpired)
                        {
                            continue;
                        }

                        //check upgrade purchase order policies 
                        if (order.ConguaglioAmount > 0 && cplInfo.ConfigurationValidityUpgradeEndUtc.HasValue && cplInfo.ConfigurationValidityUpgradeEndUtc.Value.Date <= DateTime.UtcNow.Date)
                        {
                            throw new ApplicationException($"UPGRADE policy violated: the last allowed date ({cplInfo.ConfigurationValidityUpgradeEndUtc.Value.Date.AddMilliseconds(-1)}) to upgrade all services for this custom pricelist configuration ({cplInfo.ConfigurationCode}) has expired.");
                        }

                        //check renewal purchase order policies 
                        if (cplInfo.ConfigurationValidityRenewEndUtc.HasValue && cplInfo.ConfigurationValidityRenewEndUtc.Value.Date <= DateTime.UtcNow.Date)
                        {
                            throw new ApplicationException($"RENEWAL policy violated: the last allowed date ({cplInfo.ConfigurationValidityRenewEndUtc.Value.Date.AddMilliseconds(-1)}) to renew all services for this custom pricelist configuration ({cplInfo.ConfigurationCode}) has expired.");
                        }

                        //check max allowed expiry date policy
                        if (cplInfo.ConfigurationMaxExpireUtc.HasValue && cplInfo.ConfigurationMaxExpireUtc.Value.ConvertToItalianDate().Date < order.ExpiringDate.Value.Date.AddMonths(order.Duration.Value))
                        {
                            throw new ApplicationException($"MAX-EXPIRY-DATE policy violated: the last allowed date ({cplInfo.ConfigurationMaxExpireUtc.Value.Date}) to renew the service {order.ServiceName} for this custom pricelist configuration {cplInfo.ConfigurationCode} has been exceeded by the selected duration ({order.Duration} months) in this order, due to the current expiry date ({order.ExpiringDate.Value.Date}) .");
                        }
                    }
                }
                else
                {
                    //First purchase case
                    //==>> nel primo acquisto, recuperiamo le date delle policy per associazione UTENTE listino e le confrontiamo con la data corrente
                    var cplInfo = _commReadModelInterface.GetCustomPriceListInfoByUser(UserContext.UserName, "DED-SRV");

                    //check configuration validity 
                    if (cplInfo == null)
                    {
                        return;
                    }

                    //check if it is expired, if so throw a link-active-on-expired-configuration policy violation
                    if (cplInfo.IsConfigurationExpired)
                    {
                        throw new ApplicationException($"LINK-ACTIVE-ON-EXPIRED-CONFIGURATION policy violated: the first purchase is forbidden for all users bound to an expired configuration. It needs to terminate linking of this user {UserContext.UserName} on this custom pricelist expired configuration ({cplInfo.ConfigurationCode}).");
                    }

                    //check first-purchase order policy
                    if (cplInfo.ConfigurationValidityFirstPurchaseEndUtc.HasValue && cplInfo.ConfigurationValidityFirstPurchaseEndUtc.Value.Date <= DateTime.UtcNow.Date)
                    {
                        throw new ApplicationException($"FIRST-PURCHASE policy violated: the last allowed date ({cplInfo.ConfigurationValidityFirstPurchaseEndUtc.Value.Date.AddMilliseconds(-1)}) to purchase all services for this custom pricelist configuration ({cplInfo.ConfigurationCode}) has expired.");
                    }

                    //check max allowed expiry date policy
                    if (cplInfo.ConfigurationMaxExpireUtc.HasValue && Parameter.OrdersInserted.Any(o => o.Duration.HasValue && cplInfo.ConfigurationMaxExpireUtc.Value.Date < DateTime.UtcNow.Date.AddMonths(o.Duration.Value)))
                    {
                        throw new ApplicationException($"MAX-EXPIRY-DATE policy violated: one of the services selected duration in the order exceeds the last allowed date ({cplInfo.ConfigurationMaxExpireUtc.Value.Date}) for this custom pricelist configuration {cplInfo.ConfigurationCode}.");
                    }
                }
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesMyDatacenter.ERR_MYDC_CUSTOMPRICELIST_POLICY_VIOLATION.AddPar(ex.Message), ex);
            }
        }

        public override void Reverse()
        {
            //Nothing to do because everything is rolled back by the first step.
        }


        private ServiceReferences.CBASEC_ServiceReference.ArubaCloudWalletData GetWalletDevice()
        {
            var cba = ServiceReferences.ServiceManager.Get_CBASEC_ServiceClient();
            var request = new ServiceReferences.CBASEC_ServiceReference.GetDevices_Request
            {
                Company_ID = UserContext.CompanyID,
                Correlation_ID = Guid.NewGuid(),
                UserType_ID = 4,
                User_Login = UserContext.ProviderLogin,
                User_IPAddress = ClientIP
            };
            var devices = cba.GetDevices(request);

            if (devices.Result_Data.Success && devices.ArubaCloudWallets != null) {
                return devices.ArubaCloudWallets.FirstOrDefault();
            }

            throw new Exception(devices.Result_Data.Message);
        }

        private void CancelMultiOrder(string multiOrderId)
        {
            var technoCommModelInterface = new TECHNO_COMM_ModelInterface(UserContext);
            var technoCommReadModelInterface = new TECHNO_COMM_ReadModelInterface(UserContext);

            using (var transaction = new TransactionScope())
            {
                ReadModel.MultiOrderDetail multiOrderDetail = technoCommReadModelInterface.GetMultiorderdetail(multiOrderId);

                foreach (var orderToCancel in multiOrderDetail.Orders)
                {
                    var resultCancelOrder = technoCommModelInterface.CancelOrder(orderToCancel.OrderId, null, false);
                    if (resultCancelOrder.ReturnValue != 1)
                    {
                        var error = $"Error on order {orderToCancel.OrderId}:  {resultCancelOrder.DescErrore}";
                        throw new WorkflowOperationException(MessageCodesDedicatedServer.ERR_DCSERVICE_CANCELORDER.AddPar(orderToCancel.OrderId).AddPar(error));
                    }
                }

                transaction.Complete();
            }
        }

        private string EvaluateBundleCode()
        {
            var result = "";

            if (Parameter.ProjectID.HasValue)
            {
                result = "MCI";
            }

            return result;
        }

        private ReadModel.Enums.ServiceType ToReadModelServiceType(DTO.Enums.MyDatacenterModuleType moduleType)
        {
            switch (moduleType)
            {
                case DTO.Enums.MyDatacenterModuleType.Server:
                    return ReadModel.Enums.ServiceType.DedicatedServer;

                case DTO.Enums.MyDatacenterModuleType.Firewall:
                    return ReadModel.Enums.ServiceType.ServerDedicatiFirewall;

                case DTO.Enums.MyDatacenterModuleType.Switch:
                    return ReadModel.Enums.ServiceType.ServerDedicatiSwitch;

                case DTO.Enums.MyDatacenterModuleType.CloudBackup:
                    return ReadModel.Enums.ServiceType.ServerDedicatiCloudBackup;

                case DTO.Enums.MyDatacenterModuleType.BoxStorage:
                    return ReadModel.Enums.ServiceType.ServerDedicatiBoxStorage;

                default:
                    throw new ArgumentException($"module-type not managed: {moduleType}");
            }

        }
    }
}
