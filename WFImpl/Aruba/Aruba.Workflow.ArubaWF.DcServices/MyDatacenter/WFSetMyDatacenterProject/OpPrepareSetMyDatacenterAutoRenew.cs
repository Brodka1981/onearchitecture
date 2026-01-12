using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using System.Collections.Generic;
using System.Data.Entity;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;


namespace Aruba.Workflow.ArubaWF.DcServices.MyDatacenter
{
    public class OpPrepareSetMyDatacenterAutoRenew : OperationBase<DTO.PostSetMyDatacenterProjectParameter, DTO.SetMyDatacenterAutoRenewParameter, NullWorkflowOperationValidator<DTO.PostSetMyDatacenterProjectParameter>>
    {
        private readonly TECHNO_SERV_ModelInterface _technoServModelInterface;
        private readonly TECHNO_SERV_ReadModelInterface _technoServReadModelInterface;

        public OpPrepareSetMyDatacenterAutoRenew(DTO.PostSetMyDatacenterProjectParameter parameter, TECHNO_SERV_ModelInterface technoServModelInterface,
                                TECHNO_SERV_ReadModelInterface technoServReadModelInterface) : base(parameter)
        {
            _technoServModelInterface = technoServModelInterface;
            _technoServReadModelInterface = technoServReadModelInterface;
        }

        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public override void Reverse()
        {
            //Nothing to do because everything is rolled back by the first step. (OpSetMyDatacenterProject)
        }

        public override void Run()
        {
            Result = null;

            if (Parameter.ProjectId.HasValue)
            {
                //reading project data:
                var projectData = _technoServReadModelInterface.GetMyDataCenterProjectDetails(Parameter.ProjectId.Value);

                //Autorenew update?
                if (projectData.AutoRenew)
                {
                    DTO.Enums.DeviceType projectDeviceType = (DTO.Enums.DeviceType)((int)projectData.DeviceType);

                    //preparing values for autorenew workflow parameter:
                    var opResult = new DTO.SetMyDatacenterAutoRenewParameter()
                    {
                        DeviceId = projectData.DeviceID.Value,
                        DeviceType = projectDeviceType,
                        EnableAutoRenew = true,
                        Modules = new List<DTO.MyDatacenterAutoRenewModule>()
                    };

                    //check if I have modules without autoRenew:
                    int addedModules = 0;
                    foreach (var module in Parameter.ModuleList)
                    {
                        var moduleAutoRenewInfo = _technoServReadModelInterface.GetAutoRenewModule(module.ModuleId, (int)module.ModuleType);
                        if (moduleAutoRenewInfo != null && !moduleAutoRenewInfo.AutoRenew)
                        {
                            //this module doesn't have autorenew activated!
                            DTO.Enums.MyDatacenterAutoRenewModuleType moduleType = (DTO.Enums.MyDatacenterAutoRenewModuleType)((int)module.ModuleType);

                            opResult.Modules.Add(new DTO.MyDatacenterAutoRenewModule()
                            {
                                ModuleID = module.ModuleId,
                                ModuleType = moduleType,
                                FrequencyDuration = projectData.AutoRenewFrequency
                            });

                            addedModules++;
                        }
                    }

                    Result = addedModules > 0 ? opResult : null;

                }
            }
        }
    }
}
