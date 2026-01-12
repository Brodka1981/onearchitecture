using Aruba.Business.DTO;
using Aruba.Business.ReadModel;
using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.Workflow.ESecurity.ExternalProviders.DocFly;
using Aruba.Workflow.ESecurity.WFOrder;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;

namespace Aruba.Workflow.ESecurity.SubConservation
{
    public class OPDeleteSubConservationExpiredServices : OperationBase<ProcessSubConservationServices, ManageSubConservationServicesResult, NullWorkflowOperationValidator<ProcessSubConservationServices>>
    {
        #region Private ReadOnly

        private const int DefaultDocFlyTimeoutInMs = 2000;
        private readonly TECHNO_PEC_ReadModelInterface _technorailDal;
        private readonly DELIVERY_ReadModelInterface _delivery;
        private readonly DELIVERY_ModelInterface _deliveryFullDal;

        #endregion Private ReadOnly

        #region Prop

        private readonly Dictionary<int, DocFlyProvisioningService> subConsProvisioningService;
        public Dictionary<int, DocFlyProvisioningService> SubConservationProvisioningService
        {
            get
            {
                return subConsProvisioningService;
            }
        }

        #endregion Prop

        public OPDeleteSubConservationExpiredServices(ProcessSubConservationServices parameter) : base(parameter)
        {
            _delivery = new DELIVERY_ReadModelInterface(UserContext);
            _deliveryFullDal = new DELIVERY_ModelInterface(UserContext);
            _technorailDal = new TECHNO_PEC_ReadModelInterface(UserContext);
            subConsProvisioningService = new Dictionary<int, DocFlyProvisioningService>();

            // V2
            string docFlyApiBaseUri = ConfigurationManager.AppSettings["SubConservation.DocFlyApiBaseUri"] ?? "";

            if (!docFlyApiBaseUri.EndsWith("/"))
                docFlyApiBaseUri += "/";

            int docFlyTimeoutInMs;
            if (!int.TryParse(ConfigurationManager.AppSettings["SubConservation.DocFlyTimeoutInMilliseconds"] ?? "", out docFlyTimeoutInMs))
                docFlyTimeoutInMs = DefaultDocFlyTimeoutInMs;
            else
                docFlyTimeoutInMs = int.Parse(ConfigurationManager.AppSettings["SubConservation.DocFlyTimeoutInMilliseconds"]);

            subConsProvisioningService.Add(
                2,
                new DocFlyProvisioningService(2,
                    docFlyApiBaseUri,
                    ConfigurationManager.AppSettings["SubConservation.DocFlyApiUserName"] ?? "",
                    ConfigurationManager.AppSettings["SubConservation.DocFlyApiPassword"] ?? "",
                    docFlyTimeoutInMs)
            );

            // V3
            docFlyApiBaseUri = ConfigurationManager.AppSettings["SubConservation.DocFly3ApiBaseUri"] ?? "";

            if (!docFlyApiBaseUri.EndsWith("/"))
                docFlyApiBaseUri += "/";

            if (!int.TryParse(ConfigurationManager.AppSettings["SubConservation.DocFly3ApiValidity"] ?? "", out docFlyTimeoutInMs))
                docFlyTimeoutInMs = DefaultDocFlyTimeoutInMs;
            else
                docFlyTimeoutInMs = int.Parse(ConfigurationManager.AppSettings["SubConservation.DocFly3ApiValidity"]);

            subConsProvisioningService.Add(
                3,
                new DocFlyProvisioningService(3,
                    docFlyApiBaseUri,
                    ConfigurationManager.AppSettings["SubConservation.DocFly3ApiUserName"] ?? "",
                    ConfigurationManager.AppSettings["SubConservation.DocFly3ApiClientSecret"] ?? "",
                    docFlyTimeoutInMs,
                    ConfigurationManager.AppSettings["SubConservation.DocFly3ApiClientId"] ?? "",
                    ConfigurationManager.AppSettings["SubConservation.DocFly3Provider"] ?? ""
                )
            );
        }

        public override bool CanRetry => true;

        public override bool CanReverse => false;

        public override void Reverse() { }

        public override void Run()
        {
            //Result of workflow operations
            Result = new ManageSubConservationServicesResult();

            List<GetSpidServiceResult> svcs = null;

            try
            {

                //Recupero la lista dei servizi da elaborare
                svcs = _delivery.GetServicesByExpirationDays(
                        (int)Business.DTO.Enums.ClassOfService.SubConservation,
                        Parameter.Days * -1,
                        true
                        ).ToList();

            }
            catch (Exception e)
            {
                throw new Exception($"Error on {nameof(_delivery.GetServicesByExpirationDays)} with Parameters ClassOfServiceID: {(int)Business.DTO.Enums.ClassOfService.SubConservation} Days: -{Parameter.Days} IncludeSuspended: {true} - {e.Message}", e);
            }

            if (svcs != null && svcs.Any())
            {
                DeleteSubConservationService result;
                ManageSubConservationServices op;
                GenericResponse responseFail;
                CustomerSubConservationOrder undispatchedOrder;
                DocFlyResponseResult<GenericResponse> deleteServiceResponse;

                foreach (var s in svcs)
                {
                    result = null;
                    undispatchedOrder = null;
                    op = new ManageSubConservationServices()
                    {
                        OperationType = SubConservationServiceOperationTypes.Delete,
                        ServiceID = s.ServiceID,
                        OrderID = s.OrderID,
                        CustomerID = s.CustomerID,
                        TimeStamp = DateTime.Now,
                        DocFlyResult = new SubConservationDocFlyResult(),
                        DeliveryResult = new SubConservationDeliveryResult(),
                    };
                    responseFail = new GenericResponse()
                    {
                        ErrorType = 0,
                        Error = null,
                        Result = null,
                    };
                    deleteServiceResponse = new DocFlyResponseResult<GenericResponse>();
                    // N.B. = deleteServiceResponse viene usato per verificare se i passaggi sono avvenuti o meno

                    #region Cancel Unpaid Order

                    try
                    {

                        //Per tutti i servizi controllo se c'è un ordine di rinnovo:
                        //- se c'è e non è pagato lo annullo (ordine e servizio)
                        //- se c'è ed è pagato (non è stato ancora evaso) non faccio nulla

                        //Check if there's a renew order
                        //Get all order for SubConservations services
                        var orders = _technorailDal.GetSubConservationOrders(s.ServiceID);

                        if (orders == null || !orders.Any())
                            throw new Exception(string.Format("There aren't orders for ServiceID {0}", s.ServiceID));

                        //Filter by serviceID and not the same order
                        orders = orders.Where(y => !y.FlagEvaso).ToList();

                        if (s.OrderID.HasValue)
                            orders = orders.Where(x => !x.IdOrdine.Equals(s.OrderID.Value)).ToList();

                        if (orders.Count(x => x.IdTipoPagamenti.HasValue) > 1)
                            throw new Exception(string.Format("There are more than one unpaid order for service id {0} : {1}", s.ServiceID, string.Join(", ", orders.Select(x => x.IdOrdine).ToArray())));

                        undispatchedOrder = orders.FirstOrDefault();

                        if (undispatchedOrder != null)
                        {
                            // if service has a paid but undispatched order. throw error
                            if (undispatchedOrder.IdPagamento.HasValue)
                                throw new Exception($"0 - There's an undispatched paid order ({undispatchedOrder.IdOrdine}) for serviceid {s.ServiceID:d}");

                            result = new DeleteSubConservationService()
                            {
                                Success = true,
                                OrderID = undispatchedOrder.IdOrdine,
                                CustomerID = undispatchedOrder.IdAnagrafica,
                                ServiceID = undispatchedOrder.ServiceId.GetValueOrDefault()
                            };

                            try
                            {

                                var cancelOrder = new OPCancelUnpaidOrder(new CustAreaOderRequest());
                                cancelOrder.Parameter.IDOrders = new List<int>() {
                                        undispatchedOrder.IdOrdine
                                };
                                cancelOrder.Scheduled = true;
                                cancelOrder.Run();

                                var failedResult = cancelOrder.Result.FirstOrDefault(r => !r.Succeeded);
                                if (failedResult != null)
                                {
                                    //Errore
                                    result.Success = false;
                                    result.Exception = failedResult.ErrorMessage;
                                }
                            }
                            catch (Exception ex)
                            {
                                result.Success = false;
                                result.Exception = ex.Message;
                            }

                        }

                        //salvo il risultato dell'eventuale cancellazione ordine 
                        op.DeletedUnpayedRenewOrder = result;

                    }
                    catch (Exception ex)
                    {
                        op.DocFlyResult.ErrorMessage = $"0 - Error on cancel unpaid order for SubConservation with ServiceID {s.ServiceID:d} {ex.Message}";
                        Result.Results.Add(op);
                        continue;
                    }

                    #endregion Cancel Unpaid Order

                    #region Change Service Status                  

                    try
                    {
                        //Find docfly username
                        var subConsData = _delivery.GetSubConservationService(s.ServiceID);

                        if (subConsData == null || string.IsNullOrEmpty(subConsData.UserName))
                        {
                            deleteServiceResponse.Success = false;
                            deleteServiceResponse.Data = new GenericResponse()
                            {
                                Error = $"SubConservation service detail not found for ServiceID {s.ServiceID:d}, Username: '{subConsData?.UserName}'",
                                ErrorType = default(int)
                            };
                        }
                        else
                        {
                            try
                            {
                                //cancello i servizi su docfly

                                var getMigrationStatus = new DocFly.OPGetMigrationStatus(new UsernameRequest()
                                {
                                    Username = subConsData.UserName,
                                });

                                getMigrationStatus.Run();

                                var OPGetMigrationStatusResult = getMigrationStatus.Result;

                                int docFlyVersion = OPGetMigrationStatusResult.GetDocFlyVersionFromMigrationStatus();
                                var service = SubConservationProvisioningService[docFlyVersion];

                                try
                                {
                                    using (var docFlySession = service.SignIn())
                                    {
                                        deleteServiceResponse = docFlySession.SetStatus(new StatusRequest()
                                        {
                                            Username = subConsData.UserName,
                                            Status = Business.DTO.Enums.ServiceStatus.Deleted
                                        });
                                    }
                                }
                                catch (Exception ex)
                                {
                                    deleteServiceResponse.Success = false;
                                    deleteServiceResponse.Data = new GenericResponse()
                                    {
                                        Error = "{0}\n{1}".FormatEx(ex.Message ?? "No error information available", ex.StackTrace ?? "No stack trace available"),
                                        ErrorType = default(int)
                                    };
                                }
                            }
                            catch (Exception ex)
                            {
                                deleteServiceResponse.Success = false;
                                deleteServiceResponse.Data = new GenericResponse()
                                {
                                    Error = $"Error calling SetServiceStatus for ServiceID {s.ServiceID:d}, Error: {ex.Message}",
                                    ErrorType = default(int)
                                };
                            }
                        }

                        if (!deleteServiceResponse.Success)
                            op.DocFlyResult.ErrorMessage = $"{deleteServiceResponse.Data?.ErrorType:d} - {deleteServiceResponse.Data?.Error}";
                        else
                        {
                            op.DocFlyResult.Success = true;
                            try
                            {
                                //imposto lo stato Cancellato su ArubaDelivery (se è riuscito l'aggiornamento su docfly)
                                op.DeliveryResult = new SubConservationDeliveryResult()
                                {
                                    Success = _deliveryFullDal.ChangeServiceStatus(s.ServiceID, Business.DTO.Enums.ServiceStatus.Deleted)
                                };
                            }
                            catch (Exception ex)
                            {
                                var errMsg = "Error changing Delivery ServiceStatus. {0}\n{1}".FormatEx(ex.Message ?? "No error information available", ex.StackTrace ?? "No stack trace available");
                                op.DeliveryResult.Error = errMsg;
                                op.DeliveryResult.Success = false;
                            }
                        }
                    }
                    catch (Exception)
                    {
                        responseFail.Error = $"Error on 'GetSubConservationService' for SubConservation with ServiceID {s.ServiceID:d}";
                        deleteServiceResponse.Success = false;
                        deleteServiceResponse.Data = responseFail;
                    }

                    #endregion  Change Service Status

                    Result.Results.Add(op);
                }
            }
        }

    }
}
