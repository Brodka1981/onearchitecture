using System;
using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;
using Aruba.Workflow.ESecurity.ExternalProviders.DocFly;
using Aruba.MessageBrokerSystem.Entities;
using System.Diagnostics;
using System.Configuration;

namespace Aruba.Workflow.ESecurity.SubConservation
{
    public class OPSuspendSubConservationExpiredServices : OperationBase<DTO.ProcessSubConservationServices, ReadModel.ManageSubConservationServicesResult, NullWorkflowOperationValidator<DTO.ProcessSubConservationServices>>
    {
        private DELIVERY_ReadModelInterface _delivery;
        private DELIVERY_ModelInterface _deliveryFullDal;

        #region private

        private readonly Dictionary<int, DocFlyProvisioningService> subConsProvisioningService;

        #endregion

        #region prop
        public Dictionary<int, DocFlyProvisioningService> SubConservationProvisioningService
        {
            get
            {
                return subConsProvisioningService;
            }
        }
        #endregion

        public OPSuspendSubConservationExpiredServices(DTO.ProcessSubConservationServices parameter) : base(parameter)
        {
            _delivery = new DELIVERY_ReadModelInterface(UserContext);
            _deliveryFullDal = new DELIVERY_ModelInterface(UserContext);
            subConsProvisioningService = new Dictionary<int, DocFlyProvisioningService>();

            // V2
            string docFlyApiBaseUri = ConfigurationManager.AppSettings["SubConservation.DocFlyApiBaseUri"] ?? "";
            if (!docFlyApiBaseUri.EndsWith("/")) docFlyApiBaseUri += "/";
            int docFlyTimeoutInMs;
            if (!int.TryParse(ConfigurationManager.AppSettings["SubConservation.DocFlyTimeoutInMilliseconds"] ?? "", out docFlyTimeoutInMs)) docFlyTimeoutInMs = 2000;
            subConsProvisioningService.Add(2, new DocFlyProvisioningService(2,
                docFlyApiBaseUri,
                ConfigurationManager.AppSettings["SubConservation.DocFlyApiUserName"] ?? "",
                ConfigurationManager.AppSettings["SubConservation.DocFlyApiPassword"] ?? "",
                docFlyTimeoutInMs));

            // V3
            docFlyApiBaseUri = ConfigurationManager.AppSettings["SubConservation.DocFly3ApiBaseUri"] ?? "";
            if (!docFlyApiBaseUri.EndsWith("/")) docFlyApiBaseUri += "/";
            if (!int.TryParse(ConfigurationManager.AppSettings["SubConservation.DocFly3ApiValidity"] ?? "", out docFlyTimeoutInMs)) docFlyTimeoutInMs = 2000;

            subConsProvisioningService.Add(3, new DocFlyProvisioningService(3,
                docFlyApiBaseUri,
                ConfigurationManager.AppSettings["SubConservation.DocFly3ApiUserName"] ?? "",
                ConfigurationManager.AppSettings["SubConservation.DocFly3ApiClientSecret"] ?? "",
                docFlyTimeoutInMs,
                ConfigurationManager.AppSettings["SubConservation.DocFly3ApiClientId"] ?? "",
                ConfigurationManager.AppSettings["SubConservation.DocFly3Provider"] ?? ""
                ));
        }

        public override bool CanRetry
        { get { return true; } }

        public override bool CanReverse
        { get { return true; } }

        public override void Reverse()
        {
            throw new NotImplementedException();
            //TODO: chiudure le transazioni
        }

        public override void Run()
        {
            ReadModel.ManageSubConservationServicesResult result = new Business.ReadModel.ManageSubConservationServicesResult();

            //Get the list of services to manage
            var svcs = _delivery.GetServicesByExpirationDays((int)DTO.Enums.ClassOfService.SubConservation, Parameter.Days * -1, false).ToList();

            if ((svcs != null) && (svcs.Any()))
            {
                foreach (var s in svcs)
                {
                    ReadModel.ManageSubConservationServices opResult = new ReadModel.ManageSubConservationServices() {
                        OperationType = ReadModel.SubConservationServiceOperationTypes.Suspend,
                        ServiceID = s.ServiceID,
                        OrderID = s.OrderID,
                        CustomerID = s.CustomerID,                        
                    };

                    //Find the docfly username
                    var SubConsData = _delivery.GetSubConservationService(s.ServiceID, false);

                    DTO.DocFlyResponseResult<DTO.GenericResponse> serviceStatusResponse = null;
                    if ((SubConsData == null) || (String.IsNullOrWhiteSpace(SubConsData.UserName)))
                    {
                        serviceStatusResponse = new Business.DTO.DocFlyResponseResult<Business.DTO.GenericResponse>()
                        {
                            Success = false,
                            Data = new DTO.GenericResponse()
                            {
                                ErrorType = 0,
                                Error = String.Format("SubConservation service details not found for ServiceID:{0:d}, Username: {1}", s.ServiceID, SubConsData?.UserName)
                            }
                        };
                    }
                    else
                    {                        
                        try
                        {   //Suspend services onf DocFly provisioning
                            serviceStatusResponse = SetServiceStatus(DTO.Enums.ServiceStatus.Suspended, SubConsData.UserName);
                        }
                        catch (Exception ex)
                        {
                            serviceStatusResponse = new Business.DTO.DocFlyResponseResult<Business.DTO.GenericResponse>()
                            {
                                Success = false,
                                Data = new DTO.GenericResponse()
                                {
                                    ErrorType = 0,
                                    Error = String.Format("Error calling SetServiceStatus for ServiceID:{0:d}, Error: {1}", s.ServiceID, ex.Message)
                                }
                            };
                        }
                    }
                    
                    if (!serviceStatusResponse.Success)
                    {
                        opResult.DocFlyResult = new Business.ReadModel.SubConservationDocFlyResult() {
                            Success = false,
                            ErrorMessage = String.Format("{0:d} - {1}", serviceStatusResponse.Data?.ErrorType, serviceStatusResponse.Data?.Error)
                        };
                    }
                    else
                    {
                        //Save successfull resutl for DocFly provisioning
                        opResult.DocFlyResult = new Business.ReadModel.SubConservationDocFlyResult() { Success = true };

                        try
                        {
                            //Setting suspended state on ArubaDelivery (only if docfly provisioning status change was successfull)
                            bool suspRes = SuspendDeliveryService(s.ServiceID);
                            opResult.DeliveryResult = new Business.ReadModel.SubConservationDeliveryResult() { Success = suspRes };
                        }
                        catch (Exception ex)
                        {
                            opResult.DeliveryResult = new Business.ReadModel.SubConservationDeliveryResult()
                            {
                                Success = false,
                                Error = ex.Message
                            };
                        }
                    }

                    result.Results.Add(opResult);
                }                
            }

            Result = result;
        }

        private DTO.DocFlyResponseResult<DTO.GenericResponse> SetServiceStatus(DTO.Enums.ServiceStatus serviceStatus, string username)
        {
            DTO.DocFlyResponseResult<DTO.GenericResponse> response;
            int docFlyVersion = GetMigrationStatus(username).GetDocFlyVersionFromMigrationStatus();
            DocFlyProvisioningService service = SubConservationProvisioningService[docFlyVersion];

            try
            {
                using (var docFlySession = service.SignIn())
                {
                    response = docFlySession.SetStatus(new DTO.StatusRequest()
                    {
                        Username = username,
                        Status = serviceStatus
                    });

                    return response;
                }
            }
            catch (Exception ex)
            {
                var errMsg = "{0}\n{1}".FormatEx(ex.Message ?? "No error information available", ex.StackTrace ?? "No stack trace available");
                Trace.WriteLine(errMsg);

                response = new DTO.DocFlyResponseResult<DTO.GenericResponse>
                {
                    Success = false,
                    Data = new Business.DTO.GenericResponse() { ErrorType = 0, Error = errMsg }
                };
            }

            return response;
        }

        private DTO.MigrationStatusResponse GetMigrationStatus(string username)
        {
            DocFly.OPGetMigrationStatus getMigrationStatus = new DocFly.OPGetMigrationStatus(new DTO.UsernameRequest()
            {
                Username = username,
            });

            getMigrationStatus.Run();

            return getMigrationStatus.Result;
        }

        private bool SuspendDeliveryService(int serviceID)
        {
            var serviceStatus = DTO.Enums.ServiceStatus.Suspended;
            try
            {
                return _deliveryFullDal.ChangeServiceStatus(serviceID, serviceStatus);
            }
            catch (Exception ex)
            {
                var errMsg = "Error changing Delivery ServiceStatus. {0}\n{1}".FormatEx(ex.Message ?? "No error information available", ex.StackTrace ?? "No stack trace available");
                Trace.WriteLine(errMsg);

                throw new Exception(errMsg, ex);
            }              
        }
    }
   
}
