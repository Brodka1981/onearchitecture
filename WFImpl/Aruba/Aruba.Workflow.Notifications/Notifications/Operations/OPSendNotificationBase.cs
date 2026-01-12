using Aruba.Business.Notifications.Model.DeliveryProvider;
using Aruba.Interfaces.DeliveryProvider.Entities;
using Aruba.Interfaces.Notifications.Model;
using Aruba.Workflow.Notifications.Notifications.SendNotificationSupport;
using System;
using DTO = Aruba.Business.Notifications.Model.DTO;
using RM = Aruba.Business.Notifications.Model.ReadModel;

namespace Aruba.Workflow.Notifications.Notifications.Operations
{
    public abstract class OPSendNotificationBase<T> : OperationBase<T, RM.WFSendNotificationResult, NullWorkflowOperationValidator<T>>
        where T : DTO.OPSendNotificationBase
    {
        NOTIFICATIONV2_ModelInterface _model;

        public override bool CanRetry
        {
            get
            {

                if (Parameter.Retries == null)
                {
                    return true;
                }
                if (Parameter.MaxRetries == null)
                {
                    return true;
                }
                return Parameter.Retries + 1 < Parameter.MaxRetries;
            }
        }

        public override bool CanReverse
        {
            get
            {
                return false;
            }
        }

        public OPSendNotificationBase(T parameter) : base(parameter)
        {
        }

        public override void Reverse()
        {
            throw new NotImplementedException();
        }

        public override void Run()
        {
            Result = new RM.WFSendNotificationResult()
            {
                Success = false
            };

            _model = new NOTIFICATIONV2_ModelInterface(UserContext);

            if (HasReachedMaxRetry())
            {
                throw new InvalidOperationException("Max retries reached.");
            }

            var operationsTemplate = GetOperationsTemplate();
            var retries = Parameter.Retries.GetValueOrDefault();

            try
            {
                retries++;

                operationsTemplate.OnBeforeSending(retries);

                var provider = operationsTemplate.CreateDeliveryProvider();

                //sending notification...
                var message = operationsTemplate.CreateMessage();
                var sendResult = provider.Send(message);

                operationsTemplate.ProcessSendResult(sendResult);

                Result.ProviderResponse = sendResult.ProviderResponse;
                if (!sendResult.Success)
                {
                    Result.Errors = sendResult.PrintAllRawErrors();
                    Result.Success = false;
                    throw new DeliveryProviderException(sendResult.Error);
                }

                operationsTemplate.OnAfterSending();
                Result.Success = true;
            }
            catch (DeliveryProviderException dex)
            {
                operationsTemplate.OnErrorSending(
                    deliveryProviderError: dex.DeliveryProviderError,
                    errorMessage: dex.ToString());
                throw;
            }
            catch (Exception ex)
            {
                operationsTemplate.OnErrorSending(
                    deliveryProviderError: null,
                    errorMessage: ex.ToString());
                throw;
            }
        }
        private bool HasReachedMaxRetry()
        {
            if (Parameter.Retries == null)
            {
                return false;
            }
            if (Parameter.MaxRetries == null)
            {
                return false;
            }
            return Parameter.Retries >= Parameter.MaxRetries;
        }
        protected abstract ISendNotificationOperationsEventListener GetOperationsEventListener();

        protected virtual SendNotificationOperations GetOperationsTemplate()
        {
            switch ((DeliveryChannels)Parameter.ChannelID)
            {
                case DeliveryChannels.Email:
                case DeliveryChannels.SMS:
                    return new MailSMSChannelsSendNotificationOperations(
                        model: _model,
                        wfParam: Parameter,
                        eventListener: GetOperationsEventListener());

                case DeliveryChannels.Push:
                    return new PushChannelSendNotificationOperations(
                        model: _model,
                        wfParam: Parameter,
                        eventListener: GetOperationsEventListener());

                default:
                    throw new ArgumentOutOfRangeException(
                        paramName: "ChannelID",
                        message: $"Unsupported channel with Id = {Parameter.ChannelID.ToString()}");

            }
        }
    }
}
