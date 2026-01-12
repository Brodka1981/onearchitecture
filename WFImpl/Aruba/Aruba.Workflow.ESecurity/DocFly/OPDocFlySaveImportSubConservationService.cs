using Aruba.Business.DTO.Enums;
using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTO = Aruba.Business.DTO.ESecurity;
using DTO_BASE = Aruba.Business.DTO;

namespace Aruba.Workflow.ESecurity.DocFly
{
    public class OPDocFlySaveImportSubConservationService : OperationBase<DTO.SaveDocFlyImportSubConservationServiceRequest, DTO.SaveDocFlyImportSubConservationServiceResponse, NullWorkflowOperationValidator<DTO.SaveDocFlyImportSubConservationServiceRequest>>
    {
        DELIVERY_ModelInterface _deliveryModelInterface;

        public override bool CanRetry
        {
            get
            {
                return true;
            }
        }

        public override bool CanReverse
        {
            get
            {
                return true;
            }
        }

        public OPDocFlySaveImportSubConservationService(DTO.SaveDocFlyImportSubConservationServiceRequest parameter, DELIVERY_ModelInterface deliveryModelInterface) : base (parameter)
        {
            _deliveryModelInterface = deliveryModelInterface;
        }

        public override void Reverse()
        {
            _deliveryModelInterface.RollbackTransaction();
        }

        public override void Run()
        {
            int serviceLinkId;
            int errorCode;
            string errorMessage;
            DELIVERY_ReadModelInterface deliveryReadOnly = new DELIVERY_ReadModelInterface(UserContext);
            var conservationService = deliveryReadOnly.GetConservationServicesDocFlyImportUser(Parameter.UsernameDocFly);
            if (conservationService == null)
            {
                throw new WorkflowOperationException(
                      MessageCodesESecurity.ERR_SUBCONS_USER_NOT_EXIST,
                      "Impossibile trovare un utente abilitato con username: " + Parameter.UsernameDocFly);
            }

            if (!conservationService.ServiceId.HasValue)
            {
                Parameter.ClassOfService = ClassOfService.SubConservation;
                Parameter.ProvisioningType = ProvisioningType.SubConservation;
                Parameter.Quantity = 1;                
                Parameter.CompanyID = UserContext.CompanyID;
                Parameter.CustomerID = UserContext.IDAnagraficaTechnorail.HasValue ? UserContext.IDAnagraficaTechnorail.Value : 0;
                if (UserContext.IDLoginTechnorail.HasValue)
                    Parameter.LoginID = UserContext.IDLoginTechnorail.Value;
                Parameter.Login = UserContext.UserName;
                if (conservationService.ExpireDate.HasValue)
                    Parameter.ExpireOnUtc = conservationService.ExpireDate.Value;

                serviceLinkId = _deliveryModelInterface.CreateService(Parameter);

                _deliveryModelInterface.CreateSubConservationService(new DTO_BASE.SubConservationService()
                {                    
                    NArchives = Parameter.NArchives,
                    NClasses = Parameter.NClasses,
                    NGBStorage = Parameter.NGBStorage,
                    NUsers = Parameter.NUsers,
                    ServiceId = serviceLinkId,
                    UserName = Parameter.UsernameDocFly,
                    PECAddress = Parameter.Pec                    
                });               

                if (!_deliveryModelInterface.UpdateSubConservationServicesDocFlyImportServiceId(Parameter.UsernameDocFly, serviceLinkId, out errorCode,
                    out errorMessage))
                {
                    var errMsg = string.Format("Cannot update SubConservationServicesDocFlyImport provisioning data for Service {0}: {1} ({2})",
                       serviceLinkId,
                       errorMessage,
                       errorCode);
                    Trace.TraceError(errMsg);

                    throw new WorkflowOperationException(
                        MessageCodesESecurity.ERR_SUBCONS_PROVISIONING_FAILED_DELIVERY_CANNOT_UPDATE_DATA,
                        errMsg);
                }
            }
            else
            {                
                serviceLinkId = conservationService.ServiceId.Value;
                if (!_deliveryModelInterface.UpdateServiceLogin(serviceLinkId, UserContext.IDLoginTechnorail, UserContext.UserName, out errorCode, out errorMessage))
                {
                    var errMsg = string.Format("Cannot update Login data for Service {0}: {1} ({2})",
                     serviceLinkId,
                     errorMessage,
                     errorCode);
                    Trace.TraceError(errMsg);

                    throw new WorkflowOperationException(
                        MessageCodesESecurity.ERR_SUBCONS_PROVISIONING_FAILED_DELIVERY_CANNOT_UPDATE_DATA,
                        errMsg);
                }
            }
            

            Result = new Business.DTO.ESecurity.SaveDocFlyImportSubConservationServiceResponse()
            {
                ServiceId = serviceLinkId
            };        

        }
    }
}
