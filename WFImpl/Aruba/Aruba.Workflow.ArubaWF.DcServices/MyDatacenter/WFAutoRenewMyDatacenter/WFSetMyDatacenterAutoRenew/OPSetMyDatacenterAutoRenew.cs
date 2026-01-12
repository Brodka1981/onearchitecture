using Aruba.Business.DTO.Enums;
using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Technorail.DAL;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.ArubaWF.DcServices.MyDatacenter
{
    public class OPSetMyDatacenterAutoRenew : OperationBase<DTO.SetMyDatacenterAutoRenewParameter, ReadModel.SetMyDatacenterAutoRenewResult, NullWorkflowOperationValidator<DTO.SetMyDatacenterAutoRenewParameter>>
    {
        private const string _uniqueContextPattern = "DCS_SAR[ORD:{0}-NOTF:{1}]"; //TODO: Cambiare?
        private TECHNO_SERV_ModelInterface _technoServModelInterface;
        private TECHNO_SERV_ReadModelInterface _technoServReadModelInterface;
        private DbContextTransaction _transactionToBeClosed;
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public OPSetMyDatacenterAutoRenew(DTO.SetMyDatacenterAutoRenewParameter parameter) : base(parameter)
        {
            _technoServModelInterface = null;
            _technoServReadModelInterface = null;
            _transactionToBeClosed = null;
        }
        public OPSetMyDatacenterAutoRenew(DTO.SetMyDatacenterAutoRenewParameter parameter, TECHNO_SERV_ModelInterface technoServModelInterface,
                                        TECHNO_SERV_ReadModelInterface technoServReadModelInterface, DbContextTransaction transactionToBeClosed) : base(parameter)
        {
            _technoServModelInterface = technoServModelInterface;
            _technoServReadModelInterface = technoServReadModelInterface;
            _transactionToBeClosed = transactionToBeClosed;
        }


        public override void Run()
        {
            try
            {
                InitializeInterfacesAndTransaction();

                Result = new ReadModel.SetMyDatacenterAutoRenewResult();

                if(Parameter.Modules.Count > 0)
                {
                    ValidateInputParameters(Parameter);

                    List<ReadModel.MyDatacenterModuleOwnerInfo> modulesData = new List<ReadModel.MyDatacenterModuleOwnerInfo>();


                    foreach (var module in Parameter.Modules)
                    {
                        //I need to remove the frequencyDuration, when I'm disabling the autoRenew   
                        if (Parameter.EnableAutoRenew.HasValue && !Parameter.EnableAutoRenew.Value)
                        {
                            module.FrequencyDuration = null;
                        }
                        var moduleInfo = _technoServReadModelInterface.GetMyDatacenterModuleOwnerInfo(module.ModuleType, module.ModuleID);

                        if (moduleInfo == null)
                        {
                            throw new WorkflowOperationException(MessageCodesMyDatacenter.ERR_MYDC_AUTORENEW_OWNERINFO_NOTFOUND);
                        }


                        var moduleType = (ReadModel.Enums.MyDatacenterModuleType)((int)module.ModuleType);

                        var resultData = new ReadModel.SetMyDatacenterAutoRenewItemResult()
                        {
                            UserName = moduleInfo.Login,
                            CustomerID = moduleInfo.IdAnagrafica,
                            ModuleID = module.ModuleID,
                            ModuleName = moduleInfo.ModuleName,
                            ModuleType = moduleType,

                            Success = false
                        };

                        bool updateFrequencyNeeded = moduleInfo.AutoRenewFrequency == module.FrequencyDuration ? false : true;

                        if (!moduleInfo.AutoRenew == false && Parameter.EnableAutoRenew == false)
                        {
                            resultData.Success = false;
                            Result.SendMail = false;
                        }
                        else if (moduleInfo.AutoRenew == Parameter.EnableAutoRenew) /*Conf Rinnovo auto invariata non mando mail*/
                        {
                            Result.SendMail = false;
                        }

                        if (updateFrequencyNeeded)
                        {
                            _technoServModelInterface.SetAutoRenewFrequencyDurationMyDatacenter((MyDatacenterModuleType)moduleInfo.ModuleType, moduleInfo.ModuleID, module.FrequencyDuration);
                        }

                        if (Parameter.EnableAutoRenew.HasValue)
                        {
                            ServiceReferences.AddebitiService.WebServiceResultOfBoolean resultCba;
                            Business.DTO.Enums.ServiceType? serviceType = null;
                            switch (moduleInfo.ModuleType)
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

                            if (!serviceType.HasValue && moduleInfo.ModuleType != (int)DTO.Enums.MyDatacenterAutoRenewModuleType.Project)
                            {
                                //If I don't have type, there's something strange!
                                throw new WorkflowOperationException(MessageCodesMyDatacenter.ERR_MYDC_ARTICLEID_MAPPING_NOT_FOUND);
                            }

                            if (!Parameter.DeviceId.HasValue || !Parameter.DeviceType.HasValue)
                            {
                                var saa = _technoServReadModelInterface.GetServizioAddebitoAutomaticoByIDServices((int)serviceType, module.ModuleID.ToString()).FirstOrDefault();
                                if (saa != null) {
                                    Parameter.DeviceId = Parameter.DeviceId ?? saa.DeviceID;
                                    Parameter.DeviceType = Parameter.DeviceType ?? (DeviceType) saa.DeviceType;
                                }
                            }

                            //I need to have deviceID because it's needed to SetOrUpdateServiceCardCba function
                            if (moduleInfo.ModuleType != (int)DTO.Enums.MyDatacenterAutoRenewModuleType.Project && Parameter.DeviceId.HasValue) 
                            {
                                using (var serviceHelper = new Services.AutoRenew.AutoRenewServiceHelper())
                                {
                                    resultCba = serviceHelper.SetOrUpdateServiceCardCba(1,
                                            (int)DTO.Enums.ProductFamily.ServerDedicati,
                                            (int)serviceType,
                                            module.ModuleID,
                                            0,
                                            Parameter.DeviceId.Value,
                                            (int)Parameter.DeviceType,
                                            false,
                                            ClientIP,
                                            null,
                                            string.IsNullOrEmpty(moduleInfo.CloudDcsUsername) ? moduleInfo.Login /*login aruba*/ : moduleInfo.CloudDcsUsername /*login cloud*/,
                                            Parameter.EnableAutoRenew.Value,
                                            false,
                                            string.IsNullOrEmpty(moduleInfo.CloudDcsUsername) ? 0 : 4 //login aruba=0 | login cloud=4
                                            );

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
                                        if (Result.SendMail)
                                        {
                                            //SendMail(module);
                                        }

                                    }

                                    //TODO: Gestire come disabilitare il rinnovo sul progetto.
                                    if (Parameter.DisableAction != null && Parameter.EnableAutoRenew.Value == false)
                                    {
                                        //retrieving serviceProjects:
                                        var serviceProjects = _technoServReadModelInterface.GetServiceDatacenters(moduleInfo.ModuleID, (ReadModel.Enums.MyDatacenterModuleType)moduleInfo.ModuleType);
                                        var autoRenewProjects = serviceProjects.Where(x => x.AutoRenewEnabled);
                                        bool deletingActionStatus = false;

                                        switch (Parameter.DisableAction.Value)
                                        {
                                            case MyDatacenterDisableAutoRenewProjectAction.RemoveServiceFromProjects:
                                                //Rimuove servizio da tutti i progetti che hanno autorinnovoAttivo in cui sono contenuti i moduli.
                                                foreach (var project in autoRenewProjects) 
                                                { 
                                                    deletingActionStatus = _technoServModelInterface.DeleteMyDatacenterProjectModule(moduleInfo.IdLogin, project.ProjectId, moduleInfo.ModuleID, moduleInfo.ModuleType);
                                                };
                                                
                                                break;
                                            
                                            case MyDatacenterDisableAutoRenewProjectAction.DisableAutoRenewFromProjectsAndService:
                                                //Rimuove autorinnovo a tutti i progetti associati con autorinnovo attivo
                                                foreach(var project in autoRenewProjects)
                                                {
                                                    _technoServModelInterface.SetMyDatacenterProjectAutoRenew(project.ProjectId, false, null, null);
                                                }

                                                deletingActionStatus = true;

                                                break;
                                        }
                                    }
                                }
                            }
                            else if (moduleInfo.ModuleType == (int)DTO.Enums.MyDatacenterAutoRenewModuleType.Project)
                            {
                                if (Parameter.EnableAutoRenew.Value)
                                {
                                    _technoServModelInterface.SetMyDatacenterProjectAutoRenew(moduleInfo.ModuleID, true, Parameter.DeviceId, Parameter.DeviceType);
                                }
                                else
                                {
                                    _technoServModelInterface.SetMyDatacenterProjectAutoRenew(moduleInfo.ModuleID, false, null, null);
                                }
                            }
                        }
                    }

                }

                CommitTransaction();

                Result.Success = true;
            }
            catch (Exception)
            {
                Result.Success = false;

                //If _transactionToBeClose is populated, the transaction will be rolled back by previous operation
                if (_transactionToBeClosed == null)
                {
                    _technoServModelInterface.RollbackTransaction();
                }

                throw;
            }

        }

        public override void Reverse()
        {

        }

        private void ValidateInputParameters(DTO.SetMyDatacenterAutoRenewParameter par)
        {
            //Check if there's more than one project:
            var prjModulesNum = par.Modules.Where(x => x.ModuleType == DTO.Enums.MyDatacenterAutoRenewModuleType.Project).Count();

            if (prjModulesNum > 1)
            {
                throw new WorkflowOperationException(MessageCodesMyDatacenter.ERR_MYDC_INVALID_AUTORENEW_INPUT_DATA);
            }

            if (par.EnableAutoRenew.HasValue)
            {
                if ((!par.DeviceId.HasValue || !par.DeviceType.HasValue || par.Modules.Any(x => !x.FrequencyDuration.HasValue)) && par.EnableAutoRenew.Value)
                {
                    //cannot set an AutoRenew without the DeviceID, DeviceType and FrequencyDuration values
                    throw new WorkflowOperationException(MessageCodesMyDatacenter.ERR_MYDC_INVALID_AUTORENEW_INPUT_DATA);
                }
            }
        }

        private void SendMail(DTO.MyDatacenterAutoRenewModule module)
        {
            foreach (var result in Result.Items)
            {
                var par = new DTO.SendMailForMyDatacenterAutoRenewParameter();
                //*************************************************
                //TODO: Change NOTIFICATION TYPE and fix procedure
                //*************************************************
                if (result.Success)
                {
                    if (Parameter.EnableAutoRenew.HasValue)
                    {
                        if (Parameter.EnableAutoRenew.Value)
                            par.NotificationType = DTO.Enums.NotificationType.DcService_AutoRenew_Set_OK;
                        else
                            par.NotificationType = DTO.Enums.NotificationType.DcService_AutoRenew_UnSet_OK;
                    }
                    else
                    {
                        par.NotificationType = DTO.Enums.NotificationType.DcService_AutoRenew_Set_KO;
                    }
                }
                else
                {
                    par.NotificationType = DTO.Enums.NotificationType.DcService_AutoRenew_Set_KO;
                }

                //Check if mail of fail to set is just sent for this order
                //Only FW After payment send OrderId
                string uniqueContextCode = null;
                if (!string.IsNullOrWhiteSpace(Parameter.MultiOrderID) && par.NotificationType == DTO.Enums.NotificationType.DcService_AutoRenew_Set_KO)
                {
                    uniqueContextCode = string.Format(_uniqueContextPattern, Parameter.MultiOrderID, ((int)par.NotificationType).ToString());
                    var notfReadModelInterface = new NOTF_ReadModelInterface(UserContext);
                    var justSentNotification = notfReadModelInterface.ExistsNotificationEventByContextCode(par.NotificationType, uniqueContextCode);
                    if (justSentNotification)
                    {
                        return;
                    }
                }

                par.UserName = result.UserName;
                par.ServiceId = module.ModuleID;
                par.MyDcRenewType = module.ModuleType;
                par.CustomerID = result.CustomerID;
                par.UniqueContextCode = uniqueContextCode;

                par.NotificationEventParameters = new List<DTO.PostNotificationEventParameter>()
            {
                new DTO.PostNotificationEventParameter()
                {
                    Name = "SERVICENAME",
                    Value = result.ModuleName
                },
                new DTO.PostNotificationEventParameter()
                {
                    Name = "ANNOCOPYRIGHT",
                    Value = DateTime.Today.Year.ToString()
                }
            };

                //TODO: Workflow!
                ExecuteWorkflowAsync<DTO.SendMailForMyDatacenterAutoRenewParameter>("Aruba.Workflow.ArubaWF.DcServices", "Aruba.Workflow.ArubaWF.DcServices.WFAutoRenewSD.WFSendMailForMyDatacenterAutoRenew", par);
            }

        }

        #region Private Functions

        /// <summary>
        /// Initialize modelIterfaces if not already done by constructor
        /// </summary>
        private void InitializeInterfacesAndTransaction()
        {
            ArubaTechnorailDAL dalTechnorail = new ArubaTechnorailDAL();
            //DbContextTransaction technorailTransaction = dalTechnorail.ArubaTechnorailContext.Database.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            if (_technoServModelInterface == null) _technoServModelInterface = new TECHNO_SERV_ModelInterface(UserContext, dalTechnorail);
            if (_technoServReadModelInterface == null) _technoServReadModelInterface = new TECHNO_SERV_ReadModelInterface(UserContext, dalTechnorail);

            //If _transactionToBeClosed is populated, the transaction is passed to the operation from constructor => no need to begin a new one
            if (_transactionToBeClosed == null)
            {
                _technoServModelInterface.BeginTransaction();
            }
        }

        /// <summary>
        /// Commit and closes the current transaction
        /// </summary>
        private void CommitTransaction()
        {
            //if _transactionToBeClosed is populated, then I close that transaction
            if (_transactionToBeClosed != null)
            {
                _transactionToBeClosed.Commit();
                _transactionToBeClosed.Dispose();
            }
            else
            {
                //otherwise I close the normal transaction
                _technoServModelInterface.CommitTransaction();
            }

        }

        #endregion Private Functions
    }
}
