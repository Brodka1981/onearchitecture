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
using System.Threading.Tasks;
using Model = Aruba.Interfaces.Model;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.ArubaWF.DcServices.MyDatacenter
{
    public class OPMyDatacenterSWAASUpdateVirtualNetworkFriendlyName : OperationBase<MyDatacenterSWAASPutVirtualNetworkFriendlyName, PutSwaasVirtualNetworkFriendlyNameResponse, NullWorkflowOperationValidator<MyDatacenterSWAASPutVirtualNetworkFriendlyName>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public OPMyDatacenterSWAASUpdateVirtualNetworkFriendlyName(MyDatacenterSWAASPutVirtualNetworkFriendlyName parameter) : base(parameter)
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

            var currentVirtualNetwork = readModel.GetSWAASVirtualNetwork(Parameter.IdSwitch, Parameter.IdVirtualNetwork, currentSwitch.SwaasUsername);
            
            if (currentVirtualNetwork != null && currentVirtualNetwork.Network.Status == SDNVirtualNetworkStatus.Active)
            {
                var virtualNetworks = readModel.GetSWAASVirtualNetworks(currentSwitch.SwaasUsername);
                virtualNetworks = virtualNetworks.Where(x => x.Status != SDNVirtualNetworkStatus.ActivationFailed).ToList();
                if (virtualNetworks.Count(x => x.FriendlyName.Equals(Parameter.FriendlyName)) > 0)
                {
                    Result = new PutSwaasVirtualNetworkFriendlyNameResponse()
                    {
                        Error = new SDNError() { Detail = MessageCodesMyDatacenter.ERR_MYDC_SWAAS_FRIENDLYNAME_ALREADYUSED.AddPar(new string[] { Parameter.FriendlyName, Parameter.IdSwitch.ToString() }).Code }
                        ,
                        OperationId = new SDNOperationResult() { OperationId = string.Empty }
                    };
                }
                else if(Parameter.FriendlyName.Length > 40)
                {
                    Result = new PutSwaasVirtualNetworkFriendlyNameResponse()
                    {
                        Error = new SDNError() { Detail = MessageCodesMyDatacenter.ERR_MYDC_SWAAS_FRIENDLYNAME_LENGTH.Code },
                        OperationId = new SDNOperationResult() { OperationId = string.Empty }
                    };
                }
                else
                {
                    Result = model.PutSwaasVirtualNetworkFriendlyName(Parameter.FriendlyName, Parameter.IdVirtualNetwork, currentSwitch.SwaasUsername);
                }
            }
            else
            {
                Result = new PutSwaasVirtualNetworkFriendlyNameResponse()
                {
                    Error = new SDNError() { 
                        Detail = MessageCodesMyDatacenter.ERR_MYDC_SWAAS_VIRTUALNETWORKNOTEXISTS.AddPar(new string[] { 
                                Parameter.IdVirtualNetwork, 
                                Parameter.IdSwitch.ToString() 
                        }).Code 
                    },
                    OperationId = new SDNOperationResult() { 
                        OperationId = string.Empty 
                    }
                };
            }
        }
    }
}
