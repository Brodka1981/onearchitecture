using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ReadModels = Aruba.Business.ReadModel;
using Aruba.ServiceReferences;
using Aruba.MessageBrokerSystem.Entities;
using Aruba;

namespace Aruba.Interfaces.Cloud
{
    public class WsAdminReadInterface
    {
        /// <summary>
        /// Return a list of Cloud Users matching input login and companyID
        /// </summary>
        /// <param name="login"></param>
        /// <param name="companyId"></param>
        /// <returns></returns>
        public List<ReadModels.CloudUser> GetCloudUserByLogin(string login, int companyId)
        {
            using (var wsAdminService = new ServiceManager().GetWsAdminService())
            {
                return GetCloudUserByLogin(wsAdminService, login, companyId);
            }
        }

        /// <summary>
        /// Return a list of Cloud Users matching input login and companyID
        /// </summary>
        /// <param name="login"></param>
        /// <param name="companyId"></param>
        /// <param name="wsAdminService"></param>
        /// <returns></returns>
        public List<ReadModels.CloudUser> GetCloudUserByLogin(ServiceReferences.WsAdminService.WsAdminClient wsAdminService, string login, int companyId)
        {
            var result = new List<ReadModels.CloudUser>();

            var requestResult = wsAdminService.GetUserByExternalId(companyId, login);
            if (requestResult.Success)
            {
                var wsaResult = requestResult.Value;
                if (wsaResult.Length > 0)
                {
                    foreach (var user in wsaResult)
                    {
                        result.Add(new ReadModels.CloudUser
                        {
                            CompanyID = user.CompanyId,
                            ID = user.UserId,
                            Status = (ReadModels.Enums.CloudUserStatus)user.Status,
                            Username = user.Username
                        });
                    }
                }

                return result;
            }

            throw new WorkflowOperationException(MessageCodesCloud.ERR_CLOUD_GET_CLOUD_USER_BY_LOGIN.AddPar(login, requestResult.ResultMessage));
        }

        /// <summary>
        /// Return a Cloud User matching input UserID
        /// </summary>
        /// <param name="userID"></param>
        /// <returns></returns>
        public ReadModels.CloudUser GetCloudUserByID(int userID)
        {
            using (var wsAdminService = new ServiceManager().GetWsAdminService())
            {
                var requestResult = wsAdminService.GetUserById(userID);
                if (requestResult.Success)
                {
                    var valueResult = requestResult.Value;
                    return new ReadModels.CloudUser
                    {
                        CompanyID = valueResult.CompanyId,
                        ID = valueResult.UserId,
                        Status = (ReadModels.Enums.CloudUserStatus)valueResult.Status,
                        Username = valueResult.Username
                    };
                }

                throw new WorkflowOperationException(MessageCodesCloud.ERR_CLOUD_GET_CLOUD_USER.AddPar(userID, requestResult.ResultMessage));
            }
        }

        /// <summary>
        /// Return a Cloud User matching input UserID
        /// </summary>
        /// <param name="userID"></param>
        /// <returns></returns>
        public ReadModels.CloudUserOtpInfo GetCloudUserOtpInfo(int userID)
        {
            using (var wsAdminService = new ServiceManager().GetWsAdminService())
            {
                var requestResult = wsAdminService.GetUserById(userID);
                if (requestResult.Success)
                {
                    var valueResult = requestResult.Value;
                    return new ReadModels.CloudUserOtpInfo
                    {
                        CompanyID = valueResult.CompanyId,
                        ID = valueResult.UserId,
                        Status = (ReadModels.Enums.CloudUserStatus)valueResult.Status,
                        Username = valueResult.Username,
                        OTPActive = valueResult.OtpActive
                    };
                }

                throw new WorkflowOperationException(MessageCodesCloud.ERR_CLOUD_GET_CLOUD_USER.AddPar(userID, requestResult.ResultMessage));
            }
        }

        /// <summary>
        /// Get a list of Cloud Users by user ids
        /// </summary>
        /// <param name="userID"></param>
        /// <returns></returns>
        public List<ReadModels.CloudUser> GetCloudUsers(List<int> userIds)
        {
            using (var wsAdminService = new ServiceManager().GetWsAdminService())
            {
                var req = new ServiceReferences.WsAdminService.GetUsersRequest();
                req.Filters = new ServiceReferences.WsAdminService.GetUsersRequestFilters();
                req.Filters.UserIds = userIds.ToArray();

                var requestResult = wsAdminService.GetUsers(req);
                if (requestResult.Success)
                {
                    var users = requestResult.Value.Users;

                    var ret = new List<ReadModels.CloudUser>();
                    foreach (var user in users)
                    {
                        ret.Add(new ReadModels.CloudUser
                        {
                            CompanyID = user.CompanyID,
                            ID = user.UserID,
                            Status = (ReadModels.Enums.CloudUserStatus)user.StatusID,
                            Username = user.UserName
                        });
                    }

                    return ret;
                }
                else
                {
                    throw new WorkflowOperationException(MessageCodesCloud.ERR_CLOUD_GET_CLOUD_USER.AddPar(string.Join(",", userIds), requestResult.ResultMessage));
                }
            }
        }
    }
}
