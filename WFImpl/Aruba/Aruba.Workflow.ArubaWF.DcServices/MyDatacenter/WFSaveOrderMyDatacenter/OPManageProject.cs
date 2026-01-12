using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;



namespace Aruba.Workflow.ArubaWF.DcServices.MyDatacenter
{
    public class OPManageProject : OperationBase<DTO.MyDatacenterOrderProjectData, int?, NullWorkflowOperationValidator<DTO.MyDatacenterOrderProjectData>>
    {
        //private readonly TECHNO_COMM_ModelInterface _technoCommModelInterface;
        private readonly TECHNO_SERV_ModelInterface _technoServModelInterface;

        //private readonly TECHNO_COMM_ReadModelInterface _technoCommReadModelInterface;
        private readonly TECHNO_SERV_ReadModelInterface _technoServReadModelInterface;

        //public OPManageProject(DTO.MyDatacenterOrderProjectData parameter, TECHNO_COMM_ModelInterface technoCommModelInterface, TECHNO_SERV_ModelInterface technoServModelInterface,
        //                                                                                TECHNO_COMM_ReadModelInterface technoCommReadModelInterface, TECHNO_SERV_ReadModelInterface technoServReadModelInterface) : base(parameter)
        public OPManageProject(DTO.MyDatacenterOrderProjectData parameter, TECHNO_SERV_ModelInterface technoServModelInterface, TECHNO_SERV_ReadModelInterface technoServReadModelInterface) : base(parameter)
        {
            //_technoCommModelInterface = technoCommModelInterface;
            _technoServModelInterface = technoServModelInterface;

            //_technoCommReadModelInterface = technoCommReadModelInterface;
            _technoServReadModelInterface = technoServReadModelInterface;

        }

        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public override void Reverse()
        {
            //Nothing to do because everything is rolled back by the first step. (OPSaveOrdersServer)
        }

        public override void Run()
        {
            int? result = null;
            try
            {
                if(Parameter != null & Parameter.Modules != null)
                {
                    var renewalOrders = Parameter.Modules.Any(x => x.IsRenewal);

                    if (Parameter.ProjectID.HasValue && !renewalOrders)
                    {
                        //projectID present: add modules to existing
                        var project = _technoServReadModelInterface.GetMyDataCenterProjectDetails(Parameter.ProjectID.Value);
                        if (project != null)
                        {
                            //adding new modules to project:
                            var projectModules = Parameter.Modules.Select(x => new DTO.MyDatacenterModuleIdentifier(x.ModuleId, x.ModuleType)).ToList();
                            _technoServModelInterface.UpdateMyDatacenterProject(UserContext.IDLoginTechnorail.Value, Parameter.ProjectID.Value, project.Name, projectModules);

                            //If Autorenew enabled, setting autorenew:
                            if (project.AutoRenew && project.DeviceID.HasValue && project.DeviceType.HasValue && project.AutoRenewFrequency.HasValue)
                            {
                                foreach (var module in Parameter.Modules)
                                {
                                    SetModuleAutoRenew(module.ModuleId, (int)module.ModuleType, project.DeviceID.Value, (int)project.DeviceType.Value, project.AutoRenewFrequency.Value);
                                }
                            }


                            result = Parameter.ProjectID;

                        }
                        else
                        {
                            throw new WorkflowOperationException(MessageCodesMyDatacenter.ERR_MYDC_PROJECT_NOT_FOUND);
                        }
                    }
                    else if (!string.IsNullOrEmpty(Parameter.ProjectName))
                    {
                        //creating a new project and add all modules to it:
                        var projectModules = Parameter.Modules.Select(x => new DTO.MyDatacenterModuleIdentifier(x.ModuleId, x.ModuleType)).ToList();
                        result = _technoServModelInterface.InsertNewMyDatacenterProject(UserContext.IDLoginTechnorail.Value, Parameter.ProjectName, Parameter.BundleCode, projectModules);
                    }

                    Result = result;
                }
                else
                {
                    Result = null;
                }
            }

            catch (WorkflowOperationException wex)
            {
                throw wex;
            }

            catch (Exception e)
            {
                throw new WorkflowOperationException(MessageCodesDcsOrder.ERR_DCSORDER_SAVEORDER_FAILED)
                {
                    SystemException = e
                };
            }
        }

        private bool SetModuleAutoRenew(int moduleID, int moduleType, int deviceID, int deviceType, int frequencyDuration)
        {
            bool result = false;

            Business.DTO.Enums.ServiceType? serviceType = null;
            switch (moduleType)
            {
                case 1:
                    serviceType = DTO.Enums.ServiceType.DedicatedServer;
                    break;
                case 2:
                    serviceType = DTO.Enums.ServiceType.ServerDedicatiSwitch;
                    break;
                case 3:
                    serviceType = DTO.Enums.ServiceType.ServerDedicatiFirewall;
                    break;
                case 4:
                    serviceType = DTO.Enums.ServiceType.ServerDedicatiCloudBackup;
                    break;
                case 5:
                    serviceType = DTO.Enums.ServiceType.ServerDedicatiBoxStorage;
                    break;

                case 99:
                    serviceType = DTO.Enums.ServiceType.Housing;
                    break;
            }

            if (!serviceType.HasValue)
            {
                //If I don't have type, there's something strange!
                throw new WorkflowOperationException(MessageCodesMyDatacenter.ERR_MYDC_ARTICLEID_MAPPING_NOT_FOUND);
            }

            ServiceReferences.AddebitiService.WebServiceResultOfBoolean resultCba;

            using (var serviceHelper = new Services.AutoRenew.AutoRenewServiceHelper())
            {
                resultCba = serviceHelper.SetOrUpdateServiceCardCba(1,
                        (int)DTO.Enums.ProductFamily.ServerDedicati,
                        (int)serviceType,
                        moduleID,
                        0,
                        deviceID,
                        (int)deviceType,
                        false,
                        ClientIP,
                        null,
                        UserContext.UserName,
                        true);

                if (!resultCba.Success)
                {
                    switch (resultCba.ResultCode)
                    {
                        case -4:
                            throw new WorkflowOperationException(MessageCodesPayment.VLD_PAYMENT_PUTAUTOMATICRENEWAL_EXPIRE_DATE_OUT_OF_RANGE)
                            {
                                SystemException = new Exception(resultCba.ResultMessage)
                            };
                        case -25:
                            //No error: Card Just Set
                            break;
                        default:
                            throw new WorkflowOperationException(MessageCodesPayment.ERR_PAYMENT_PUTAUTOMATICRENEWAL_FAILED)
                            {
                                SystemException = new Exception(string.Format(resultCba.ResultMessage + " ResultCode: {0}", resultCba.ResultMessage))
                            };
                    }
                }
                else
                {
                    _technoServModelInterface.SetAutoRenewFrequencyDurationMyDatacenter((DTO.Enums.MyDatacenterModuleType)moduleType, moduleID, frequencyDuration);
                }
            }

            return result;
        }
    }
}
