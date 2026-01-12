using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using System;
using AcsApi = Aruba.Interfaces.Connectivity.Acs;
using DTO = Aruba.Business.DTO.CONNECTIVITY.Acs;
using ReadModel = Aruba.Business.ReadModel.CONNECTIVITY.Acs;

namespace Aruba.Workflow.Connectivity.Acs.Operations
{
    public class OPAcsRouterRunTask : OperationBase<DTO.FiberServiceRouterRunTaskRequest, ReadModel.FiberServiceRouterRunTaskResponse, NullWorkflowOperationValidator<DTO.FiberServiceRouterRunTaskRequest>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return false; } }

        private readonly DELIVERY_ReadModelInterface deliveryReadModelInterface;

        private string deviceId;
        private string vendor;
        private string model;
        private AcsApi.IApiClient acsClient;

        public OPAcsRouterRunTask(DTO.FiberServiceRouterRunTaskRequest parameter) : base(parameter)
        {
            deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);
        }

        public override void Run()
        {
            Result = new ReadModel.FiberServiceRouterRunTaskResponse();

            try
            {
                acsClient = new AcsApi.ApiClient();
                Validate();

                var routerTaskInfo = deliveryReadModelInterface.GetFiberServiceRouterTask(Parameter.TaskCode, vendor, model);
                if (routerTaskInfo == null)
                {
                    throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_FIBERSERVICE_ACS_NO_ROUTERTASK);
                }

                if (Parameter.TaskCode != "RefreshSession")
                {
                    var executeTemplateResult = acsClient.ExecuteTemplate(deviceId, routerTaskInfo.AcsTemplateName, routerTaskInfo.AcsTaskName);
                    if (!executeTemplateResult.IsSuccess)
                    {
                        throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_FIBERSERVICE_ACS_EXECUTE_TASK.AddPar(deviceId, routerTaskInfo.AcsTemplateName, routerTaskInfo.AcsTaskName, executeTemplateResult.FaultMessage));
                    }
                }

                //refresh session
                var sessionResult = acsClient.DeviceReprovision(deviceId);
                if (!sessionResult.IsSuccess)
                {
                    throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_FIBERSERVICE_ACS_REFRESH_SESSION.AddPar(deviceId, sessionResult.FaultMessage));
                }
            }
            catch (WorkflowOperationException ex)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_FIBERSERVICE_ACS_RUN_TASK, ex);
            }
        }

        private void Validate()
        {
            var fiberService = deliveryReadModelInterface.GetFiberService(Parameter.ServiceId);
            if (fiberService == null)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_FIBERSERVICE_ACS_INVALIDSERVICEID);
            }

            var checkServiceResult = acsClient.CheckServiceStatus(fiberService.OFServiceId);
            checkServiceResult.EnsureSuccess();

            if (!checkServiceResult.ResultData.IsDevicePresent)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_FIBERSERVICE_ACS_DEVICENOTCONNECTED.AddPar(fiberService.OFServiceId));
            }

            deviceId = checkServiceResult.ResultData.DeviceId;

            var getDeviceResult = acsClient.GetDeviceInfo(deviceId);
            getDeviceResult.EnsureSuccess();

            vendor = getDeviceResult.ResultData.Manufacturer;
            model = getDeviceResult.ResultData.ModelName;

            var taskList = deliveryReadModelInterface.GetFiberServiceRouterTasksByModel(vendor, model);
            if (!taskList.Contains(Parameter.TaskCode))
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_FIBERSERVICE_ACS_INVALIDTASKCODE);
            }
        }

        public override void Reverse()
        {
        }
    }
}
