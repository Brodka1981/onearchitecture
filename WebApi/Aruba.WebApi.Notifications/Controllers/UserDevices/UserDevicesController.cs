using Aruba.WebApi.Notifications.Controllers.Common;
using Aruba.Workflow.WebApi.Entities;
using DTO = Aruba.Business.Notifications.Model.DTO;
using RM = Aruba.Business.Notifications.Model.ReadModel;
using System.Web.Http;
using Aruba.WebApi.Notifications.Controllers.UserDevices.Validators;
using Aruba.WebApi.Notifications.Extensions;
using Aruba.Interfaces.Notifications.Model;

namespace Aruba.WebApi.Notifications.Controllers.UserDevices
{
    public sealed class UserDevicesController : NotificationsControllerBase
    {
        /// <summary>
        /// Subscribes a device id to a topic.
        /// </summary>
        /// <param name="dto">A dto with the following fields:
        /// - ServiceTypeCode: the service type code.
        /// - DeviceID : the device id to subscribe.
        /// - TopicName: the topic name to subscribe the device to.
        /// - Provider: the type of the provider: FCM, HMS
        /// </param>
        [HttpPost]
        public ApiResponse SubscribeToTopic(DTO.SubscribeToTopic dto)
        {
            return ExecuteAndCatch(() =>
            {
                ExecuteWorkflow<DTO.SubscribeToTopic, RM.WFSubscribeToTopicResult>(
                    dto,
                    new SubscribeToTopicValidator(this))
                    .ThrowExceptionIfFailed();
            });
        }

        /// <summary>
        /// Unsubscribes a device id from a topic.
        /// </summary>
        /// <param name="dto">A dto with the following fields:
        /// - ServiceTypeCode: the service type code.
        /// - DeviceID : the device id to unsubscribe.
        /// - TopicName: the topic name to unsubscribe the device from.
        /// - Provider: the type of the provider: FCM, HMS
        /// </param>
        [HttpPost]
        public ApiResponse UnsubscribeFromTopic(DTO.UnsubscribeFromTopic dto)
        {
            return ExecuteAndCatch(() =>
            {
                ExecuteWorkflow<DTO.UnsubscribeFromTopic, RM.WFUnsubscribeFromTopicResult>(
                    dto,
                    new UnsubscribeFromTopicValidator(this))
                    .ThrowExceptionIfFailed();
            });
        }

        /// <summary>
        /// Creates or updates a device.
        /// </summary>
        /// <param name="dto">
        /// A dto with the following fields:
        /// - ServiceTypeCode
        /// - User
        /// - DeviceID
        /// - ExternalReference
        /// - OsType
        /// - OsVersion
        /// - LanguageIsoCode
        /// - AppVersion
        /// - UserAgent
        /// - Provider: the type of the provider: FCM, HMS
        /// </param>
        [HttpPost]
        public ApiResponse SaveUserDevice(DTO.SaveUserDevice dto)
        {
            return ExecuteAndCatch(() =>
            {
                new SaveUserDeviceValidator(this).Validate(dto);

                var modelInterface = new NOTIFICATIONV2_ModelInterface(UserContext);

                modelInterface.SaveUserDevice(
                    dto.ServiceTypeCode,
                    dto.User,
                    dto.DeviceID,
                    dto.ExternalReference,
                    dto.OsType,
                    dto.OsVersion,
                    dto.LanguageIsoCode,
                    dto.AppVersion,
                    dto.UserAgent,
                    dto.Provider);
            });
        }

        /// <summary>
        /// Renews a device id.
        /// </summary>
        /// <param name="dto">
        /// A dto with the following fields:
        /// - ServiceTypeCode
        /// - OldDeviceID
        /// - NewDeviceID
        /// - Provider: the type of the provider: FCM, HMS
        /// </param>
        [HttpPost]
        public ApiResponse RenewDeviceID(DTO.RenewDeviceID dto)
        {
            return ExecuteAndCatch(() =>
            {
                new RenewDeviceIDValidator(this).Validate(dto);

                var modelInterface = new NOTIFICATIONV2_ModelInterface(UserContext);

                modelInterface.RenewDeviceID(dto.ServiceTypeCode,
                    dto.OldDeviceID,
                    dto.NewDeviceID,
                    dto.Provider);
            });
        }

        /// <summary>
        /// Disconnects a user device.
        /// </summary>
        /// <param name="dto">
        /// A dto with the following fields:
        /// - ServiceTypeCode
        /// - User
        /// - DeviceID
        /// - Provider: the type of the provider: FCM, HMS
        /// </param>
        [HttpPost]
        public ApiResponse<RM.DisconnectUserDeviceResult> DisconnectUserDevice(DTO.DisconnectUserDevice dto)
        {
            return ExecuteAndCatch(() =>
            {
                new DisconnectUserDeviceValidator(this).Validate(dto);

                var modelInterface = new NOTIFICATIONV2_ModelInterface(UserContext);

                var connectedDevices = modelInterface.DisconnectDevice(
                    checkScope: true,
                    serviceTypeCode: dto.ServiceTypeCode,
                    user: dto.User,
                    deviceID: dto.DeviceID,
                    providerName: dto.Provider);

                return new ApiResponse<RM.DisconnectUserDeviceResult>
                {
                    Success = true,
                    Body = new RM.DisconnectUserDeviceResult
                    {
                        ConnectedUserDevices = connectedDevices
                    }
                };
            });
        }

        /// <summary>
        /// Disconnects a device.
        /// </summary>
        /// <param name="dto">
        /// A dto with the following fields:
        /// - ServiceTypeCode
        /// - DeviceID
        /// - Provider: the type of the provider: FCM, HMS
        /// </param>
        [HttpPost]
        public ApiResponse DisconnectDevice(DTO.DisconnectDevice dto)
        {
            return ExecuteAndCatch(() =>
            {
                new DisconnectUserDeviceValidator(this).Validate(dto);

                var modelInterface = new NOTIFICATIONV2_ModelInterface(UserContext);

                modelInterface.DisconnectDevice(
                    checkScope: true,
                    serviceTypeCode: dto.ServiceTypeCode,
                    deviceID: dto.DeviceID,
                    providerName: dto.Provider);
            });
        }
    }
}