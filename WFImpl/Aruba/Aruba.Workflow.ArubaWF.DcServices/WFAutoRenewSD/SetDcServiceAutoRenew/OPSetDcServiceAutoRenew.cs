using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using System;
using System.Collections.Generic;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.ArubaWF.DcServices.WFAutoRenewSD
{
    public class OPSetDcServiceAutoRenew : OperationBase<DTO.SetDcServiceAutoRenewParameter, ReadModel.SetDcServiceAutoRenewResult, NullWorkflowOperationValidator<DTO.SetDcServiceAutoRenewParameter>>
    {
        private const string _uniqueContextPattern = "DCS_SAR[ORD:{0}-NOTF:{1}]";

        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public OPSetDcServiceAutoRenew(DTO.SetDcServiceAutoRenewParameter parameter) : base(parameter)
        {            
        }

        private TECHNO_SERV_ModelInterface _technoServModelInterface;
        
        public override void Run()
        {
            try
            {
                _technoServModelInterface = new TECHNO_SERV_ModelInterface(UserContext);                
                var technoServReadModelInterface = new TECHNO_SERV_ReadModelInterface(UserContext);
                var ownerInfo = technoServReadModelInterface.GetDcServiceOwnerInfo((ReadModel.Enums.DcServiceType)Parameter.ServiceType, Parameter.ServiceId);

                if (ownerInfo == null)
                {
                    throw new WorkflowOperationException(MessageCodesDedicatedServer.SET_DCSERVICE_AUTORENEW_OWNERINFO_NOTFOUND);
                }

                Result = new ReadModel.SetDcServiceAutoRenewResult()
                {
                    UserName = ownerInfo.Login,
                    CustomerID = ownerInfo.IdAnagrafica,
                    ServiceID = Parameter.ServiceId,
                    ServiceName = ownerInfo.ServiceName,
                    SendMail = true
                };

                //Check for data null
                if (Parameter.ServiceType == DTO.Enums.DcServiceType.DedicatedServer)
                {
                    var serverInfo = technoServReadModelInterface.GetDedicatedServerDetails(Parameter.ServiceId);                    

                    if ((serverInfo != null && serverInfo.EnableAutoRenew == false && Parameter.EnableAutoRenew == false) || /*Server attivato*/
                        (serverInfo == null && Parameter.EnableAutoRenew == false) /*Server non ancora attivato*/
                      )
                    {
                        Result.Success = false;
                        Result.SendMail = false;
                        return;
                    }
                    else if (serverInfo != null && serverInfo.EnableAutoRenew == Parameter.EnableAutoRenew) /*Conf Rinnovo auto invariata non mando mail*/
                    {
                        Result.SendMail = false;
                    }

                }else if (Parameter.ServiceType == DTO.Enums.DcServiceType.Housing)
                {
                    var serverInfo = technoServReadModelInterface.GetHousingDetails(Parameter.ServiceId);                    

                    if ((serverInfo != null && serverInfo.EnableAutoRenew == false && Parameter.EnableAutoRenew == false) || /*Server attivato*/
                        (serverInfo == null && Parameter.EnableAutoRenew == false) /*Server non ancora attivato*/
                       )
                    {
                        Result.Success = false;
                        Result.SendMail = false;
                        return;
                    }
                    else if (serverInfo != null && serverInfo.EnableAutoRenew == Parameter.EnableAutoRenew) /*Conf Rinnovo auto invariata non mando mail*/
                    {
                        Result.SendMail = false;
                    }
                }

                _technoServModelInterface.BeginTransaction();

                _technoServModelInterface.SetAutoRenewFrequencyDurationDcService(Parameter.ServiceType, Parameter.ServiceId, Parameter.FrequencyDuration);

                Business.DTO.Enums.ServiceType? serviceType = null;
                switch (Parameter.ServiceType)
                {
                    case DTO.Enums.DcServiceType.DedicatedServer:
                        serviceType = DTO.Enums.ServiceType.DedicatedServer;
                        break;
                    case DTO.Enums.DcServiceType.Housing:
                        serviceType = DTO.Enums.ServiceType.Housing;
                        break;                    
                }
                
                if (!serviceType.HasValue)
                {
                    throw new WorkflowOperationException(MessageCodesDedicatedServer.SET_DCSERVICE_AUTORENEW_SERVICETYPE_NOT_ASSIGNED);                    
                }

                // -------------------- Servizio Addebiti -----------------------------------------------------
                //Set Credit Card
                if (Parameter.EnableAutoRenew.HasValue)
                {
                    ServiceReferences.AddebitiService.WebServiceResultOfBoolean resultCba;
                    using (var serviceHelper = new Services.AutoRenew.AutoRenewServiceHelper())
                    {                        
                        resultCba = serviceHelper.SetOrUpdateServiceCardCba(1,
                                (int)DTO.Enums.ProductFamily.ServerDedicati,
                                (int)serviceType.Value,
                                Parameter.ServiceId,
                                0,
                                Parameter.DeviceId.Value,
                                (int)Parameter.DeviceType,
                                false,
                                ClientIP,
                                null,
                                ownerInfo.Login,
                                Parameter.EnableAutoRenew.Value);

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
                        
                    }
                }
                
                _technoServModelInterface.CommitTransaction();
                Result.Success = true;
            }
            catch(Exception)
            {
                Result.Success = false;                                
                _technoServModelInterface.RollbackTransaction();
                throw;
            }
            finally
            {
                if (Result.SendMail)
                {
                    SendMail();
                }
            }

        }

        public override void Reverse()
        {

        }

        private void SendMail()
        {            
            var par = new DTO.SendMailForDcServiceAutoRenewParameter();
            if (Result.Success)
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
            if (!string.IsNullOrWhiteSpace(Parameter.OrderId) && par.NotificationType == DTO.Enums.NotificationType.DcService_AutoRenew_Set_KO)
            {                
                uniqueContextCode = string.Format(_uniqueContextPattern, Parameter.OrderId, ((int)par.NotificationType).ToString());
                var notfReadModelInterface = new NOTF_ReadModelInterface(UserContext);
                var justSentNotification = notfReadModelInterface.ExistsNotificationEventByContextCode(par.NotificationType, uniqueContextCode);
                if (justSentNotification)
                {
                    return;
                }
            }

            par.UserName = Result.UserName;
            par.ServiceId = Parameter.ServiceId;
            par.ServiceType = Parameter.ServiceType;
            par.CustomerID = Result.CustomerID;
            par.UniqueContextCode = uniqueContextCode;

            par.NotificationEventParameters = new List<DTO.PostNotificationEventParameter>()
            {
                new DTO.PostNotificationEventParameter()
                {
                    Name = "SERVICENAME",
                    Value = Result.ServiceName
                },
                new DTO.PostNotificationEventParameter()
                {
                    Name = "ANNOCOPYRIGHT",
                    Value = DateTime.Today.Year.ToString()
                }
            };

            ExecuteWorkflowAsync<DTO.SendMailForDcServiceAutoRenewParameter>("Aruba.Workflow.ArubaWF.DcServices", "Aruba.Workflow.ArubaWF.DcServices.WFAutoRenewSD.WFSendMailForDcServiceAutoRenew", par);
        }

    }
}
