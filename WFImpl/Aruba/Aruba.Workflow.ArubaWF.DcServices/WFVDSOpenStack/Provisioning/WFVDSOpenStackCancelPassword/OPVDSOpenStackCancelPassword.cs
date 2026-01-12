using System;
using System.Collections.Generic;
using Aruba.Interfaces.Model;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Interfaces.ReadModel;
using Aruba.ServiceReferences.WsAdminService;
using Aruba.ServiceReferences.CloudWsEndUser;
using System.Transactions;
using Aruba.Business.ReadModel.Enums;
using Aruba.Technorail.DAL;

using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.ArubaWF.DcServices.WFVDSOpenStack
{
    /// <summary>
    /// Cancels passwords stored on db for creation pending requests of cancelled orders
    /// </summary>
    public class OPVDSOpenStackCancelPassword : OperationBase<DTO.VDSOpenStackCancelPasswordParameter, ReadModel.VDSOpenStackCancelPasswordResult, NullWorkflowOperationValidator<DTO.VDSOpenStackCancelPasswordParameter>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }
        public override void Reverse() { }

        public OPVDSOpenStackCancelPassword(DTO.VDSOpenStackCancelPasswordParameter parameter) : base(parameter) { }

        public override void Run()
        {
            try {
                Result = new ReadModel.VDSOpenStackCancelPasswordResult() { Details = new List<ReadModel.VDSOpenStackDeprovisioningResultDetail>() };

                var readModelInterface = new TECHNO_SERV_ReadModelInterface(UserContext);
                var modelInterface = new TECHNO_SERV_ModelInterface(UserContext);

                //retrieve paid servers that have to be processed for deprovisioning
                var pendingsVDS = readModelInterface.GetVDSOpenStackActivatePendingProvisionings_ForCancelledOrders(Parameter.NumMaxRecordsToProvisioning, Parameter.NumMaxRetryProvisioning);

                foreach (var vds in pendingsVDS) {

                    try {

                        modelInterface.SetVDSOpenStackProvisioning_Processed(vds.PendingVDSOpenStackProvisioningId, "This request appears as processed but hasn't been provisioned: its order was cancelled and then Terces field has been cleared and the activation request has been removed from the queue.");

                        Result.Details.Add(new ReadModel.VDSOpenStackDeprovisioningResultDetail() {
                            ServerId = vds.ServerId,
                            Success = true,
                            ProcessAction = $"VDS OpenStack pending request for server id {vds.ServerId} activation has been removed from queue (set as processed but not provisioned) and vm password set by user has been deleted."
                        });
                    }
                    catch (Exception ex) {

                        modelInterface.SetVDSOpenStackProvisioning_LogError(vds.PendingVDSOpenStackProvisioningId, MessageCodesVDSOpenStack.ERR_VDSOPENSTACK_WF_CANCELPASSWORD_DETAIL.AddPar(vds.ServerId, vds.OrderId, ex.Message).Message);

                        Result.Details.Add(new ReadModel.VDSOpenStackDeprovisioningResultDetail() {
                            ServerId = vds.ServerId,
                            Success = false,
                            Error = ex.Message
                        });
                    }
                }
            }
            catch (WorkflowOperationException wex) {
                throw wex;
            }
            catch (Exception e) {
                throw new WorkflowOperationException(MessageCodesVDSOpenStack.ERR_VDSOPENSTACK_WF_CANCELPASSWORD, e);
            }
        }

        #region utils/service
        private string nv(object data) => data?.ToString() ?? "NULL";
        private string nv(DateTime? data) => data?.ToString("yyy-MM-dd HH:mm:ss") ?? "NULL";

        #endregion utils/service
    }
}
