using Aruba.Business.DTO;
using Aruba.Business.Entities.Mapping.Esecurity.Spid;
using Aruba.Business.ReadModel;
using Aruba.Interfaces.Esecurity;
using Aruba.Interfaces.Esecurity.Interfaces;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.ESecurity.Spid.WFValidatorsSpid;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Configuration;
using System.Linq;
using System.Text;

namespace Aruba.Workflow.ESecurity.Spid
{
    public class WFRevokeExpiredSpidService : WorkflowBase<RevokeSpidServices, 
                                                           ESecurityOrderProcessingResponse, 
                                                           WFRevokeExpiredSpidServiceValidator>
    {
        private ISpidProvisioningProvider _spidProvider;
        private readonly ISpidBusinessLayer _spidBl;

        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return true; } }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            return new ObservableCollection<IOperationBase>();
        }

        public override void ExecuteNextWorkflowAsync()
        { 
            if(_spidProvider != null)
            {
                _spidProvider.Dispose();
                _spidProvider = null;
            }
        }

        public WFRevokeExpiredSpidService(MessageBrokerRequest message) : base(message)
        {
            var _providerMapper = new ProviderMapper();
            var _businessMapper = new BusinessMapper();

            _spidBl = new SPIDBL(
                _providerMapper, 
                _businessMapper, 
                UserContext, 
                new SpidBusinessConfiguration(
                    ConfigurationManager.AppSettings["Spid.Import.ConventionCodeImportBE"],
                    ConfigurationManager.AppSettings["Spid.Import.ConventionCodeRenewImportBE"],
                    int.Parse(ConfigurationManager.AppSettings["Spid.Renew.DaysBeforeExpire"])
                )
                );

            _spidProvider = new ExentricaSpidProvider(
                                        _providerMapper,
                                        _businessMapper,
                                        ConfigurationManager.AppSettings["Spid.ExentricaApiDomain"],
                                        ConfigurationManager.AppSettings["Spid.ExentricaApiUserName"],
                                        ConfigurationManager.AppSettings["Spid.ExentricaApiPassword"]);

            bool actionDelete;
            if (bool.TryParse(ConfigurationManager.AppSettings["ActiveActionDeleteSpid"], out actionDelete))
                actionDelete = bool.Parse(ConfigurationManager.AppSettings["ActiveActionDeleteSpid"]);

            // revoke expired services
            Steps.Add(new OPRevokeSpidServices(
                _spidBl,
                _spidProvider,
                new RevokeSpidServicesRequest(
                      Parameter.StartingDateTime.Value
                    , Parameter.OrderPaymentDeadlineDays.Value
                    , actionDelete
                    , Parameter.MaxServicesToRevoke.Value
                    , Parameter.DayFromNoteToSkip.Value
                    )
                ));

            // get unpaid orders for revoked services
            Steps.Add(new OPGetUnpaidOrders(_spidBl, new List<int>()));

            // delete Unpaid orders for revoked services
            Steps.Add(new OPCancelUnpaidSpidOrder(_spidBl, new OPCancelUnpaidSpidOrderRequest() { OrdersToDelete = new List<OrderToDelete>() }));

            // delete Unpaid orders for revoked services
            Steps.Add(new OPSendCancelOrderMail(_spidBl, new CustAreaOderRequest() { IDOrders = new List<int>() }));

        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
            if (operation is OPGetUnpaidOrders)
            {
                var revokeOperation = GetStepOperation<OPRevokeSpidServices>();
                if (revokeOperation != null && revokeOperation.Result != null)
                {
                    var op = operation as OPGetUnpaidOrders;
                    if (revokeOperation.Result.RevokedServices != null && revokeOperation.Result.RevokedServices.Any())
                        op.Parameter.AddRange(revokeOperation.Result.RevokedServices);
                    if (revokeOperation.Result.DeletedChildServices != null && revokeOperation.Result.DeletedChildServices.Any())
                        op.Parameter.AddRange(revokeOperation.Result.DeletedChildServices);
                }
                return;
            }

            if (operation is OPCancelUnpaidSpidOrder)
            {
                var deleteDeliveryOperation = GetStepOperation<OPGetUnpaidOrders>();
                if (deleteDeliveryOperation != null
                    && deleteDeliveryOperation.Result != null
                    && deleteDeliveryOperation.Result.OrdersToDelete != null
                    && deleteDeliveryOperation.Result.OrdersToDelete.Any()
                    )
                {
                    var op = operation as OPCancelUnpaidSpidOrder;
                    op.Parameter.OrdersToDelete = new List<OrderToDelete>(deleteDeliveryOperation.Result.OrdersToDelete);
                }
                return;
            }

            if (operation is OPSendCancelOrderMail)
            {
                var cancelUnpaidSpidOrder = GetStepOperation<OPCancelUnpaidSpidOrder>();
                if (cancelUnpaidSpidOrder != null
                    && cancelUnpaidSpidOrder.Result != null
                    && cancelUnpaidSpidOrder.Result.Any(a => a.Succeeded)
                    )
                {
                    var op = operation as OPSendCancelOrderMail;
                    op.Parameter.IDOrders = new List<int>(cancelUnpaidSpidOrder.Result.Where(b => b.Succeeded && b.OrderId.HasValue)
                                                                                      .Select(c => c.OrderId.Value)
                                                                                      .Distinct()
                                                                                      .ToList());
                }
                return;
            }

        }

        public override ESecurityOrderProcessingResponse GetResult()
        {
            if (Parameter == null)
                return new ESecurityOrderProcessingResponse()
                {
                    ResultCode = -1,
                    ResultMessage = "RevokeSpidServices Parameter is null",
                };

            string opName = null;

            var sb = new StringBuilder();

            int totalRecordsProcessed = 0 , totalSucceeded = 0, totalSkipped = 0;

            #region OPRevokeSpidServices

            opName = nameof(OPRevokeSpidServices);

            var opRevoke = GetStepOperation<OPRevokeSpidServices>();
            
            if (opRevoke == null
                || opRevoke.Result == null
                || opRevoke.Result.RevokeResult == null)
                sb.AppendLine($"{opName} result is null");
            else if (!opRevoke.Result.RevokeResult.Any())
                sb.AppendLine($"{opName} no data found to revoke");
            else
            {
                if (opRevoke.Result.RevokeResult.Any(a => a.SuccessRevoke))
                    sb.AppendLine($"{opName} Revoked services: {string.Join(" , ", opRevoke.Result.RevokeResult.Where(x => x.SuccessRevoke).Select(x => x.ServiceID))}");
                if (opRevoke.Result.RevokeResult.Any(b => !b.SuccessRevoke))
                    sb.AppendLine($"{opName} NOT revoked services: {string.Join(" , ", opRevoke.Result.RevokeResult.Where(x => !x.SuccessRevoke).Select(x => x.ServiceID))}");
                if (opRevoke.Result.DeletedChildServices.Any())
                    sb.AppendLine($"{opName} Deleted childs services {string.Join(" , ", opRevoke.Result.DeletedChildServices)}");

                if (opRevoke.Result.RevokeResult.Where(g => g.UpdatedResult != null && g.UpdatedResult.Any()).Any())
                {
                    totalRecordsProcessed = opRevoke.Result.RevokeResult.Count();
                    totalSucceeded = opRevoke.Result.RevokeResult.Where(a => a.SuccessRevoke).Count();
                    totalSkipped = opRevoke.Result.RevokeResult.Where(b => b.RevokeSkipped).Count();

                    var listUpd = new List<int>();
                    var listNotUpd = new List<int>();
                    foreach (var updates in opRevoke.Result.RevokeResult.Where(g => g.UpdatedResult != null && g.UpdatedResult.Any()))
                    {
                        listUpd.AddRange(updates.UpdatedResult.Where(k => k.SuccessUpdate).Select(l => l.ServiceID).Distinct());
                        listNotUpd.AddRange(updates.UpdatedResult.Where(r => !r.SuccessUpdate).Select(d => d.ServiceID).Distinct());
                    }

                    if (listUpd.Any())
                        sb.AppendLine($"{opName} Updated services {string.Join(" , ", listUpd.Distinct())}");

                    if (listNotUpd.Any())
                        sb.AppendLine($"{opName} NOT Updated services {string.Join(" , ", listNotUpd.Distinct())}");
                }

                if (!string.IsNullOrWhiteSpace(opRevoke.Result.ErrorExecution))
                    sb.AppendLine($"{opName} ErroreExecutions {opRevoke.Result.ErrorExecution}");
            }

            #endregion OPRevokeSpidServices

            #region OPGetUnpaidOrders

            opName = nameof(OPGetUnpaidOrders);
            
            var opGetUnpaidOrders = GetStepOperation<OPGetUnpaidOrders>();
            
            if (opGetUnpaidOrders == null || opGetUnpaidOrders.Result == null)
                sb.AppendLine($"{opName} result is null");
            else if (opGetUnpaidOrders.Result.OrdersToDelete == null || !opGetUnpaidOrders.Result.OrdersToDelete.Any())
                sb.AppendLine($"{opName} no orders unpayed to delete found");
            else
            {
                sb.AppendLine($"{opName} unpaid ordes : ");

               opGetUnpaidOrders.Result.OrdersToDelete.ForEach(l => { 
                    sb.AppendLine($"OrderID : {l.OrderID} - IsMultiOrder : {l.IsMultiOrder}");
                });
            }

            #endregion OPGetUnpaidOrders

            #region OPCancelUnpaidSpidOrder

            opName = nameof(OPCancelUnpaidSpidOrder);
            
            var opCancelUnpaidOrder = GetStepOperation<OPCancelUnpaidSpidOrder>();
            
            if (opCancelUnpaidOrder == null
                || opCancelUnpaidOrder.Result == null)
                sb.AppendLine($"{opName} result is null");
            else if (!opCancelUnpaidOrder.Result.Any())
                sb.AppendLine($"{opName} no orders to cancel found");
            else
            {
                if (opCancelUnpaidOrder.Result.Count().Equals(1)
                    && !opCancelUnpaidOrder.Result.First().Succeeded
                    && !opCancelUnpaidOrder.Result.First().OrderId.HasValue
                    )
                    sb.AppendLine($"{opName}: {opCancelUnpaidOrder.Result.First().ErrorMessage}");
                else
                {
                    if (opCancelUnpaidOrder.Result.Any(x => x.Succeeded))
                        sb.AppendLine($"{opName}: cancelled orders: {string.Join(" , ", opCancelUnpaidOrder.Result.Where(x => x.Succeeded).Select(x => x.OrderId))}");
                    if (opCancelUnpaidOrder.Result.Any(x => !x.Succeeded && x.OrderId.HasValue))
                        sb.AppendLine($"{opName}: failed to cancel orders: {string.Join(" , ", opCancelUnpaidOrder.Result.Where(x => !x.Succeeded).Select(x => x.OrderId))}");
                }
            }
            
            #endregion OPCancelUnpaidSpidOrder

            #region OPSendCancelOrderMail

            opName = nameof(OPSendCancelOrderMail);
            
            var opSendCancelOrderMail = GetStepOperation<OPSendCancelOrderMail>();
            
            if (opSendCancelOrderMail == null
                || opSendCancelOrderMail.Result == null)
                sb.AppendLine($"{opName} result is null");
            else if (!opSendCancelOrderMail.Result.Any())
                sb.AppendLine($"{opName} no orders to send email");
            else
            {
                if (opSendCancelOrderMail.Result.Count().Equals(1)
                    && !opSendCancelOrderMail.Result.First().Succeeded
                    && !opSendCancelOrderMail.Result.First().OrderId.HasValue
                    )
                    sb.AppendLine($"{opName}: {opSendCancelOrderMail.Result.First().ErrorMessage}");
                else
                {
                    if (opSendCancelOrderMail.Result.Any(x => x.Succeeded))
                        sb.AppendLine($"{opName}: mail sended for orders: {string.Join(" , ", opSendCancelOrderMail.Result.Where(x => x.Succeeded).Select(x => x.OrderId))}");
                    if (opSendCancelOrderMail.Result.Any(x => !x.Succeeded && x.OrderId.HasValue))
                        sb.AppendLine($"{opName}: failed to send email for orders: {string.Join(" , ", opSendCancelOrderMail.Result.Where(x => !x.Succeeded).Select(x => x.OrderId))}");
                }
            }

            #endregion OPSendCancelOrderMail

            return new ESecurityOrderProcessingResponse()
            {
                TotalRecordsProcessed = totalRecordsProcessed,
                TotalSucceeded = totalSucceeded,
                TotalSkipped = totalSkipped,
                ResultCode = 0,
                ResultMessage = sb.ToString()
            };
        }
    }
}
