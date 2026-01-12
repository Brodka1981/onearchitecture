using Aruba.Interfaces.ReadModel;
using Aruba.WebApi.Connectivity.Controllers.ParentalControl.Validators;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using Aruba.Workflow.WebApi.Entities;
using System;
using System.Collections.Generic;
using System.Web.Http;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.WebApi.Connectivity.Controllers.ParentalControl
{
    public class ParentalControlController : ApiControllerBase
    {
        public ApiResponse<ReadModel.FiberServiceParentalControlSetting> GetCurrentSetting(int serviceId)
        {
            var response = new ApiResponse<ReadModel.FiberServiceParentalControlSetting>();

            try
            {
                var deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);

                ReadModel.FiberServiceParentalControlSetting parentalControlSetting = null;

                ReadModel.FiberServiceOwnership serviceOwnership = deliveryReadModelInterface.GetFiberServiceOwnership(serviceId);
                if (serviceOwnership != null && (IsOperator || IsCustomer && UserContext.UserName == serviceOwnership.Login))
                {
                    parentalControlSetting = deliveryReadModelInterface.GetFiberServiceParentalControlSetting(serviceId);
                }

                response.Body = parentalControlSetting;
                response.Success = true;
            }
            catch (Exception ex)
            {
                response.SetMessageCode(MessageCodesConnectivity.ERR_CONNECTIVITY_PARENTALCONTROL_GETCURRENTSETTING_OPERATIONFAILURE);
                response.ExceptionMessage = ex.ToString();
            }

            return response;
        }

        public ApiResponse<List<ReadModel.FiberServiceParentalControlSettingHistoryEntry>> GetSettingHistory([FromUri] DTO.FiberServiceParentalControlSettingHistoryParameters parameters)
        {
            var response = new ApiResponse<List<ReadModel.FiberServiceParentalControlSettingHistoryEntry>>();

            try
            {
                var deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);

                List<ReadModel.FiberServiceParentalControlSettingHistoryEntry> parentalControlSettingHistory = deliveryReadModelInterface.GetFiberServiceParentalControlSettingHistory(
                    serviceId: parameters.ServiceId,
                    settingIdLowerThan: parameters.SettingIdLowerThan,
                    resultsLimit: parameters.ResultsLimit);

                response.Body = parentalControlSettingHistory;
                response.Success = true;
            }
            catch (Exception ex)
            {
                response.SetMessageCode(MessageCodesConnectivity.ERR_CONNECTIVITY_PARENTALCONTROL_GETSETTINGHISTORY_OPERATIONFAILURE);
                response.ExceptionMessage = ex.ToString();
            }

            return response;
        }

        [HttpPost]
        public ApiResponse<ReadModel.UpdateFiberParentalControlSettingResult> UpdateSetting([FromBody] DTO.UpdateFiberParentalControlSettingRequest request)
        {
            if (!IsOperator) request.Operator = null;

            return ExecuteWorkflow<DTO.UpdateFiberParentalControlSettingRequest, ReadModel.UpdateFiberParentalControlSettingResult>(request, new UpdateParentalControlSettingValidator(this));
        }
    }
}