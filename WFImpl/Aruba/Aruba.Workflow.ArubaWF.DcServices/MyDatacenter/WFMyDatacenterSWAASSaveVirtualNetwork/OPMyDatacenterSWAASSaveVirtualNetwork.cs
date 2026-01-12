using Aruba.Business.DTO;
using Aruba.Business.ReadModel.Enums;
using Aruba.Interfaces.Common;
using Aruba.Interfaces.Helpers.SDN;
using Aruba.Interfaces.ReadModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ReadModel = Aruba.Business.ReadModel;
using Model = Aruba.Interfaces.Model;
using Aruba.Interfaces.Model;
using Aruba.Business.ReadModel.SDN;
using Aruba.MessageBrokerSystem.Entities;

namespace Aruba.Workflow.ArubaWF.DcServices.MyDatacenter
{
    public class OPMyDatacenterSWAASSaveVirtualNetwork : OperationBase<MyDatacenterSWAASPostVirtualNetwork, ReadModel.SDN.PostSwaasVirtualNetworkResponse, NullWorkflowOperationValidator<MyDatacenterSWAASPostVirtualNetwork>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public OPMyDatacenterSWAASSaveVirtualNetwork(MyDatacenterSWAASPostVirtualNetwork parameter) : base(parameter)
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

            try
            {
                if (currentSwitch.SwaasMaxAvailability > 0)
                {
                    var currentVirtualNetworks = readModel.GetSWAASVirtualNetworks(currentSwitch.SwaasUsername);
                    currentVirtualNetworks = currentVirtualNetworks.Where(x => x.Status != SDNVirtualNetworkStatus.ActivationFailed).ToList();
                    if (currentVirtualNetworks.Count() < currentSwitch.SwaasMaxAvailability 
                        & currentVirtualNetworks.Count(x => x.FriendlyName.Equals(Parameter.FriendlyName)) == 0
                        & Parameter.FriendlyName.Length <= 40)
                    {
                        var swaasVirtualNetwork = new MyDatacenterSWAASPostSDNVirtualNetwork()
                        {
                            CallbackUrl = null,
                            FriendlyName = Parameter.FriendlyName,
                            Region = Parameter.Region
                        };
                        Result = model.PostSwaasVirtualnetwork(swaasVirtualNetwork, currentSwitch.SwaasUsername);
                    }
                    else if (Parameter.FriendlyName.Length > 40)
                    {
                        Result = new PostSwaasVirtualNetworkResponse()
                        {
                            Error = new SDNError() { Detail = MessageCodesMyDatacenter.ERR_MYDC_SWAAS_FRIENDLYNAME_LENGTH.Code },
                            OperationId = new SDNOperationResult() { OperationId = string.Empty }
                        };
                    }
                    else
                    {

                        Result = new PostSwaasVirtualNetworkResponse()
                        {
                            Error = new SDNError()
                            {
                                Detail = MessageCodesMyDatacenter.ERR_MYDC_SWAAS_MAXAVAILABILITYREACHED.AddPar(new string[] { Parameter.IdSwitch.ToString() }).Code
                            },
                            OperationId = new SDNOperationResult() { OperationId = string.Empty }
                        };
                        if (currentVirtualNetworks.Count(x => x.FriendlyName.Equals(Parameter.FriendlyName)) != 0)
                        {
                            Result.Error.Detail = MessageCodesMyDatacenter.ERR_MYDC_SWAAS_FRIENDLYNAME_ALREADYUSED.AddPar(new string[] { Parameter.FriendlyName, currentSwitch.Id.ToString() }).Code;
                        }
                    }
                }
                else
                {
                    Result = new PostSwaasVirtualNetworkResponse()
                    {
                        Error = new SDNError()
                        {
                            Detail = MessageCodesMyDatacenter.ERR_MYDC_SWAAS_AVAILABILITY_LT0.AddPar(new string[] { Parameter.IdSwitch.ToString() }).Code
                        },
                        OperationId = new SDNOperationResult() { OperationId = string.Empty }
                    };
                }
            }
            catch (Exception e)
            {
                Result = new PostSwaasVirtualNetworkResponse() { Error = new SDNError() { Detail = e.Message }, OperationId = new SDNOperationResult() { OperationId = string.Empty } };
            }


        }
    }
}
