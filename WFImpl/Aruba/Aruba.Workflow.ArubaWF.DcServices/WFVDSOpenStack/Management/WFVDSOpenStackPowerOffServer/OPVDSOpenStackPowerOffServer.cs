using System;
using Aruba.Interfaces.Model;
using Aruba.MessageBrokerSystem.Entities;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;
using Aruba.Interfaces.ReadModel;

namespace Aruba.Workflow.ArubaWF.DcServices.WFVDSOpenStack
{
    public class OPVDSOpenStackPowerOffServer : OperationBase<DTO.VDSOpenStackPowerOffServerParameter, ReadModel.VDSOpenStackPowerOffServerResult, NullWorkflowOperationValidator<DTO.VDSOpenStackPowerOffServerParameter>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public OPVDSOpenStackPowerOffServer(DTO.VDSOpenStackPowerOffServerParameter parameter) : base(parameter) { }

        public override void Run()
        {
            try
            {
                var technoServReadModelInterface = new TECHNO_SERV_ReadModelInterface(UserContext);
                var technoServModelInterface = new TECHNO_SERV_ModelInterface(UserContext);

                var vdsDetails = technoServReadModelInterface.GetValidVDSOpenStackServerDetails(Parameter.ServerId);
                try {
                    var result = technoServModelInterface.PowerOffCloudVDSOpenStackServer(vdsDetails.CloudServerId.Value, vdsDetails.CloudUserId, vdsDetails.CloudUsername, null, null, ClientIP);

                    if (result) {
                        Result = new ReadModel.VDSOpenStackPowerOffServerResult
                        {
                            ServerId = Parameter.ServerId,
                            ProcessAction = "SERVER POWER-OFF ON CLOUD EXECUTED",
                            Success = true
                        };
                    }
                    else {
                        throw new Exception("POWER-OFF NOT EXECUTED ON CLOUD: API RETURNED SUCCESS BUT SOME CONDITION HAS OCCURRED");
                    }
                }
                catch (WorkflowOperationException wex) {

                    if (wex.MessageCode.Code == MessageCodesVDSOpenStack.ERR_CLOUD_POWEROFF_SERVER_ALREADY_STOPPED.Code || wex.MessageCode.Code == MessageCodesVDSOpenStack.ERR_CLOUD_POWEROFF_SERVER_ALREADY_ENQUEUED.Code) {

                        if (wex.MessageCode.Code == MessageCodesVDSOpenStack.ERR_CLOUD_POWEROFF_SERVER_ALREADY_STOPPED.Code) {
                            //check if a starting job was launched before the current poweroff (the status of the server could be stopped yet and so the cloud api returns exception code 15 ("server status doesn't allow the current operation")
                            var cloudStatus = technoServReadModelInterface.GetCloudVDSOpenStackJobStatus(Parameter.ServerId, ReadModel.Enums.VDSOpenStackJobType.ServerStart, vdsDetails.CloudUserId.Value, vdsDetails.CloudUsername, ClientIP);
                            if (cloudStatus != null && cloudStatus.JobStatus == ReadModel.Enums.VDSOpenStackJobStatus.Running) {
                                throw new WorkflowOperationException(MessageCodesVDSOpenStack.ERR_CLOUD_POWEROFF_SERVER_STARTINGJOB_ALREADY_ENQUEUED.AddPar(Parameter.ServerId, "Operation not allowed, because a starting job is already enqueued and running."));
                            }
                        }

                        var status = wex.MessageCode.Code == MessageCodesVDSOpenStack.ERR_CLOUD_POWEROFF_SERVER_ALREADY_STOPPED.Code ? ReadModel.Enums.VDSOpenStackServerStatus.Running : ReadModel.Enums.VDSOpenStackServerStatus.StartingJobRunning;

                        Result = new ReadModel.VDSOpenStackPowerOffServerResult {
                            ServerId = Parameter.ServerId,
                            ProcessAction = $"SERVER POWER-OFF ALREADY EXECUTED ON CLOUD: {status}",
                            Success = true
                        };
                        return;
                    }

                    throw;
                }
                catch (Exception ex){
                    Result = new ReadModel.VDSOpenStackPowerOffServerResult
                    {
                        ServerId = Parameter.ServerId,
                        Success = false,
                        Error = ex.Message
                    };

                    throw;
                }
            }
            catch (WorkflowOperationException wex) {
                throw wex;
            }
            catch (Exception e) {
                throw new WorkflowOperationException(MessageCodesVDSOpenStack.ERR_VDSOPENSTACK_WF_POWEROFFSERVER, e);
            }
        }

        public override void Reverse(){}
    }
}
