using System.Collections.Generic;
using Aruba.WebApi.Notifications.Controllers.Common;
using RM = Aruba.Business.Notifications.Model.ReadModel;
using Aruba.Workflow.WebApi.Entities;
using Aruba.Interfaces.Notifications.Model;

namespace Aruba.WebApi.Notifications.Controllers.NotificationsLookup
{
    public class NotificationsLookupController : NotificationsControllerBase
    {
        /// <summary>
        /// Returns a list of all the languages.
        /// </summary>
        public ApiResponse<List<RM.Language>> GetLanguages()
        {
            return ExecuteAndCatch(() =>
            {
                var readModel = new NOTIFICATIONV2_ReadModelInterface(UserContext);
                var result = readModel.GetLanguages();
                return new ApiResponse<List<RM.Language>>
                {
                    Success = true,
                    Body = result
                };
            });
        }
    }
}