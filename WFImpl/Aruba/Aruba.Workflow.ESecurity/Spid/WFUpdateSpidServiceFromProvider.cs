using Aruba.Business.DTO;
using Aruba.Business.DTO.Enums;
using Aruba.Business.Entities.Mapping.Esecurity.Spid;
using Aruba.Business.ReadModel;
using Aruba.Interfaces.Esecurity;
using Aruba.Interfaces.Esecurity.Interfaces;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.ESecurity.Spid.WFValidators;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Configuration;
using System.Linq;

namespace Aruba.Workflow.ESecurity.Spid
{
    public class WFUpdateSpidServiceFromProvider : WorkflowBase<WFUpdateSpidDataFromProviderRequest, 
                                                                WFUpdateSpidServiceFromProviderResponse, 
                                                                WFUpdateSpidServiceFromProviderValidator
                                                               >
    {
        private readonly ISpidBusinessLayer _spidBl;
        private ISpidProvisioningProvider _spidProvider;

        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return false; } }
        public override ObservableCollection<IOperationBase> GetSteps() 
        { 
            return new ObservableCollection<IOperationBase>(); 
        }

        public override void ExecuteNextWorkflowAsync()
        {
            if (_spidProvider != null)
            {
                _spidProvider.Dispose();
                _spidProvider = null;
            }
        }

        public WFUpdateSpidServiceFromProvider(MessageBrokerRequest message) : base(message)
        {
            var providerMapper = new ProviderMapper();
            var businessMapper = new BusinessMapper();

            _spidBl = new SPIDBL(
                providerMapper,
                businessMapper,
                UserContext,
                new SpidBusinessConfiguration(null, null, int.Parse(ConfigurationManager.AppSettings["Spid.Renew.DaysBeforeExpire"]))
                );

            _spidProvider = new ExentricaSpidProvider(
                  providerMapper
                , businessMapper
                , ConfigurationManager.AppSettings["Spid.ExentricaApiDomain"]
                , ConfigurationManager.AppSettings["Spid.ExentricaApiUserName"]
                , ConfigurationManager.AppSettings["Spid.ExentricaApiPassword"]);


            bool actionDelete;
            if (bool.TryParse(ConfigurationManager.AppSettings["ActiveActionDeleteSpid"], out actionDelete))
                actionDelete = bool.Parse(ConfigurationManager.AppSettings["ActiveActionDeleteSpid"]);

            Steps.Add(new OPGetLastSpidDataFromProvider(
                        _spidProvider,
                        _spidBl
                        , Parameter.IDAnagraficaTechnorail
                        , actionDelete
                        ));

            Steps.Add(new OPCreateRequestForUpdateSpidData(
                _spidBl,
                new MergeSpidDataRequest()
                {
                    IDAnagraficaTechnorail = Parameter.IDAnagraficaTechnorail
                }));

            Steps.Add(new OPUpdateSpidServiceData(
                _spidBl,
                new List<UpdateSpidServiceDataRequest>()
                ));

            Steps.Add(new OPDeleteDeliverySpidService(
                _spidBl,
                new DeleteSpidServiceRequest() { 
                    ListOfServiceID = new List<int>()
                    }
                ));

            Steps.Add(new OPGetUnpaidOrders(
                _spidBl,
                new List<int>()
            ));

            Steps.Add(new OPCancelUnpaidSpidOrder(
                _spidBl,
                new OPCancelUnpaidSpidOrderRequest()
                {
                    OrdersToDelete = new List<OrderToDelete>()
                }
            ));

            // delete Unpaid orders for revoked services
            Steps.Add(new OPSendCancelOrderMail(
                _spidBl,
                 new CustAreaOderRequest()
                 {
                     IDOrders = new List<int>()
                 }
            ));

        }



        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
            if (operation is OPCreateRequestForUpdateSpidData)
            {
                var op = GetStepOperation<OPCreateRequestForUpdateSpidData>();
                var opPrev = GetStepOperation<OPGetLastSpidDataFromProvider>().Result;

                if (opPrev != null && opPrev != null && opPrev.SpidsFromProviderToUpdate != null)
                    op.Parameter.SpidsFromProvider = opPrev.SpidsFromProviderToUpdate;

                op.Parameter.IDAnagraficaTechnorail = Parameter.IDAnagraficaTechnorail;
                return;
            }

            if (operation is OPUpdateSpidServiceData)
            {
                var op = operation as OPUpdateSpidServiceData;
                var opPrev = previousOperation as OPCreateRequestForUpdateSpidData;

                if (opPrev.Result != null
                    && opPrev.Result.ToUpdate != null
                    && opPrev.Result.ToUpdate.Any())
                    foreach (var item in opPrev.Result.ToUpdate)
                    {
                        op.Parameter.Add(new UpdateSpidServiceDataRequest()
                        {
                            ServiceId = item.ServiceId,
                            CredentialId = item.CredentialId,
                            LevelType = item.LevelType,
                            NewExpirationDateUtc = item.ExpirationDateUtc,
                            NewStatusId = item.Status
                        });
                    }
                return;
            }

            if (operation is OPDeleteDeliverySpidService)
            {
                var op = operation as OPDeleteDeliverySpidService;
                var listOfServiceID = new List<int>();

                // prelevo la lista delle identità che non esistono
                var fromProvider = GetStepOperation<OPGetLastSpidDataFromProvider>().Result;

                if (fromProvider != null
                    && fromProvider.IdentityServicesToCancel != null
                    && fromProvider.IdentityServicesToCancel.Any()
                    )
                    listOfServiceID.AddRange(fromProvider.IdentityServicesToCancel.Distinct());

                // prelevo la lista dei servizi che hanno ricevuto lo stato cancellato
                var resToDelete = GetStepOperation<OPCreateRequestForUpdateSpidData>().Result;

                if (resToDelete != null
                    && resToDelete.ToDelete != null
                    && resToDelete.ToDelete.Any()
                )
                    listOfServiceID.AddRange(resToDelete.ToDelete.Select(f => f.ServiceId.Value).Distinct());

                op.Parameter.ListOfServiceID = new List<int>(listOfServiceID.Distinct());
                return;
            }

            if (operation is OPGetUnpaidOrders)
            {
                var op = operation as OPGetUnpaidOrders;
                var opPrev = GetStepOperation<OPDeleteDeliverySpidService>();

                if (   opPrev != null
                    && opPrev.Result != null
                    && opPrev.Result.DeleteDeliveryService != null
                    && opPrev.Result.DeleteDeliveryService.Any()
                    )
                    op.Parameter.AddRange(new List<int>(opPrev.Result
                                                              .DeleteDeliveryService
                                                              .Where(a => a.Success)
                                                              .Select(b => b.ServiceID)
                                                              .Distinct()
                                                        )
                        );
                return;
            }

            if (operation is OPCancelUnpaidSpidOrder)
            {
                var op = operation as OPCancelUnpaidSpidOrder;
                var opPrev = GetStepOperation<OPGetUnpaidOrders>();

                if (   opPrev != null
                    && opPrev.Result != null
                    && opPrev.Result.Severity.Equals(SeverityType.NONE)
                    && opPrev.Result.OrdersToDelete != null
                    && opPrev.Result.OrdersToDelete.Any()
                    )
                    op.Parameter.OrdersToDelete = new List<OrderToDelete>(opPrev.Result.OrdersToDelete);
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

        public override WFUpdateSpidServiceFromProviderResponse GetResult()
        {
            var builder = new System.Text.StringBuilder();
            var servicesCanceled = new List<int>();
            var orderCanceled = new List<int>();
            var orderToCancel = new List<int>();
            var severity = SeverityType.NONE;

            #region OPGetLastSpidDataFromProvider

            builder.AppendLine(nameof(OPGetLastSpidDataFromProvider));

            var op1 = GetStepOperation<OPGetLastSpidDataFromProvider>();

            if (op1 == null || op1.Result == null)
            {
                severity = SeverityType.ERROR;
                builder.AppendLine("is null");
            }
            else if (op1.Result.Severity > SeverityType.WARNING)
            {
                builder.AppendLine($"Error: {op1.Result.Message}");
                if (op1.Result.Severity > severity)
                    severity = op1.Result.Severity;
            }
            else
            {                
                builder.AppendLine($"Identity Services to delete: {string.Join(";", op1.Result.IdentityServicesToCancel.Distinct())}");
                builder.AppendLine($"AIDP to update: {string.Join(";", op1.Result.SpidsFromProviderToUpdate.Where(a => a.Identity != null).Select(b => b.Identity.AIDP).Distinct())}");
            }

            #endregion OPGetLastSpidDataFromProvider

            #region OPCreateRequestForUpdateSpidData

            var op2 = GetStepOperation<OPCreateRequestForUpdateSpidData>();

            builder.AppendLine(nameof(OPCreateRequestForUpdateSpidData));

            if (op2 == null || op2.Result == null)
            {
                severity = SeverityType.ERROR;
                builder.AppendLine("is null");
            }
            else if (op2.Result.Severity > SeverityType.WARNING)
            {
                builder.AppendLine($"Error: {op2.Result.Message}");
                if (op2.Result.Severity > severity)
                    severity = op2.Result.Severity;
            }
            else
            {
                builder.AppendLine(string.Format("Services to update: {0}",
                    op2.Result.ToUpdate != null && op2.Result.ToUpdate.Any() 
                    ? string.Join(";", op2.Result.ToUpdate.Where(a => a.ServiceId.HasValue).Select(x => x.ServiceId.Value).Distinct()) 
                    : string.Empty));
                builder.AppendLine(string.Format("Services to delete: {0}",
                    op2.Result.ToDelete != null && op2.Result.ToDelete.Any() 
                    ? string.Join(";", op2.Result.ToDelete.Where(a => a.ServiceId.HasValue).Select(x => x.ServiceId.Value).Distinct())
                    : string.Empty));
            }

            #endregion OPCreateRequestForUpdateSpidData

            #region OPUpdateSpidServiceData

            builder.AppendLine(nameof(OPUpdateSpidServiceData));

            var op3 = GetStepOperation<OPUpdateSpidServiceData>();

            if (op3 == null || op3.Result == null)
            {
                severity = SeverityType.ERROR;
                builder.AppendLine("is null");
            }
            else if (op3.Result.Severity > SeverityType.WARNING)
            {
                builder.AppendLine($"Error: {op3.Result.Message}");
                if (op3.Result.Severity > severity)
                    severity = op3.Result.Severity;
            }
            else if (op3.Result.Response == null || !op3.Result.Response.Any())
                builder.AppendLine("No services to update");
            else
            {
                builder.AppendLine("Services updated: ");
                op3.Result.Response.Select(m => string.Format("{0} : Success: {1} - ErrorMessage: {2}", m.ServiceId, m.Success, m.ErrorMessage))
                    .ToList()
                    .ForEach(h => builder.AppendLine(h));
            }

            #endregion OPUpdateSpidServiceData

            #region OPDeleteDeliverySpidService 

            builder.AppendLine(nameof(OPDeleteDeliverySpidService));
            
            var op4 = GetStepOperation<OPDeleteDeliverySpidService>();

            if (op4 == null || op4.Result == null)
            {
                severity = SeverityType.ERROR;
                builder.AppendLine("is null");
            }
            else if (op4.Result.DeleteDeliveryService == null || !op4.Result.DeleteDeliveryService.Any())
                builder.AppendLine("No services to delete");
            else
            {
                builder.AppendLine("Deleted services: ");
                op4.Result.DeleteDeliveryService.ForEach(item =>
                {
                    builder.AppendLine($"ServiceID: {item.ServiceID} - Success: {item.Success} - Error: {item.Exception}");
                    if(servicesCanceled.Contains(item.ServiceID) && item.Success)
                        servicesCanceled.Add(item.ServiceID);
                });
            }

            #endregion OPDeleteDeliverySpidService 

            #region OPGetUnpaidOrders 

            builder.AppendLine(nameof(OPGetUnpaidOrders));
            
            var op5 = GetStepOperation<OPGetUnpaidOrders>();

            if (op5 == null || op5.Result == null)
            {
                severity = SeverityType.ERROR;
                builder.AppendLine("is null");
            }
            else if (op5.Result.Severity > SeverityType.WARNING)
            {
                builder.AppendLine($"Error : {op5.Result.Message}");
                if (op5.Result.Severity > severity)
                    severity = op5.Result.Severity;
            }
            else if (op5.Result.OrdersToDelete != null && op5.Result.OrdersToDelete.Any())                            
                builder.AppendLine($"Orders to delete: {string.Join(";", op5.Result.OrdersToDelete)}");            
            else
                builder.AppendLine("No unpayed orders found to delete");


            #endregion OPGetUnpaidOrdersFromDeletedServices

            #region OPCancelUnpaidSpidOrder

            builder.AppendLine(nameof(OPCancelUnpaidSpidOrder));

            var op6 = GetStepOperation<OPCancelUnpaidSpidOrder>();

            if (op6 == null || op6.Result == null)
                builder.AppendLine("is null");
            else if (!op6.Result.Any())
                builder.AppendLine("no orders to cancel found");
            else
            {
                if (op6.Result.Count().Equals(1)
                    && !op6.Result.First().Succeeded
                    && !op6.Result.First().OrderId.HasValue
                    )
                    builder.AppendLine(op6.Result.First().ErrorMessage);
                else
                {
                    orderToCancel.AddRange(op6.Result.Where(x => x.Succeeded && x.OrderId.HasValue).Select(k => k.OrderId.Value).ToList());
                    builder.AppendLine($"cancelled orders: {string.Join(" , ", orderToCancel)}");

                    if (op6.Result.Any(x => !x.Succeeded))
                        builder.AppendLine($"failed to cancel orders: {string.Join(" , ", op6.Result.Where(x => !x.Succeeded).Select(x => x.OrderId))}");
                }
            }

            #endregion OPCancelUnpaidSpidOrder

            #region OPSendCancelOrderMail

            builder.AppendLine(nameof(OPSendCancelOrderMail));

            var op7 = GetStepOperation<OPSendCancelOrderMail>();

            if (op7 == null || op7.Result == null)
                builder.AppendLine("is null");
            else if (!op7.Result.Any())
                builder.AppendLine("no orders to send email");
            else
            {
                if (op7.Result.Count().Equals(1)
                    && !op7.Result.First().Succeeded
                    && !op7.Result.First().OrderId.HasValue
                    )
                    builder.AppendLine(op7.Result.First().ErrorMessage);
                else
                {
                    if (op7.Result.Any(x => x.Succeeded))
                        builder.AppendLine($"mail sended for orders: {string.Join(" , ", op7.Result.Where(x => x.Succeeded).Select(x => x.OrderId))}");
                    if (op7.Result.Any(x => !x.Succeeded && x.OrderId.HasValue))
                        builder.AppendLine($"failed to send email for orders: {string.Join(" , ", op7.Result.Where(x => !x.Succeeded).Select(x => x.OrderId))}");
                }
            }

            #endregion OPSendCancelOrderMail

            return new WFUpdateSpidServiceFromProviderResponse()
            {
                OrdersCanceled = new List<int>(orderToCancel),
                ServicesCanceled = new List<int>(servicesCanceled),
                Updates = op3?.Result?.Response,
                Message = builder.ToString(),
                Severity = severity
            };
        }

    }
}
