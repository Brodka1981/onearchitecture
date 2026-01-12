using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;
using System.Web.Http;
using System.Web.Mvc;
using Aruba.Interfaces.ReadModel;
using Aruba.Workflow.WebApi.Entities;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.WebApi.Controllers.Notifications
{
    public class NotificationsController : ApiControllerBase
    {
        public ApiResponse<ReadModel.NotificationEventResult> Get(int? notificationTypeID = null,
            int? productFamilyID = null, int? productID = null, int? serviceTypeID = null,
            bool? includeReadAndExpired = null, int? currentPage = null, int? pageSize = null)
        {
            var apiRequest = Helper.GetApiRequest();
            var response = new ApiResponse<ReadModel.NotificationEventResult>
            {
                Success = false
            };

            try
            {
                var readModel = new NOTF_ReadModelInterface(UserContext);

                var includeReadAndExpiredParam = includeReadAndExpired.HasValue &&
                                                 includeReadAndExpired.Value;

                var notifications = readModel.GetNotificationEvents(notificationTypeID, productFamilyID, productID,
                    serviceTypeID, includeReadAndExpiredParam, includeReadAndExpiredParam, null, null, currentPage,
                    pageSize, null, null);


                response.Success = true;
                response.Body = notifications;
            }
            catch (Exception ex)
            {
                return
                    new ApiResponse<ReadModel.NotificationEventResult>(
                        MessageCodesNotification.ERR_NOTIFICATION_GET_FAILED)
                    {
                        ExceptionMessage = ex.Message
                    };
            }

            return response;
        }

        public ApiResponse PutReadNotificationEvent(DTO.ReadNotificationDetails request)
        {
            ApiResponse response;

            try
            {
                response = ExecuteWorkflow<DTO.ReadNotificationDetails, bool>(request, new NotificationsValidator(this));
            }
            catch (Exception ex)
            {
                return new ApiResponse(MessageCodesNotification.ERR_NOTIFICATION_PUT_READ_NOTIFICATION_EVENT_FAILED)
                {
                    ExceptionMessage = ex.Message
                };
            }

            return response;
        }

        public ApiResponse<ReadModel.SearchNotificationEventResult> GetNotificationEvents(int? notificationTypeID = null,
    int? productFamilyID = null, int? productID = null, int? serviceTypeID = null,
    bool? includeReadAndExpired = null,string contractCode = null, string orderCode = null, int? serviceID = null, bool? isCopy = null, string uniqueContextCode = null, Guid? deliveryID = null, int? currentPage = null, int? pageSize = null)
        {
            var apiRequest = Helper.GetApiRequest();
            var response = new ApiResponse<ReadModel.SearchNotificationEventResult>
            {
                Success = false
            };

            try
            {
                var readModel = new NOTF_ReadModelInterface(UserContext);

                var includeReadAndExpiredParam = includeReadAndExpired.HasValue &&
                                                 includeReadAndExpired.Value;

                var notifications = readModel.SearchNotificationEvents(notificationTypeID, productFamilyID, productID,
                    serviceTypeID, includeReadAndExpiredParam, includeReadAndExpiredParam, isCopy,contractCode, orderCode, serviceID, uniqueContextCode, deliveryID, null, null, currentPage,
                    pageSize);


                response.Success = true;
                response.Body = notifications;
            }
            catch (Exception ex)
            {
                return
                    new ApiResponse<ReadModel.SearchNotificationEventResult>(
                        MessageCodesNotification.ERR_NOTIFICATION_GET_FAILED)
                    {
                        ExceptionMessage = ex.Message
                    };
            }

            return response;
        }

        public ApiResponse<ReadModel.GetNotificationEventByDeliveryIDResult> GetNotificationEventByDeliveryID(Guid deliveryID)
        {
            var apiRequest = Helper.GetApiRequest();
            var response = new ApiResponse<ReadModel.GetNotificationEventByDeliveryIDResult>
            {
                Success = false
            };

            try
            {
                var readModel = new NOTF_ReadModelInterface(UserContext);

                var notification = readModel.GetNotificationEventByDeliveryID(deliveryID);

                response.Success = true;
                response.Body = notification;
            }
            catch (Exception ex)
            {
                return
                    new ApiResponse<ReadModel.GetNotificationEventByDeliveryIDResult>(
                        MessageCodesNotification.ERR_NOTIFICATION_GET_FAILED)
                    {
                        ExceptionMessage = ex.Message
                    };
            }

            return response;
        }

        public ApiResponse PostSendNotificationEvent(DTO.PostNotificationEvent request)
        {
            ApiResponse response;

            try
            {
                response = ExecuteWorkflow<DTO.PostNotificationEvent, ReadModel.PostNotificationEventResult>(request, null);
            }
            catch (Exception ex)
            {
                return new ApiResponse(MessageCodesNotification.ERR_NOTIFICATION_POST_SEND_NOTIFICATION_EVENT_FAILED)
                {
                    ExceptionMessage = ex.Message
                };
            }

            return response;
        }

    }
}
