using Aruba.Workflow.WebApi.Common.Controllers.Base;
using Aruba.Workflow.WebApi.Entities;
using System;
using System.Web.Http;
using ReadModel = Aruba.Business.ReadModel;
using DTO = Aruba.Business.DTO;

namespace Aruba.WebApi.Cloud.Controllers.Listino
{
    public class ListinoController : ApiControllerBase
    {
        [HttpPost]
        public ApiResponse SendNotificationCambioListino([FromBody] DTO.NotificationCambioListino notificationCambioListino)
        {
            ApiResponse response;

            try
            {
                var validator = new ListinoValidator(this);
                validator.Validate(notificationCambioListino);

                response = ExecuteWorkflow<DTO.NotificationCambioListino, bool>(notificationCambioListino, null, null, null, true);
            }
            catch (Exception ex)
            {
                return
                    new ApiResponse<ReadModel.SchedaProduct>(
                        MessageCodesCloud.ERR_CLOUD_POST_NOTIFICATION_CAMBIO_LISTINO)
                    {
                        ExceptionMessage = ex.ToString()
                    };
            }

            return response;
        }
    }
}