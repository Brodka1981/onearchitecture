using Aruba.Business.ReadModel.Enums;
using Askme = Aruba.Interfaces.Askme;
using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using DTO = Aruba.Business.DTO;
using Aruba.Interfaces.Askme;
using Aruba.Business.ReadModel;

namespace Aruba.Workflow.ArubaWF.WFSupportRequest
{

    //-------AskMe is dismissed and the PAT doesn't support this operation-----------
    //-------------------------------------------------------------------------------
    public class OPPostSupportRequest : OperationBase<DTO.PostSupportRequest, int, NullWorkflowOperationValidator<DTO.PostSupportRequest>>
    {

        //private const string _brandCode = "Aruba";
        //private const int _requestTypeId = 21;
        //private ASKME_ReadModelInterface _askmeReadModelInterface;
        //private ASKME_ModelInterface _askmeModelInterface;
        //private CUST_ReadModelInterface _customerReadModelInterface;
        //private NOTF_ReadModelInterface _notfReadModelInterface;
        //private COMM_ReadModelInterface _commReadModelInterface;

        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public OPPostSupportRequest(DTO.PostSupportRequest parameter) : base(parameter)
        {
        }

        public override void Run()
        {
            //try
            //{
                //_askmeModelInterface = new ASKME_ModelInterface(UserContext);
                //_askmeReadModelInterface = new ASKME_ReadModelInterface(UserContext);
                //_customerReadModelInterface = new CUST_ReadModelInterface(UserContext);
                //_notfReadModelInterface = new NOTF_ReadModelInterface(UserContext);
                //_commReadModelInterface = new COMM_ReadModelInterface(UserContext);

                //var customerInfo = _customerReadModelInterface.GetCustomer(UserContext.CompanyCode, UserContext.UserName, UserContext.SubjectCode);
                //SupportRequestUser supportRequestUser = _askmeReadModelInterface.GetSupportRequestUser(UserContext.UserName);
                //if (supportRequestUser == null)
                //{
                //    try
                //    {
                //        supportRequestUser = _askmeModelInterface.AddContact(UserContext.UserName, customerInfo);
                //    }
                //    catch (Exception ex)
                //    {
                //        throw new WorkflowOperationException(MessageCodesNotification.ERR_ASKMEADDCONTACT_REQUEST_FAILED, ex);
                //    }
                //}

                //int brandID = _commReadModelInterface.GetBrandIdFromCode(_brandCode);
                //int companyID = _customerReadModelInterface.GetCompanyIdByCode(UserContext.CompanyCode);

                //var notificationId = _notfReadModelInterface.GetNotificationID(companyID, brandID, null, null, _requestTypeId);
                //if (notificationId == null)
                //    throw new WorkflowOperationException(MessageCodesNotification.VLD_CONTACT_INVALID_REQUEST_TYPE);

                //var languageId = ConfigurationManager.AppSettings["DefaultCommunicationLanguageID"].ToInt(1);
                //List<int> languageIds = new List<int>();
                //try
                //{
                //    languageIds.Add(_customerReadModelInterface.GetCustomerLanguageId(UserContext.SubjectCode));
                //}
                //catch { }
                //finally
                //{
                //    languageIds.Add(languageId);
                //}

                //var template = _notfReadModelInterface.GetNotificationTemplate(notificationId.Value, languageIds, 1);
                //if (template == null)
                //    throw new WorkflowOperationException(MessageCodesNotification.ERR_NOTIFICATIONTEMPLATE_GET_FAILED);


                //var notification = _notfReadModelInterface.GetNotifications(null, companyID, brandID, null, null, _requestTypeId).FirstOrDefault();
                //if (notification == null)
                //    throw new WorkflowOperationException(MessageCodesNotification.ERR_NOTIFICATION_NOT_EXIST);

                //var notificationParameters = _notfReadModelInterface.GetNotificationParameters(notification.NotificationID);
                //if (notificationParameters == null)
                //    throw new WorkflowOperationException(MessageCodesNotification.ERR_NOTIFICATIONPARAMETERS_NOT_EXIST);

                //Result = _askmeModelInterface.AddSupportRequest(Parameter, supportRequestUser.Id, customerInfo, template, notificationParameters);
            //}
            //catch (AskmeOperationException e)
            //{
            //    throw new WorkflowOperationException(ASKME_ModelInterface.FormatGeneric(MessageCodesAskme.ERR_SUPPORTREQUEST_APICALL_FAILED, e.Message), e);
            //}
            //catch (WorkflowOperationException e)
            //{
            //    throw new WorkflowOperationException(MessageCodesAskme.ERR_SUPPORTREQUEST_ADD_REQUEST_FAILED, e);
            //}
            //catch (Exception e)
            //{
            //    throw new WorkflowOperationException(MessageCodesAskme.ERR_SUPPORTREQUEST_ADD_REQUEST_FAILED, e);
            //}
        }

        public override void Reverse()
        {
        }        
    }
}