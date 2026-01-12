using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity
{
    public class OPUpdateFiberParentalControlSetting : OperationBase<DTO.UpdateFiberParentalControlSettingRequest, ReadModel.UpdateFiberParentalControlSettingResult, NullWorkflowOperationValidator<DTO.UpdateFiberParentalControlSettingRequest>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return false; } }

        public OPUpdateFiberParentalControlSetting(DTO.UpdateFiberParentalControlSettingRequest parameter) : base(parameter) { }

        private DELIVERY_ReadModelInterface deliveryReadModelInterface;
        private DELIVERY_ModelInterface deliveryModelInterface;

        private DateTime requestedOnUtc;
        private string requestedBy;
        private int serviceId;
        private ReadModel.FiberServiceParentalControlSetting setting;
        private ReadModel.FiberServiceParentalControlDnsServer dnsServer;

        private bool isSettingChanged;

        public override void Run()
        {
            deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);
            deliveryModelInterface = new DELIVERY_ModelInterface(UserContext);

            Result = new ReadModel.UpdateFiberParentalControlSettingResult();

            requestedOnUtc = DateTime.UtcNow;
            requestedBy = Parameter.Operator ?? UserContext.UserName;
            serviceId = Parameter.ServiceId;

            try
            {
                SetProcessingContext();

                if (isSettingChanged || Parameter.ForceUpdate)
                {
                    Result.ParentalControlSettingId = SaveSetting();
                }
            }
            catch (WorkflowOperationException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_PARENTALCONTROL_SETTINGUPDATE_OPERATIONFAILURE, ex);
            }
        }

        private void SetProcessingContext()
        {
            ReadModel.FiberService service = deliveryReadModelInterface.GetFiberService(serviceId);
            if (service.ConnectivityStatus != ReadModel.Enums.ConnectivityServiceStatus.Active)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PARENTALCONTROL_SETTINGUPDATE_FIBERNOTACTIVE);
            }

            setting = deliveryReadModelInterface.GetFiberServiceParentalControlSetting(serviceId);
            if (setting.Status == ReadModel.Enums.ServiceStatuses.Provisioning)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PARENTALCONTROL_SETTINGUPDATE_UPDATEINPROGRESS);
            }

            List<int> requestedFilterIds = Parameter.FilterIds?.Distinct().ToList();
            if (requestedFilterIds?.Count > 0)
            {
                dnsServer = GetMatchingDnsServer(requestedFilterIds);
            }

            isSettingChanged = setting.DnsServerId != dnsServer?.DnsServerId;
        }

        private ReadModel.FiberServiceParentalControlDnsServer GetMatchingDnsServer(List<int> requestedFilterIds)
        {
            List<ReadModel.FiberServiceParentalControlDnsServer> dnsServers = deliveryReadModelInterface.GetFiberServiceParentalControlDnsServers();
            dnsServer = dnsServers.SingleOrDefault(dnsServer => dnsServer.FilterIds.Count == requestedFilterIds.Count && dnsServer.FilterIds.Intersect(requestedFilterIds).Count() == dnsServer.FilterIds.Count);

            if (dnsServer == null)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PARENTALCONTROL_SETTINGUPDATE_DNSSERVERNOTFOUND);
            }

            return dnsServer;
        }

        private int SaveSetting()
        {
            int settingId;
            try
            {
                deliveryModelInterface.BeginTransaction();

                settingId = deliveryModelInterface.AddFiberServiceParentalControlSetting(serviceId, dnsServer?.DnsServerId, DTO.Enums.ServiceStatus.Provisioning, requestedOnUtc, requestedBy);
                deliveryModelInterface.SetFiberServiceParentalControlSettingId(serviceId, settingId);

                deliveryModelInterface.CommitTransaction();
            }
            catch (Exception ex)
            {
                deliveryModelInterface.RollbackTransaction();

                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_PARENTALCONTROL_SETTINGUPDATE_SETTINGSAVEFAILURE, ex);
            }

           return settingId;
        }

        public override void Reverse()
        {
        }
    }
}