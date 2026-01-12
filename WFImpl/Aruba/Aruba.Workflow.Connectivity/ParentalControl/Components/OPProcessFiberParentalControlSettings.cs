using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Connectivity.Provisioning.Fiber.Common;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Globalization;
using System.Linq;
using DTO = Aruba.Business.DTO;
using Radius = Aruba.Interfaces.Connectivity.Radius;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity
{
    public class OPProcessFiberParentalControlSettings : OperationBase<DTO.ProcessFiberParentalControlSettingsParameter, ReadModel.ProcessFiberParentalControlSettingsResult, NullWorkflowOperationValidator<DTO.ProcessFiberParentalControlSettingsParameter>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return false; } }

        public OPProcessFiberParentalControlSettings(DTO.ProcessFiberParentalControlSettingsParameter parameter) : base(parameter) { }

        private DELIVERY_ReadModelInterface deliveryReadModelInterface;
        private DELIVERY_ModelInterface deliveryModelInterface;

        private readonly Radius.ApiClient radiusApiClient = new Radius.ApiClient();

        public override void Run()
        {
            deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);
            deliveryModelInterface = new DELIVERY_ModelInterface(UserContext);

            Result = new ReadModel.ProcessFiberParentalControlSettingsResult
            {
                Details = new List<ReadModel.ProcessFiberParentalControlSettingProcessingResult>()
            };

            List<ReadModel.FiberServiceParentalControlSettingToProcess> settingsToProcess = null;
            var processingResults = new List<ProcessingResult>();
            try
            {
                settingsToProcess = GetSettingsToProcess();

                foreach (ReadModel.FiberServiceParentalControlSettingToProcess setting in settingsToProcess)
                {
                    ProcessingResult processingResult = ProcessSetting(setting);
                    processingResults.Add(processingResult);
                }
            }
            catch (WorkflowOperationException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_PARENTALCONTROL_SETTINGSPROCESSING_PROCESSINGFAILURE, ex);
            }
            finally
            {
                Result.Details = processingResults.OrderBy(result => result.IsSuccess).Select(result => result.ToWorkflowResult()).ToList();
                Result.ToProcess = settingsToProcess?.Count ?? 0;
                Result.Processed = processingResults.Count(result => result.IsSuccess);
                Result.Failed = processingResults.Count(result => !result.IsSuccess);
            }

            if (processingResults.Any(result => !result.IsSuccess))
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_PARENTALCONTROL_SETTINGSPROCESSING_PROCESSINGINCOMPLETE);
            }
        }

        private List<ReadModel.FiberServiceParentalControlSettingToProcess> GetSettingsToProcess()
        {
            if (Parameter.ServiceId.HasValue)
            {
                if (!Parameter.SettingId.HasValue) return new List<ReadModel.FiberServiceParentalControlSettingToProcess>();

                ReadModel.FiberServiceParentalControlSetting setting = deliveryReadModelInterface.GetFiberServiceParentalControlSetting(Parameter.ServiceId.Value);

                if (setting?.SettingId != Parameter.SettingId.Value)
                {
                    throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PARENTALCONTROL_SETTINGSPROCESSING_INPUTNOTVALID);
                }

                return new List<ReadModel.FiberServiceParentalControlSettingToProcess>
                {
                    new ReadModel.FiberServiceParentalControlSettingToProcess
                    {
                        SettingId = Parameter.SettingId.Value,
                        ServiceId = Parameter.ServiceId.Value,
                        ProcessingId = null
                    }
                };
            }

            TimeSpan processingDelay;
            if (!TimeSpan.TryParse(ConfigurationManager.AppSettings.Get("Fiber.ParentalControl.SettingProcessingMinimalDelay"), CultureInfo.InvariantCulture, out processingDelay))
            {
                processingDelay = TimeSpan.Zero;
            }

            DateTime requestedBeforeUtc = DateTime.UtcNow.Subtract(processingDelay);

            return deliveryReadModelInterface.GetFiberServiceParentalControlSettingsToProcess(requestedBeforeUtc);
        }

        private ProcessingResult ProcessSetting(ReadModel.FiberServiceParentalControlSettingToProcess setting)
        {
            var result = new ProcessingResult
            {
                ProcessedSetting = setting,
                ParentalControlStatus = DTO.Enums.ServiceStatus.Provisioning
            };

            ReadModel.FiberServiceParentalControlSettingProcessingData processingData = null;
            try
            {
                processingData = GetProcessingData(setting);

                if (processingData.ConnectivityStatus != ReadModel.Enums.ConnectivityServiceStatus.Deactivated)
                {
                    result.RadiusApiResult = UpdateRadius(processingData);
                    result.RadiusApiResult.EnsureSuccess();
                }
            }
            catch (WorkflowOperationException ex)
            {
                result.AddError(ex.MessageCode, ex.SystemException);
            }
            catch (Exception ex)
            {
                result.AddError(MessageCodesConnectivity.ERR_CONNECTIVITY_PARENTALCONTROL_SETTINGSPROCESSING_OPERATIONFAILURE, ex);
            }

            if (result.IsSuccess)
            {
                result.ParentalControlStatus = processingData.DnsServerId.HasValue ? DTO.Enums.ServiceStatus.Active : DTO.Enums.ServiceStatus.NotActive;
            }

            if (processingData != null) // when processingData is not present then it means that this processing attempt is no longer valid
            {
                SaveProcessingResult(result);
            }

            return result;
        }

        private ReadModel.FiberServiceParentalControlSettingProcessingData GetProcessingData(ReadModel.FiberServiceParentalControlSettingToProcess setting)
        {
            ReadModel.FiberServiceParentalControlSettingProcessingData processingData = deliveryReadModelInterface.GetFiberServiceParentalControlSettingProcessingData(setting.SettingId, setting.ProcessingId);

            if (processingData == null)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_PARENTALCONTROL_SETTINGSPROCESSING_ATTEMPTNOTVALID);
            }

            return processingData;
        }

        private Radius.ApiResult UpdateRadius(ReadModel.FiberServiceParentalControlSettingProcessingData processingData)
        {
            Radius.ApiResult result;

            if (processingData.DnsServerId.HasValue)
            {
                result = radiusApiClient.SetDefaultDns(processingData.RadiusUserName, primaryIpv4Address: processingData.PrimaryIpv4Address, secondaryIpv4Address: processingData.SecondaryIpv4Address,
                    primaryIpv6Address: processingData.PrimaryIpv6Address, secondaryIpv6Address: processingData.SecondaryIpv6Address);
            }
            else
            {
                result = radiusApiClient.ResetDefaultDns(processingData.RadiusUserName);
            }

            return result;
        }

        private void SaveProcessingResult(ProcessingResult result)
        {
            bool? isValid = null;
            try
            {
                isValid = deliveryModelInterface.SetFiberServiceParentalControlSettingProcessingResult(result.ProcessedSetting.SettingId, result.ProcessedSetting.ProcessingId,
                    result.ParentalControlStatus, result.IsSuccess, result.ProcessingDetails, result.RadiusApiResult?.RequestPayload, result.RadiusApiResult?.ResponsePayload);
            }
            catch (Exception ex)
            {
                result.AddError(MessageCodesConnectivity.ERR_CONNECTIVITY_PARENTALCONTROL_SETTINGSPROCESSING_RESULTSAVEFAILURE, ex);
            }

            if (isValid == false)
            {
                result.AddError(MessageCodesConnectivity.ERR_CONNECTIVITY_PARENTALCONTROL_SETTINGSPROCESSING_ATTEMPTNOTVALID);
            }
        }

        public override void Reverse()
        {
        }

        private class ProcessingResult
        {
            private readonly List<string> errors = new List<string>();

            public ReadModel.FiberServiceParentalControlSettingToProcess ProcessedSetting { get; set; }
            public DTO.Enums.ServiceStatus ParentalControlStatus { get; set; }
            public Radius.ApiResult RadiusApiResult { get; set; }

            public bool IsSuccess => errors.Count == 0;
            public string ProcessingDetails => !IsSuccess ? string.Join(" ", errors) : null;

            public void AddError(MessageCode errorCode, Exception exception = null) => errors.Add(ProcessingErrorUtility.GetDescription(errorCode, exception));

            public ReadModel.ProcessFiberParentalControlSettingProcessingResult ToWorkflowResult() => new ReadModel.ProcessFiberParentalControlSettingProcessingResult
            {
                SettingId = ProcessedSetting.SettingId,
                ServiceId = ProcessedSetting.ServiceId,
                Details = IsSuccess ? "OK" : $"ERROR: {ProcessingDetails}"
            };
        }
    }
}