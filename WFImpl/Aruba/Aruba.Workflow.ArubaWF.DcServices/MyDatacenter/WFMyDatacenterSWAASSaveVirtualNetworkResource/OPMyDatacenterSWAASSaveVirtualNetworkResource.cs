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
    public class OPMyDatacenterSWAASSaveVirtualNetworkResource : OperationBase<MyDatacenterSWAASPostVirtualNetworkResource, ReadModel.SDN.PostSwaasVirtualNetworkResourceResponse, NullWorkflowOperationValidator<MyDatacenterSWAASPostVirtualNetworkResource>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public OPMyDatacenterSWAASSaveVirtualNetworkResource(MyDatacenterSWAASPostVirtualNetworkResource parameter) : base(parameter)
        {
        }

        public override void Reverse()
        {
        }

        public override void Run()
        {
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

            SDNVirtualNetworkDetailsResponse currentVirtualNetwork = readModel.GetSWAASVirtualNetwork(Parameter.IdSwitch, Parameter.IdVirtualNetwork, currentSwitch.SwaasUsername);

            if (currentVirtualNetwork != null && currentVirtualNetwork.Network.Status == SDNVirtualNetworkStatus.Active)
            {

                //get pod
                //check server
                
                var serviceToConnect = readModel.GetServiceLogin(Parameter.IdServizio, (MyDatacenterModuleType)Parameter.TipoServizio);
                string resourceName = currentSwitch.Name + "_" + Parameter.IdVirtualNetwork + "_" + serviceToConnect.NomeServizio;

                //check univocy of resource name between resources not deactivated and the new one
                var active_resources = currentVirtualNetwork.Resources.Where(x => x.Status != SDNResourceStatus.Deactivated).ToList();
                if (active_resources.Any(x => x.ResourceName == resourceName))
                {
                    Result = new PostSwaasVirtualNetworkResourceResponse()
                    {
                        Error = new SDNError()
                        {
                            Detail = MessageCodesMyDatacenter.ERR_MYDC_SWAAS_RESOURCEFRIENDLYNAME_ALREADYUSED.AddPar(new string[] { currentSwitch.Name, Parameter.IdSwitch.ToString(), Parameter.IdVirtualNetwork }).Code
                        }
                         ,
                        OperationId = new SDNOperationResult()
                        { OperationId = string.Empty }
                    };
                }
                else
                {
                    if (serviceToConnect.IdLogin == UserContext.IDLoginTechnorail)
                    {
                        //edit to handle retry functionality 'cause no idserver is passed
                        var pod = readModel.GetServicePod(Parameter.IdServizio, (MyDatacenterModuleType)Parameter.TipoServizio);

                        if (!string.IsNullOrEmpty(pod))
                        {
                            var switchInfo = readModel.GetServerDedicatoSwitchInfo(serviceToConnect.NomeServizio, Parameter.IdSwitch, Parameter.TipoServizio.ToString());
                            if (string.IsNullOrEmpty(switchInfo.SwitchPort) || string.IsNullOrEmpty(switchInfo.SwitchName))
                            {
                                Result = new PostSwaasVirtualNetworkResourceResponse()
                                {
                                    Error = new SDNError()
                                    {
                                        Detail = MessageCodesMyDatacenter.ERR_MYDC_SWAAS_POSTVIRTUALNETWORK.AddPar(new string[] {Parameter.IdVirtualNetwork,  Parameter.IdSwitch.ToString()}).Code,
                                        //update with new code below
                                        //Detail = MessageCodesMyDatacenter.ERR_MYDC_SWAAS_SWITCHINFOEMPTY.AddPar(new string[] { Parameter.IdServerDedicato.ToString() }).Code
                                    }
                             ,
                                    OperationId = new SDNOperationResult()
                                    { OperationId = string.Empty }
                                };
                            }
                            else
                            {
                                switchInfo.ServiceName = serviceToConnect.NomeServizio;
                                switchInfo.VirtualSwitchName = currentVirtualNetwork.Network.FriendlyName; //Parameter.ResourceName.Split('_').First();
                                Result = model.PostSwaasVirtualnetworkResource(Parameter.IdVirtualNetwork, currentSwitch.SwaasUsername, pod, resourceName, Parameter.TipoServizio.ToString(), switchInfo);
                            }

                        }
                        else
                        {
                            Result = new PostSwaasVirtualNetworkResourceResponse()
                            {
                                Error = new SDNError()
                                {
                                    Detail = MessageCodesMyDatacenter.ERR_MYDC_SWAAS_PODFAILS.AddPar(new string[] { Parameter.IdServizio.ToString() }).Code
                                }
                             ,
                                OperationId = new SDNOperationResult()
                                { OperationId = string.Empty }
                            };
                        }
                    }
                }



            }
            else
            {
                Result = new PostSwaasVirtualNetworkResourceResponse()
                {
                    Error = new SDNError()
                    {
                        Detail = MessageCodesMyDatacenter.ERR_MYDC_SWAAS_VIRTUALNETWORKNOTEXISTS.AddPar(new string[] { Parameter.IdVirtualNetwork, Parameter.IdSwitch.ToString() }).Code
                    }
                         ,
                    OperationId = new SDNOperationResult()
                    { OperationId = string.Empty }
                };
            }
        }
    }
}
