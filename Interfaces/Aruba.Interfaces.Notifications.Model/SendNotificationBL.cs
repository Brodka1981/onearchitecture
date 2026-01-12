using Aruba.Business.Notifications.Model.Common;
using Aruba.Business.Notifications.Model.DeliveryProvider;
using Aruba.Business.Notifications.Model.Enums;
using Aruba.Interfaces.Common;
using Aruba.Interfaces.Notifications.Model.Extensions;
using Aruba.Interfaces.Notifications.Model.TemplateParser.Visitors.Rendering;
using Aruba.MessageBrokerSystem.Entities;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using DTO = Aruba.Business.Notifications.Model.DTO;
using EN = Aruba.Business.Notifications.Model.Enums;
using MC = Aruba.Interfaces.Notifications.Model.MessageCodes;
using RM = Aruba.Business.Notifications.Model.ReadModel;
using XML = Aruba.Interfaces.Notifications.Model.XMLParameters;

namespace Aruba.Interfaces.Notifications.Model
{
    public sealed class SendNotificationBL
    {
        private readonly UserContext _userContext;
        private readonly NOTIFICATIONV2_ModelInterface _model;

        public SendNotificationBL(UserContext userContext)
        {
            _userContext = userContext;
            _model = new NOTIFICATIONV2_ModelInterface(userContext);
        }

        public SendNotificationBL(NOTIFICATIONV2_ModelInterface model)
        {
            _userContext = model.UserContext;
            _model = model;
        }

        public DTO.SendNotificationInternal BuildSendNotificationWorkflowDTO(DTO.SendNotification dto)
        {
            ValidateDTO(dto);

            var addresses = new XML.DeliveryAddressesCollection();
            if (dto.Recipients != null)
            {
                addresses.Items = dto.Recipients.Select(r => new XML.DeliveryAddress(r.Address, r.AddressType)).ToList();
            }
            else
            {
                addresses.Items = dto.Addresses.Select(a =>
                {
                    var isMail = false;
                    try
                    {
                        var addr = new System.Net.Mail.MailAddress(a);
                        isMail = string.Compare(addr.Address, a, StringComparison.InvariantCultureIgnoreCase) == 0;
                    }
                    catch { }
                    return new XML.DeliveryAddress(a, isMail ? XML.DeliveryAddress.ADDRESSTYPE_MAIL : XML.DeliveryAddress.ADDRESSTYPE_PHONE);
                }).ToList();
            }

            //Retrieve Parameters of Notifications resolved by Channels. Different ChannelID can have different Notifications (e.g., MAIL -> ServiceType = "CLOUDIT", SMS -> ServiceType = "_COMMON_")
            var parameters = _model.GetSendNotificationsParameters(dto.ServiceTypeCode,
                dto.NotificationTypeCode, addresses.Items.Select(a => (int)a.GetDeliveryChannel()).ToList(),
                _userContext.UserName);

            var groupByName = parameters.GroupBy(p => p.ParameterName).ToList();

            //Check if there are Parameters in conflict (with different Type or ToObfuscate) between Notifications
            if (groupByName.Any(g => g.Select(p => new { p.ParameterTypeID, p.ToObfuscate }).Distinct().Count() > 1))
            {
                throw new WorkflowOperationException(MC.MessageCodes.VLD_NOTIFICATION_TEMPLATE_PARAMETERS_CONFLICT);
            }

            var distinctPars = groupByName.Select(g => new RM.Parameter
            {
                ParameterName = g.Key,
                ParameterTypeID = g.First().ParameterTypeID,
                ToObfuscate = g.First().ToObfuscate,
                IsMandatory = g.Any(p => p.IsMandatory)
            }).ToList();

            //Validate Parameters Types
            ValidateParametersTypes(dto.Parameters, distinctPars);

            //Validate Array Parameters
            ValidateArrayParameters(dto.Parameters, distinctPars);

            // crypting parameters with 'ToObfuscate' flag set to True and not of Type Section.
            foreach (var parameterName in distinctPars.Where(p => p.ToObfuscate && p.ParameterTypeID != (int)ParameterTypes.Section && p.ParameterTypeID != (int)ParameterTypes.Array).Select(p => p.ParameterName))
            {
                dto.Parameters.CryptParameterValue(parameterName);
            }

            // call SendNotification SP.
            var sendNotificationInternal = _model.SendNotification(
                serviceTypeCode: dto.ServiceTypeCode,
                notificationTypeCode: dto.NotificationTypeCode,
                languageIsoCode: dto.LanguageIsoCode,
                addresses: addresses,
                parameters: dto.Parameters,
                attachments: dto.Attachments,
                maxMailSize: AttachmentsHelper.MaxMailSize,
                tempFilesExpireMinutes: AttachmentsHelper.TempFilesExpireMinutes,
                sentBy: _userContext.UserName,
                additionInfo: dto.AdditionalInfo,
                customInfo: dto.CustomInfo,
                replyTo: dto.ReplyTo,
                senderCustom: dto.SenderCustom);

            return sendNotificationInternal;
        }

        public static void ValidateDTO(DTO.SendNotification body)
        {
            if (body == null)
                throw new WorkflowOperationException(MC.MessageCodes.VLD_NOTIFICATION_INVALID_REQUEST);

            if (string.IsNullOrWhiteSpace(body.ServiceTypeCode) || body.ServiceTypeCode.Length > 50)
                throw new WorkflowOperationException(MC.MessageCodes.VLD_NOTIFICATION_BAD_SERVICE_TYPE_CODE);

            if (body.ServiceTypeCode.ToUpperInvariant() == ServiceTypeCodes.COMMON.ToUpperInvariant())
                throw new WorkflowOperationException(MC.MessageCodes.VLD_NOTIFICATION_CANNOT_USE_COMMON_SERVICE_TYPE);

            if (string.IsNullOrWhiteSpace(body.NotificationTypeCode) || body.NotificationTypeCode.Length > 50)
                throw new WorkflowOperationException(MC.MessageCodes.VLD_NOTIFICATION_BAD_NOTIFICATION_TYPE_CODE);

            if (body.Addresses != null && body.Addresses.Any() &&
                    body.Recipients != null && body.Recipients.Any())
                throw new WorkflowOperationException(MC.MessageCodes.VLD_NOTIFICATION_ADDRESSES_AND_RECIPIENTS_SPECIFIED);

            if (body.Addresses?.Any() == false && body.Recipients?.Any() == false)
                throw new WorkflowOperationException(MC.MessageCodes.VLD_NOTIFICATION_NO_ADDRESS_SPECIFIED);

            if (body.Parameters != null)
            {
                if (body.Parameters.HasInvalidParametersNames())
                {
                    throw new WorkflowOperationException(MC.MessageCodes.VLD_NOTIFICATION_BAD_PARAMETER_NAME);
                }
                if (body.Parameters.HasDuplicates())
                {
                    throw new WorkflowOperationException(MC.MessageCodes.VLD_NOTIFICATION_DUPLICATED_PARAMETER_NAME);
                }
            }
        }

        public static void ValidateParametersTypes(DTO.SendNotificationParametersCollection sendParameters,
            List<RM.Parameter> notificationParameters)
        {
            if (sendParameters == null)
                return;

            var paramsToCheck =
                notificationParameters
                .Where(p => !p.ParameterName.Contains(".") && 
                                p.ParameterTypeID != (int)ParameterTypes.Array && 
                                p.ParameterTypeID != (int)ParameterTypes.Section)
                .ToList();

            foreach (var notificationParam in paramsToCheck)
            {
                var sp = sendParameters.SingleOrDefault(p => p.ParameterName == notificationParam.ParameterName);
                if (sp != null)
                {
                    ValidateParameterType(sp.ParameterValue, notificationParam);
                }
            }
        }

        private static void ValidateParameterType(string parameterValue,
           RM.Parameter notificationParameter)
        {
            try
            {
                var paramConverter = new DefaultParameterConverter();
                paramConverter.ConvertTo(
                    (ParameterTypes)notificationParameter.ParameterTypeID,
                    parameterValue);

                //if no exception is thrown the cast has succeeded
            }
            catch (InvalidCastException)
            {
                throw new WorkflowOperationException(
                    MC.MessageCodes.VLD_NOTIFICATION_BAD_PARAMETER_VALUE.AddPar(notificationParameter.ParameterName));
            }
        }

        public static void ValidateArrayParameters(DTO.SendNotificationParametersCollection sendParameters,
            List<RM.Parameter> notificationParameters)
        {
            if (sendParameters == null)
                sendParameters = new DTO.SendNotificationParametersCollection();

            //Validate Array Parameters
            foreach (var arrayParam in notificationParameters.Where(p => p.ParameterTypeID == (int)EN.ParameterTypes.Array))
            {
                var inputParam = sendParameters.SingleOrDefault(p => p.ParameterName == arrayParam.ParameterName);
                if (inputParam != null)
                {
                    JToken arrayValue;
                    try { arrayValue = JToken.Parse(inputParam.ParameterValue); }
                    catch { throw new WorkflowOperationException(MC.MessageCodes.VLD_NOTIFICATION_BAD_ARRAY_PARAMETER_VALUE.AddPar(inputParam.ParameterName)); }

                    if (arrayValue.Type != JTokenType.Array)
                        throw new WorkflowOperationException(MC.MessageCodes.VLD_NOTIFICATION_BAD_ARRAY_PARAMETER_VALUE.AddPar(inputParam.ParameterName));

                    var childArrPrefix = arrayParam.ParameterName + "."; //TotalCountPerType.
                    var childPars = notificationParameters.Where(p => p.ParameterName.StartsWith(childArrPrefix)).ToList();

                    foreach (var item in arrayValue)
                    {
                        var props = item.Children<JProperty>();

                        // not passing all requested parameters?
                        if (childPars.Any(p => p.IsMandatory && !props.Any(pr => pr.Name == p.ParameterName.Substring(childArrPrefix.Length))))
                            throw new WorkflowOperationException(MC.MessageCodes.VLD_NOTIFICATION_MISSING_CHILD_ARRAY_PARAMETER.AddPar(inputParam.ParameterName));

                        // passing more parameters than expected?
                        if (props.Any(pr => !childPars.Any(p => p.ParameterName.Substring(childArrPrefix.Length) == pr.Name)))
                            throw new WorkflowOperationException(MC.MessageCodes.VLD_NOTIFICATION_NON_EXISTING_CHILD_ARRAY_PARAMETER.AddPar(inputParam.ParameterName));

                        // type checking...
                        foreach (var p in props)
                        {
                            var notificationParameter = childPars
                                .SingleOrDefault(cp => cp.ParameterName == $"{childArrPrefix}{p.Name}");

                            ValidateParameterType((string)p.Value, notificationParameter);
                        }
                    }
                }
            }
        }

        public class DispatchExecuteRequest
        {
            public string WorkflowClassAssembly { get; set; }
            public string WorkflowClassName { get; set; }
            public bool IsVolatile { get; set; }
            public DTO.OPSendNotification Value { get; set; }
            public string QueueName { get; set; }
        }

        public class DispatchExecuteResponse
        {
            public bool Success { get; set; }
            public int? MessageId { get; set; }
        }

        public void Dispatch(DTO.SendNotificationInternal sendNotificationDTO, Func<DispatchExecuteRequest, DispatchExecuteResponse> executeWorkflow)
        {
            foreach (var deliveryDataInternal in sendNotificationDTO.DeliveryDataInternals)
            {
                var dto = new DTO.OPSendNotification
                {
                    ChannelID = deliveryDataInternal.ChannelID,
                    DeliveryDataID = deliveryDataInternal.DeliveryDataID,
                    NotificationEventID = sendNotificationDTO.NotificationEventID,
                    ServiceTypeID = sendNotificationDTO.ServiceTypeID
                };
                Dispatch(dto, sendNotificationDTO.QueueID, executeWorkflow);
            }
        }

        public void Dispatch(DTO.OPSendNotification sendNotificationDTO, int? queueID,  Func<DispatchExecuteRequest, DispatchExecuteResponse> executeWorkflow)
        {
            var readModel = new NOTIFICATIONV2_ReadModelInterface(_userContext);
            var result = readModel.GetQueuesBase();
            var selectedQueue = result.Where(x => x.QueueID == queueID).FirstOrDefault();
            if (selectedQueue == null)
            {
                throw new Exception(string.Format("QueueID: {0}, not found", queueID));
            }


            var request = new DispatchExecuteRequest
            {
                WorkflowClassAssembly = "Aruba.Workflow.Notifications",
                WorkflowClassName = "Aruba.Workflow.Notifications.Notifications.WFSendNotification",
                IsVolatile = sendNotificationDTO.ChannelID == (int)DeliveryChannels.Push,
                Value = sendNotificationDTO,
                QueueName = selectedQueue.QueueName
            };

            var wf = executeWorkflow(request);
            if (wf.Success)
            {
                _model.UpdateDeliveryDataQueueInfo(
                    sendNotificationDTO.DeliveryDataID.Value,
                    wf.MessageId.GetValueOrDefault(-1));
            }
        }
    }
}
