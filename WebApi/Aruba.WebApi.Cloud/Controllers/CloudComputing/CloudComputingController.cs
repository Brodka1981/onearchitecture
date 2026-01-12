using Aruba.Business.DTO.Enums;
using Aruba.Interfaces.Common;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.WebApi.Cloud.Controllers.Coupons;
using Aruba.WebApi.Cloud.Controllers.Coupons.Helpers;
using Aruba.WebApi.Cloud.Controllers.Order;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using Aruba.Workflow.WebApi.Entities;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.Http;
using DTO = Aruba.Business.DTO;
using NTF = Aruba.WebApi.Client.Notifications;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.WebApi.Cloud.Controllers.CloudComputing
{
    public class CloudComputingController : ApiControllerBase
    {
        [HttpPost]
        public ApiResponse<ReadModel.SetBloccoFatturazioneResponse> SetBloccoFatturazione(
            DTO.SetBloccoFatturazioneRequest request)
        {
            return ExecuteAndCatch(() => {
                return ExecuteWorkflow<DTO.SetBloccoFatturazioneRequest,
                    ReadModel.SetBloccoFatturazioneResponse>(request);
            });
        }

        public ApiResponse<bool?> GetBloccoFatturazione(int userId)
        {
            return ExecuteAndCatch(() => {
                var readModelInterface = new TECHNO_CLOUD_ReadModelInterface(this.UserContext);
                var blocco = readModelInterface.GetBloccoFatturazione(userId, null);
                return new ApiResponse<bool?>()
                {
                    Success = true,
                    Body = blocco
                };
            });
        }

        public ApiResponse<PaginatedResult<ReadModel.UtenteFatturazioneBloccata>> GetUtentiFatturazioneBloccata(int pageSize, int pageNum,
            string sortBy = "UserID", string sortMode = "ASC")
        {
            return ExecuteAndCatch(() => {
                new GetUtentiFatturazioneBloccataValidator(pageNum, pageSize, sortBy, sortMode).Validate();

                var readModelInterface = new TECHNO_CLOUD_ReadModelInterface(this.UserContext);
                var items = readModelInterface.GetUtentiFatturazioneBloccata(pageNum, pageSize, sortBy, sortMode);
                return new ApiResponse<PaginatedResult<ReadModel.UtenteFatturazioneBloccata>>()
                {
                    Success = true,
                    Body = items
                };
            });
        }

        [Obsolete("Use CloudExistsV2 instead")]
        public ApiResponse<bool> CloudExists(string username)
        {
            return ExecuteAndCatch(() => {
                var exists = false;

                var cloudUserNameRegex = new Regex(@"^([a-zA-Z]+)-(?<UserId>\d{4,})$");
                var match = cloudUserNameRegex.Match(username);
                if (match.Success)
                {
                    var userIdString = match.Groups["UserId"].Value;
                    var realUserId = Int32.Parse(userIdString) - 1000;
                    var readModelInterface = new TECHNO_CLOUD_ReadModelInterface(this.UserContext);
                    var cloudComputingRecord = readModelInterface.GetCloudComputingByUserID(realUserId);
                    exists = (cloudComputingRecord != null);
                }

                return new ApiResponse<bool>
                {
                    Success = true,
                    Body = exists
                };
            });
        }
        public ApiResponse<ReadModel.CloudExistsResult> CloudExistsV2(string username)
        {
            return ExecuteAndCatch(() => {
                var result = new ReadModel.CloudExistsResult();
                var readModelInterface = new TECHNO_CLOUD_ReadModelInterface(this.UserContext);

                ReadModel.CloudComputing cc = readModelInterface.GetClodComputingByUserName(username);

                if (result.flagExist = (cc != null))
                {
                    if (readModelInterface.GetCloudUserOtpInfo(cc.UserID.Value)?.OTPActive == true)
                    {
                        result.userHasOTP = true;
                        result.otpUser = username + "_01";
                    }
                }

                return new ApiResponse<ReadModel.CloudExistsResult>
                {
                    Success = true,
                    Body = result
                };
            });
        }

        [HttpGet]
        public ApiResponse<bool> CloudExistsByCF(string CF)
        {
            ApiResponse<bool> response = new ApiResponse<bool>()
            {
                Success = true,
                Body = false
            };

            try
            {
                var readModelInterface = new TECHNO_CLOUD_ReadModelInterface(this.UserContext);

                var cloudComputingList = readModelInterface.GetCloudComputingByCF(CF);

                if (cloudComputingList.Any() && ValidatorHelpers.userHasActiveService(cloudComputingList))
                {
                    response.Body = true;
                }
            }
            catch (Exception ex)
            {
                response = new ApiResponse<bool>(MessageCodesCloud.ERR_CLOUD_GET_LOGIN_BY_CF_FAILED.AddPar(CF))
                {
                    ExceptionMessage = ex.ToString()
                };
            }
            return response;
        }

        [HttpGet]
        public ApiResponse<bool> CloudExistsLogged()
        {
            ApiResponse<bool> response = new ApiResponse<bool>()
            {
                Success = true,
                Body = false
            };

            try
            {
                var technoCloudReadModel = new TECHNO_CLOUD_ReadModelInterface(UserContext);
                var cloudComputingList = technoCloudReadModel.GetCloudComputingByIdLogin(UserContext.IDLoginTechnorail.Value);

                if (cloudComputingList.Any() && ValidatorHelpers.userHasActiveService(cloudComputingList))
                {
                    response.Body = true;
                }
            }
            catch (Exception ex)
            {
                response = new ApiResponse<bool>(MessageCodesCloud.ERR_CLOUD_EXIST_LOGGED)
                {
                    ExceptionMessage = ex.ToString()
                };
            }
            return response;
        }

        public ApiResponse<ReadModel.CloudComputing> GetCloudComputingByServiceID(int cloudComputingID)
        {
            ApiResponse<ReadModel.CloudComputing> response = new ApiResponse<ReadModel.CloudComputing>();

            try
            {
                var readModelInterface = new TECHNO_CLOUD_ReadModelInterface(this.UserContext);

                response.Body = readModelInterface.GetCloudComputingByServiceID(cloudComputingID);

                response.Success = true;
            }
            catch (Exception ex)
            {
                response = new ApiResponse<ReadModel.CloudComputing>(MessageCodesCloud.ERR_CLOUD_GET_CLOUDCOMPUTING_BY_SERVICE_ID_FAILED.AddPar(cloudComputingID))
                {
                    ExceptionMessage = ex.ToString()
                };
            }

            return response;
        }

        public ApiResponse<ReadModel.DeactivateCloudServiceDetails> DeactivateCloudService([FromBody] DTO.DeactivateCloudServiceRequest deactivationRequest)
        {
            ApiResponse<ReadModel.DeactivateCloudServiceDetails> response = new ApiResponse<ReadModel.DeactivateCloudServiceDetails>();

            try
            {
                var validator = new DeactivateCloudServiceValidator(this);
                validator.Validate(deactivationRequest);

                response = ExecuteWorkflow<DTO.DeactivateCloudServiceRequest, ReadModel.DeactivateCloudServiceDetails>(deactivationRequest);
                response.Success = true;
            }
            catch (WorkflowOperationException woex)
            {
                response = new ApiResponse<ReadModel.DeactivateCloudServiceDetails>(woex.MessageCode);
            }
            catch (Exception e)
            {
                response = new ApiResponse<ReadModel.DeactivateCloudServiceDetails>(MessageCodesCloud.ERR_CLOUD_DEACTIVATE_SERVICE_GENERIC)
                {
                    ExceptionMessage = e.Message
                };
            }

            return response;
        }

        [HttpPost]
        public ApiResponse<ReadModel.CloudInfoResponse> GetCloudInfo([FromBody] DTO.GetCloudInfoRequest request)
        {
            var response = new ApiResponse<ReadModel.CloudInfoResponse>();

            try
            {
                var validator = new GetCloudInfoValidator(this);
                validator.Validate(request);

                response = ExecuteWorkflow<DTO.GetCloudInfoRequest, ReadModel.CloudInfoResponse>(request);
                response.Success = true;
            }
            catch (WorkflowOperationException woex)
            {
                response = new ApiResponse<ReadModel.CloudInfoResponse>(woex.MessageCode);
            }
            catch (Exception e)
            {
                response = new ApiResponse<ReadModel.CloudInfoResponse>(MessageCodesCloud.ERR_CLOUD_DEACTIVATE_SERVICE_GENERIC)
                {
                    ExceptionMessage = e.Message
                };
            }

            return response;
        }

        [HttpPost]
        public ApiResponse<ReadModel.CloudCreditNotificationResponse> SetCreditExhausted([FromBody] DTO.CloudCreditNotificationRequest request)
        {
            var response = new ApiResponse<ReadModel.CloudCreditNotificationResponse>();

            try
            {
                var validator = new CloudCreditExaustedNotificationValidator(this);
                validator.Validate(request);

                request.CreditNotificationType = NTF.NotificationTypes.CreditLimitExausted;

                response = ExecuteWorkflow<DTO.CloudCreditNotificationRequest, ReadModel.CloudCreditNotificationResponse>(request);
                response.Success = true;
            }
            catch (WorkflowOperationException woex)
            {
                response = new ApiResponse<ReadModel.CloudCreditNotificationResponse>(woex.MessageCode);
            }
            catch (Exception e)
            {
                response = new ApiResponse<ReadModel.CloudCreditNotificationResponse>(MessageCodesCloud.ERR_CLOUD_CREDITNOTIFICATION_GENERIC)
                {
                    ExceptionMessage = e.Message
                };
            }

            return response;
        }

        [HttpPost]
        public ApiResponse<ReadModel.CloudCreditNotificationResponse> SetCreditThresholdReached([FromBody] DTO.CloudCreditNotificationRequest request)
        {
            var response = new ApiResponse<ReadModel.CloudCreditNotificationResponse>();

            try
            {
                var validator = new CloudCreditThresholdNotificationValidator(this);
                validator.Validate(request);

                var technoCloudReadModelInterface = new TECHNO_CLOUD_ReadModelInterface(this.UserContext);
                var cloudComputing = technoCloudReadModelInterface.GetClodComputingByUserName(request.Username);
                request.CreditNotificationType = cloudComputing.EnableAutoRecharge ? NTF.NotificationTypes.CreditLimitAlertAutorecharge : NTF.NotificationTypes.CreditLimitAlert;

                response = ExecuteWorkflow<DTO.CloudCreditNotificationRequest, ReadModel.CloudCreditNotificationResponse>(request);
                response.Success = true;
            }
            catch (WorkflowOperationException woex)
            {
                response = new ApiResponse<ReadModel.CloudCreditNotificationResponse>(woex.MessageCode);
            }
            catch (Exception e)
            {
                response = new ApiResponse<ReadModel.CloudCreditNotificationResponse>(MessageCodesCloud.ERR_CLOUD_CREDITNOTIFICATION_GENERIC)
                {
                    ExceptionMessage = e.Message
                };
            }

            return response;
        }

        [HttpPost]
        public ApiResponse<ReadModel.CloudSafeDebitResult> CloudSafeDebit([FromBody] DTO.CloudSafeDebitRequest request)
        {
            var response = new ApiResponse<ReadModel.CloudSafeDebitResult>();

            try
            {
                var validator = new CloudSafeDebitValidator(this);
                validator.Validate(request);

                response = ExecuteWorkflow<DTO.CloudSafeDebitRequest, ReadModel.CloudSafeDebitResult>(request);
                //response.Success = true;
            }
            catch (WorkflowOperationException woex)
            {
                response = new ApiResponse<ReadModel.CloudSafeDebitResult>(woex.MessageCode);
            }
            catch (Exception e)
            {
                response = new ApiResponse<ReadModel.CloudSafeDebitResult>(MessageCodesCloud.VLD_CLOUD_CLOUDSAFEDEBIT_FAILED)
                {
                    ExceptionMessage = e.Message
                };
            }

            return response;
        }

        [HttpGet]
        public ApiResponse<ReadModel.CloudCustomerStateInfo> GetCustomerStateByOrderId(int orderId)
        {
            try
            {
                var readModel = new TECHNO_SERV_ReadModelInterface(UserContext);

                var response = new ApiResponse<ReadModel.CloudCustomerStateInfo>();
                response.Body = readModel.GetCloudCustomerStateByOrderId(orderId);
                response.Success = true;
                return response;
            }
            catch (Exception ex)
            {
                return new ApiResponse<ReadModel.CloudCustomerStateInfo>(MessageCodesCloud.ERR_CUSTOMER_CLOUD_GET_CUSTOMER_STATE_INFO)
                {
                    ExceptionMessage = ex.ToString()
                };
            }
        }


        [HttpGet]
        public ApiResponse<ReadModel.CloudUserExtraCreditResult> GetCloudUserExtraCredit(int userId)
        {
            return ExecuteAndCatch(() => {
                var readModelInterface = new TECHNO_CLOUD_ReadModelInterface(this.UserContext);
                var extraCredit = readModelInterface.GetCloudUserExtraCredit(userId);
                return new ApiResponse<ReadModel.CloudUserExtraCreditResult>()
                {
                    Success = true,
                    Body = extraCredit
                };
            });
        }

        #region ExecuteAndCatch

        protected ApiResponse ExecuteAndCatch(Action action, Action onError = null)
        {
            var result = new ApiResponse();

            try
            {
                action.Invoke();
                result.Success = true;
            }
            catch (WorkflowOperationException ex)
            {
                if (onError != null) ExecuteAndIgnoreException(onError);
                result.SetMessageCode(ex.MessageCode);
                result.ExceptionMessage = ex.SystemException.ToStringEx();
            }
            catch (Exception ex)
            {
                if (onError != null) ExecuteAndIgnoreException(onError);
                result.ExceptionMessage = ex.ToStringEx();
            }

            return result;
        }

        protected ApiResponse<TOut> ExecuteAndCatch<TOut>(Func<ApiResponse<TOut>> function, Action onError = null)
        {
            var result = new ApiResponse<TOut>();

            try
            {
                var response = function.Invoke();

                result = new ApiResponse<TOut>(response);

                if (response.Success && response.Body != null)
                {
                    result.Body = response.Body;
                }

            }
            catch (WorkflowOperationException ex)
            {
                if (onError != null) ExecuteAndIgnoreException(onError);
                result.SetMessageCode(ex.MessageCode);
                result.ExceptionMessage = ex.SystemException.ToStringEx();
            }
            catch (Exception ex)
            {
                if (onError != null) ExecuteAndIgnoreException(onError);
                result.ExceptionMessage = ex.ToStringEx();
            }

            return result;
        }

        protected void ExecuteAndIgnoreException(Action action)
        {
            try { action.Invoke(); }
            catch { }
        }

        #endregion
    }
}