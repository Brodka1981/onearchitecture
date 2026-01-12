using Aruba.Business.DTO;
using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.ArubaWF.DcServices.Common;
using System;
using System.Linq;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.ArubaWF.DcServices.MyDatacenter
{
    class OPMyDatacenterBoxStorageStartExpiredServiceDeletion : OperationBase<DTO.MyDatacenterBoxStorageStartExpiredServiceDeletionParameter, ReadModel.MyDatacenterBoxStorageStartExpiredServiceDeletionResult, NullWorkflowOperationValidator<DTO.MyDatacenterBoxStorageStartExpiredServiceDeletionParameter>>
    {
        public OPMyDatacenterBoxStorageStartExpiredServiceDeletion(MyDatacenterBoxStorageStartExpiredServiceDeletionParameter parameter) : base(parameter)
        {
        }

        public override bool CanReverse {
            get {
                return true;
            }
        }

        public override bool CanRetry {
            get {
                return true;
            }
        }

        public override void Reverse()
        {
            
        }

        public override void Run()
        {
            try {

                var technoServModelInterface = new TECHNO_SERV_ModelInterface(UserContext);
                var technoServReadModelInterface = new TECHNO_SERV_ReadModelInterface(UserContext);
                var technoCommReadModelInterface = new TECHNO_COMM_ReadModelInterface(UserContext);

                try {

                    //Request Validation
                    //------------------
                    if (string.IsNullOrEmpty(Parameter.ServiceCode)) {
                        throw new Exception($"Invalid ServiceCode: {Parameter.ServiceCode}");
                    }

                    //Retrieve original request details (1st step)
                    var service = technoServReadModelInterface.GetDedicatedServerBoxStorageDetailsByName(Parameter.ServiceCode, true);
                    if(service == null) {
                        throw new WorkflowOperationException(MessageCodesMyDatacenter.ERR_MYDC_SERVICE_INACTIVE.AddPar(Parameter.ServiceCode, ReadModel.Enums.MyDatacenterModuleType.BoxStorage));
                    }

                    //check service expiration status
                    if(!service.ExpiringDate.HasValue || service.ExpiringDate.Value.Date > DateTime.Now.Date) {
                        throw new Exception("the service is not expired.");
                    }

                    //check if exist a pending renewal order to be fulfilled
                    if (technoCommReadModelInterface.GetPaidOrdersItemsByIdCollegamento(service.Id, "ServerDedicatiBoxStorage")
                        .Any( item => (!item.EvadedFlag.HasValue || !item.EvadedFlag.Value) && item.Renew == 1) ) {
                        throw new Exception("there is a valid renewal order to be provisioned and fulfilled.");
                    }

                    //deactivates the service
                    technoServModelInterface.DeactivateServerDedicatiBoxStorage(service.Id);

                    Result = new ReadModel.MyDatacenterBoxStorageStartExpiredServiceDeletionResult {
                        ClassidraKey         = Parameter.ClassidraKey,
                        ClassidraServiceCode = Parameter.ServiceCode,
                        ProcessAction        = "Expired service deletion process succesfully started",
                        Success = true
                    };
                }
                catch (Exception ex) {

                    Result = new ReadModel.MyDatacenterBoxStorageStartExpiredServiceDeletionResult {
                        ClassidraKey = Parameter.ClassidraKey,
                        ClassidraServiceCode = Parameter.ServiceCode,
                        Success = false,
                        Error = $"Cannot start deletion process: {WFUtils.GetAllExcMessage(ex)}\n\nError with stacktrace:\n{ex}"
                    };

                    throw ex;
                }
            }
            catch (WorkflowOperationException wex) {
                throw wex;
            }
            catch (Exception ex) {
                throw new WorkflowOperationException(MessageCodesMyDatacenter.ERR_MYDC_BOXSTORAGE_DEPROVISIONING, ex);
            }
        }
    }
}