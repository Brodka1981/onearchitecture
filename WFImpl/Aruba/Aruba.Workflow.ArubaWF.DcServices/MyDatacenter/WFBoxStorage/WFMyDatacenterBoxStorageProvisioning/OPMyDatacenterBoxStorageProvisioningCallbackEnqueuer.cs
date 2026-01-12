using Aruba.Business.DTO;
using Aruba.Business.DTO.Enums;
using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.ArubaWF.DcServices.Common;
using System;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.ArubaWF.DcServices.MyDatacenter
{
    class OPMyDatacenterBoxStorageProvisioningCallbackEnqueuer : OperationBase<DTO.MyDatacenterBoxStorageProvisioningCallbackEnqueuerParameter, ReadModel.MyDatacenterBoxStorageProvisioningCallbackEnqueuerResult, NullWorkflowOperationValidator<DTO.MyDatacenterBoxStorageProvisioningCallbackEnqueuerParameter>>
    {
        public OPMyDatacenterBoxStorageProvisioningCallbackEnqueuer(MyDatacenterBoxStorageProvisioningCallbackEnqueuerParameter parameter) : base(parameter)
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

                int serviceId = 0;
                int? itemId = null;
                int? originalRequestId = null;
                string errorMessage = null;
                DateTime? boxStorageCurrentExpiryDate = null;

                try {

                    //Classidra Request Validation
                    //----------------------------

                    switch (Parameter.ProvisioningType) {
                        case DedicatedServerBoxStorageProvisioningType.FirstOrderFulfillment:
                        case DedicatedServerBoxStorageProvisioningType.RenewOrderFulfillment:
                        case DedicatedServerBoxStorageProvisioningType.UpgradeOrderFulfillment:
                        case DedicatedServerBoxStorageProvisioningType.RenewUpgradeOrderFulfillment:

                            //extract classidra fulfillment request dto
                            var classidraFulFillmentRequest = Parameter.CallbackRequestDto as BoxStorageClassidraCBOrderFulfillmentBase;
                            if(classidraFulFillmentRequest == null) {
                                throw new Exception($"Invalid order fulfillment request Dto: {JsonSerializer.ObjectToString(Parameter.CallbackRequestDto)}");
                            }

                            //retrieve original provisioning request id
                            int reqId;
                            if (!int.TryParse(classidraFulFillmentRequest.RequestId, out reqId)) {
                                throw new Exception($"Invalid Provisioning RequestId from Classidra: {classidraFulFillmentRequest.RequestId}");
                            }
                            originalRequestId = reqId;

                            //check box storage operation status returned by classidra 
                            if (!Parameter.CallbackRequestDto.Success) {

                                //if errors log them onto original request record and exit
                                errorMessage = $"{Parameter.CallbackRequestDto.ErrorCode} - {Parameter.CallbackRequestDto.ErrorMessage}";
                                technoServModelInterface.SetMyDatacenterBoxStorageProvisioningRequest(originalRequestId.Value, $"Classidra has returned an error: {errorMessage}");

                                break;
                            }

                            //Retrieve original request details (1st step)
                            var originalProvisioningRequest = technoServReadModelInterface.GetMyDatacenterBoxStorageProvisioningRequest(originalRequestId.Value);
                            if (originalProvisioningRequest == null) {
                                throw new Exception($"Not Found Provisioning Request. RequestId: {originalRequestId.Value}");
                            }

                            //set service id
                            itemId = originalProvisioningRequest.ItemId;
                            serviceId = originalProvisioningRequest.ServiceId;
                            boxStorageCurrentExpiryDate = originalProvisioningRequest.BoxStorageCurrentExpiryDate;

                            break;

                        case DedicatedServerBoxStorageProvisioningType.ExpiredServiceSuspended:
                        case DedicatedServerBoxStorageProvisioningType.ExpiredServiceDeleted:

                            //set service id from Classidra ServiceCode and validate
                            if (Parameter.CallbackRequestDto.Success && string.IsNullOrWhiteSpace(Parameter.CallbackRequestDto.ServiceCode)) {
                                throw new Exception($"Invalid ServiceCode from Classidra: {Parameter.CallbackRequestDto.ServiceCode}");
                            }

                            var serviceDetail = technoServReadModelInterface.GetDedicatedServerBoxStorageIdByName(Parameter.CallbackRequestDto.ServiceCode);
                            if (serviceDetail == null)
                            {
                                throw new Exception($"Box Storage Not Found. ServiceCode: {Parameter.CallbackRequestDto.ServiceCode}");
                            }

                            serviceId = serviceDetail.Value;

                            break;

                        default:
                            throw new Exception($"Invalid Provisioning type or not valid for callback handling: {Parameter.ProvisioningType}");
                    }

                    //check box storage operation status returned by classidra 
                    if (!Parameter.CallbackRequestDto.Success) {

                        Result = new ReadModel.MyDatacenterBoxStorageProvisioningCallbackEnqueuerResult {
                            ClassidraKey = Parameter.CallbackRequestDto.ClassidraKey,
                            ClassidraServiceCode = Parameter.CallbackRequestDto.ServiceCode,
                            RequestId = originalRequestId?.ToString(),
                            ProcessAction = $"{Parameter.ProvisioningType} request not enqueued due to errors returned by Classidra: {errorMessage}",
                            Success = true
                        };

                        return;
                    }


                    //New Callback Provisioning Request Enqueuing
                    //-------------------------------------------

                    //retrieve json from object
                    var callbackReqJson = JsonSerializer.ObjectToString(Parameter.CallbackRequestDto);

                    //Enqueue a provisioning request to upgrade switch
                    technoServModelInterface.EnqueueMyDatacenterBoxStorageProvisioningRequest(serviceId, itemId, Parameter.ProvisioningType, callbackReqJson, originalRequestId, boxStorageCurrentExpiryDate: boxStorageCurrentExpiryDate);

                    Result = new ReadModel.MyDatacenterBoxStorageProvisioningCallbackEnqueuerResult {
                        ClassidraKey         = Parameter.CallbackRequestDto.ClassidraKey,
                        ClassidraServiceCode = Parameter.CallbackRequestDto.ServiceCode,
                        RequestId            = originalRequestId?.ToString(),
                        ProcessAction        = $"{Parameter.ProvisioningType} request enqueued",
                        Success = true
                    };
                }
                catch (Exception ex) {

                    Result = new ReadModel.MyDatacenterBoxStorageProvisioningCallbackEnqueuerResult{
                        ClassidraKey = Parameter.CallbackRequestDto?.ClassidraKey,
                        ClassidraServiceCode = Parameter.CallbackRequestDto?.ServiceCode,
                        RequestId = originalRequestId?.ToString(),
                        Success = false,
                        Error = $"{WFUtils.GetAllExcMessage(ex)}\n\nError with stacktrace:\n{ex}"
                    };

                    throw ex;
                }
            }
            catch (WorkflowOperationException wex) {
                throw wex;
            }
            catch (Exception ex) {
                throw new WorkflowOperationException(MessageCodesMyDatacenter.ERR_MYDC_BOXSTORAGE_PROVISIONING_CALLBACK_ENQUEUER.AddPar(ex.Message), ex);
            }
        }
    }
}