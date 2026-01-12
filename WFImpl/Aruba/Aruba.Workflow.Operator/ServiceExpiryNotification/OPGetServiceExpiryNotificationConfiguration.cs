using Aruba.Business.Infrastructure.Model.Enums;
using Aruba.Business.ReadModel;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Operator.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using DTO = Aruba.Business.DTO;

namespace Aruba.Workflow.Operator
{
    public class OPGetServiceExpiryNotificationConfiguration : OperationBase<DTO.ServiceExpiryNotificationRequest, List<DTO.ExpiryWindowWorkflowInfo>, NullWorkflowOperationValidator<DTO.ServiceExpiryNotificationRequest>>
    {
        public OPGetServiceExpiryNotificationConfiguration(DTO.ServiceExpiryNotificationRequest parameter) : base(parameter) { }

        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public override void Run()
        {
            var deliveryReadModelInterface = new DELIVERY_ReadModelInterface(null);
            var configurations = new List<ServiceExpiryConfigurationResult>();

            try
            {
                configurations = deliveryReadModelInterface.GetServiceExpiryNotificationConfiguration().ToList();
            }
            catch (Exception e)
            {
                throw new WorkflowOperationException(MessageCodesServiceExpiry.ERR_SERVICEEXPIRY_GET_CONFIGURATIONS, e);
            }

            var windowsAvailable = new List<DTO.ExpiryWindowWorkflowInfo>();

            foreach(var config in configurations)
            {
                //I skip this window if it has already been executed today
                //I check if it is possible to send a notification on this window today and at this time. If not, skip it.
                if ((config.LastExecutionDate.HasValue && config.LastExecutionDate.Value.Date == DateTime.Today) 
                    || !ServiceExpiryHelper.CheckIfTodayIsAllowed(config.SendOnWeekDays) 
                    || !ServiceExpiryHelper.CheckIfHoursAreAllowed(config.SendBetweenHours))
                {
                    continue;
                }

                var window = new Business.DTO.ExpiryWindowWorkflowInfo()
                {
                    ProductCode = config.ProductCode,
                    ProductType = config.ProductType,
                    ChannelType = config.ChannelType,
                    WindowID = config.WindowID,
                    LanguageCode = config.DefaultLanguageCode,
                    Threshold = config.Threshold,
                    Duration = config.Duration,
                    ServiceDataSourceType = config.ServiceDataSourceType,
                    ServiceDataSourceIdentifier = config.ServiceDataSourceIdentifier,
                    UserDataSourceType = config.UserDataSourceType,
                    UserDataSourceIdentifier = config.UserDataSourceIdentifier
                };

                try
                {
                    window.Recipients = deliveryReadModelInterface.GetServiceExpiryNotificationRecipients(config.ProductCode, config.ChannelType);
                }
                catch (Exception e)
                {
                    throw new WorkflowOperationException(MessageCodesServiceExpiry.ERR_SERVICEEXPIRY_GET_RECIPIENTS, e);
                }

                window.ProductTypeTag = GetProductTypeTag(config.Threshold, (ProductType)config.ProductType);
                windowsAvailable.Add(window);
            }

            Result = windowsAvailable;
        }

        private string GetProductTypeTag (int threshold, ProductType productType)
        {
            switch (productType)
            {
                case ProductType.Credit:
                    return (threshold > 0) ? "PostZeroCredit" : "PreZeroCredit";
                case ProductType.Expiry:
                default:
                    return (threshold > 0) ? "PostExpiry" : "PreExpiry";
            }
        }

        public override void Reverse()
        {
            throw new NotImplementedException();
        }
    }
}
