using Aruba.Business.DTO;
using Aruba.Business.ReadModel.Enums;
using Aruba.Business.ReadModel.SDN;
using Aruba.Interfaces.Common;
using Aruba.Interfaces.Helpers.SDN;
using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Model = Aruba.Interfaces.Model;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.ArubaWF.DcServices.MyDatacenter
{
    public class OPMyDatacenterSWAASDeleteVirtualNetwork : OperationBase<MyDatacenterSWAASDeleteVirtualNetworkParameter, DeleteSwaasVirtualNetworkResponse, NullWorkflowOperationValidator<MyDatacenterSWAASDeleteVirtualNetworkParameter>>
    {

        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public OPMyDatacenterSWAASDeleteVirtualNetwork(MyDatacenterSWAASDeleteVirtualNetworkParameter parameter) : base(parameter)
        {
        }

        public override void Reverse()
        {
        }

        public override void Run()
        {
            //var operationId = new ReadModel.SDN.SDNOperationResult();
            var readModel = new TECHNO_SERV_ReadModelInterface(UserContext);
            var model = new TECHNO_SERV_ModelInterface(UserContext);
            var currentSwitch = readModel.GetDedicatedServerSwitchDetails(Parameter.IdSwitch);

            if (currentSwitch == null)
            {
                throw new WorkflowOperationException(MessageCodesMyDatacenter.ERR_MYDC_SERVICE_INACTIVE.AddPar(new string[] { Parameter.IdSwitch.ToString(), ReadModel.Enums.MyDatacenterModuleType.Switch.ToString() }));
            }
            else if (currentSwitch.Staccato)
            {
                throw new WorkflowOperationException(MessageCodesMyDatacenter.ERR_MYDC_SERVICE_SUSPENDED);
            }

            //get ensure that vn match owner and exists
            var currentVirtualNetwork = readModel.GetSWAASVirtualNetwork(Parameter.IdSwitch, Parameter.IdVirtualNetwork, currentSwitch.SwaasUsername);

            if (currentVirtualNetwork != null)
            {
                var statusActive = new List<SDNResourceStatus> { SDNResourceStatus.Activating, SDNResourceStatus.Deactivating, SDNResourceStatus.Active, SDNResourceStatus.ActivationFinalization, SDNResourceStatus.DeactivationFinalization };
                if(currentVirtualNetwork.Resources.Where(x => statusActive.Contains(x.Status)).Count() == 0)
                {
                    currentVirtualNetwork = readModel.GetSWAASVirtualNetwork(Parameter.IdSwitch, Parameter.IdVirtualNetwork, currentSwitch.SwaasUsername);
                    Result = model.DeleteSwaasVirtualNetwork(Parameter.IdVirtualNetwork, currentSwitch.SwaasUsername);
                    if (string.IsNullOrEmpty(Result.OperationId.OperationId))
                    {
                        throw new Exception(Result.Error.ErrorInfo);
                    }
                }
                else
                {
                    //1 or more resources were not deleted
                    Result = new DeleteSwaasVirtualNetworkResponse()
                    {
                        Error = new SDNError()
                        {
                            Detail = MessageCodesMyDatacenter.ERR_MYDC_SWAAS_DELETEVIRTUALNETWORK.AddPar(new string[] { Parameter.IdVirtualNetwork, Parameter.IdSwitch.ToString() }).Code
                            //update with new code below
                            //Detail = MessageCodesMyDatacenter.ERR_MYDC_SWAAS_VIRTUALNETWORKHASRESACTIVE.AddPar(new string[] { Parameter.IdVirtualNetwork, Parameter.IdSwitch.ToString() }).Code
                        },
                        OperationId = new SDNOperationResult() { OperationId = string.Empty }
                    };
                }

            }
            else
            {
                Result = new DeleteSwaasVirtualNetworkResponse ()
                {
                    Error = new SDNError()
                    {
                        Detail = MessageCodesMyDatacenter.ERR_MYDC_SWAAS_VIRTUALNETWORKNOTEXISTS.AddPar(new string[] { Parameter.IdVirtualNetwork, Parameter.IdSwitch.ToString() }).Code
                    },
                    OperationId = new SDNOperationResult() { OperationId = string.Empty }
                };
                
            }



        }
    }
}
