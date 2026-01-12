using System;
using Aruba.Interfaces.Model;
using Aruba.MessageBrokerSystem.Entities;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;
using Aruba.Interfaces.ReadModel;

namespace Aruba.Workflow.ArubaWF.DcServices.WFVDSOpenStack
{
    public class OPVDSOpenStackStartServer : OperationBase<DTO.VDSOpenStackStartServerParameter, ReadModel.VDSOpenStackStartServerResult, NullWorkflowOperationValidator<DTO.VDSOpenStackStartServerParameter>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public OPVDSOpenStackStartServer(DTO.VDSOpenStackStartServerParameter parameter) : base(parameter) { }

        public override void Run()
        {
            try
            {
                var technoServReadModelInterface = new TECHNO_SERV_ReadModelInterface(UserContext);
                var technoServModelInterface = new TECHNO_SERV_ModelInterface(UserContext);

                var vdsDetails = technoServReadModelInterface.GetValidVDSOpenStackServerDetails(Parameter.ServerId);

                try {
                    var result = technoServModelInterface.StartCloudVDSOpenStackServer(vdsDetails.CloudServerId.Value, vdsDetails.CloudUserId, vdsDetails.CloudUsername, null, null, ClientIP);

                    if (result) {
                        Result = new ReadModel.VDSOpenStackStartServerResult
                        {
                            ServerId = Parameter.ServerId,
                            ProcessAction = "SERVER STARTED ON CLOUD",
                            Success = true
                        };
                    }
                    else {
                        throw new Exception("SERVER NOT STARTED ON CLOUD: API RETURNED SUCCESS BUT SOME CONDITION HAS OCCURRED"); 
                    }
                }
                catch (WorkflowOperationException wex) {

                    if(wex.MessageCode.Code == MessageCodesVDSOpenStack.ERR_CLOUD_START_SERVER_ALREADY_RUNNING.Code || wex.MessageCode.Code == MessageCodesVDSOpenStack.ERR_CLOUD_START_SERVER_ALREADY_ENQUEUED.Code) {

                        if(wex.MessageCode.Code == MessageCodesVDSOpenStack.ERR_CLOUD_START_SERVER_ALREADY_RUNNING.Code) {
                            //check if a stopping job was launched before the current start (the status of the server could be running yet and so the cloud api returns exception code 15 ("server status doesn't allow the current operation")
                            var cloudStatus = technoServReadModelInterface.GetCloudVDSOpenStackJobStatus(Parameter.ServerId, ReadModel.Enums.VDSOpenStackJobType.ServerStop, vdsDetails.CloudUserId.Value, vdsDetails.CloudUsername, ClientIP);
                            if(cloudStatus != null && cloudStatus.JobStatus == ReadModel.Enums.VDSOpenStackJobStatus.Running) {
                                throw new WorkflowOperationException(MessageCodesVDSOpenStack.ERR_CLOUD_START_SERVER_STOPPINGJOB_ALREADY_ENQUEUED.AddPar(Parameter.ServerId, "Operation not allowed, because a shut-off job is already enqueued and running."));
                            }
                        }

                        var status = wex.MessageCode.Code == MessageCodesVDSOpenStack.ERR_CLOUD_START_SERVER_ALREADY_RUNNING.Code ? ReadModel.Enums.VDSOpenStackServerStatus.Running : ReadModel.Enums.VDSOpenStackServerStatus.StartingJobRunning;

                        Result = new ReadModel.VDSOpenStackStartServerResult {
                            ServerId = Parameter.ServerId,
                            ProcessAction = $"SERVER ALREADY STARTED ON CLOUD: {status}",
                            Success = true
                        };
                        return;
                    }

                    throw;
                }
                catch (Exception ex) {

                    Result = new ReadModel.VDSOpenStackStartServerResult {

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
                throw new WorkflowOperationException(MessageCodesVDSOpenStack.ERR_VDSOPENSTACK_WF_STARTSERVER, e);
            }
        }

        public override void Reverse(){}
    }
}
