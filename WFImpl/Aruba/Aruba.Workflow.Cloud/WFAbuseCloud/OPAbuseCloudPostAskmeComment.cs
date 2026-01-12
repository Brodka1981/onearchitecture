using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using System;
using DTO = Aruba.Business.DTO;

namespace Aruba.Workflow.Cloud
{
    //-------AskMe is dismissed and the PAT doesn't support this operation-----------
    //-------------------------------------------------------------------------------
    public class OPAbuseCloudPostAskmeComment : OperationBase<DTO.AbuseAskmeTicketInsertComment, bool, NullWorkflowOperationValidator<DTO.AbuseAskmeTicketInsertComment>>
    {
        public OPAbuseCloudPostAskmeComment(DTO.AbuseAskmeTicketInsertComment parameter) : base(parameter)
        {
        }

        public override bool CanReverse => false;

        public override bool CanRetry => true;

        public override void Reverse()
        {
            throw new NotImplementedException();
        }

        //private const string CustomerUserName = "7423139@aruba.it";
        //private const string CustomerUserName = "tech.cloud";
        //private const string CustomerSubjectCode = "1020984";
        //private ASKME_ReadModelInterface _askmeReadModelInterface;

        //private ASKME_ModelInterface _askmeModelInterface;
        //private CUST_ReadModelInterface _customerReadModelInterface;
        //private TECHNO_CUST_ReadModelInterface _technoReadModel;
        //private TECHNO_CLOUD_ModelInterface _cloudModel;

        public override void Run()
        {
            //var request = this.Parameter;

            //Result = false;

            //var readModel = new TECHNO_CLOUD_ReadModelInterface(this.UserContext);
            //var segnalazioni = readModel.GetAbuseCloud(new DTO.GetAbuseCloudRequest() { IDSegnalazione = request.AbuseCloud.IDSegnalazione });
            //if (segnalazioni.TotalItems != 1)
            //    throw new WorkflowOperationException(MessageCodesCloud.VLD_CLOUD_ABUSE_SEND_MAIL_ID_SEGNALAZIONE_NOT_VALID);

            //var segnalazione = segnalazioni.Items[0];

            //if (!segnalazione.AskmeTicketID.HasValue)
            //    throw new WorkflowOperationException(MessageCodesCloud.ERR_CLOUD_ABUSE_ASKMETICKETID_NOT_PRESENT);


            //_askmeModelInterface = new ASKME_ModelInterface(UserContext);
            ////_askmeReadModelInterface = new ASKME_ReadModelInterface(UserContext);
            //_customerReadModelInterface = new CUST_ReadModelInterface(UserContext);
            //_technoReadModel = new TECHNO_CUST_ReadModelInterface(UserContext);
            //_cloudModel = new TECHNO_CLOUD_ModelInterface(UserContext);
            //var login = _technoReadModel.GetLoginByLoginId(segnalazione.IDLogin);

            ////string CustomerUserName = segnalazione.Login + "@aruba.it";

            ////PostSupportRequestComment src = new PostSupportRequestComment()
            ////{
            ////    RequestId = segnalazione.AskmeTicketID.Value,
            ////    Attachments = new List<PostSupportRequestFile>(),
            ////    Note = request.AskmeTicketComment
            ////};
            //var customerInfo = _customerReadModelInterface.GetCustomer(UserContext.CompanyCode, login.Login, null);
            ////SupportRequestUser supportRequestUser = _askmeReadModelInterface.GetSupportRequestUser(login.Login);
            ////if (supportRequestUser == null)
            ////{
            ////    supportRequestUser = _askmeModelInterface.AddContact(login.Login, customerInfo);
            ////}
            ////Result = _askmeModelInterface.AddSupportRequestComment(supportRequestUser.Id, src);

            ////La sospensione oltre a sospendere inserisce la motivazine che poi viene vista dall'utente.
            ////questo implica che non è necessario aggiungere escplicitamente un nuovo commento.

            //if (MessageCodesNotification.CloudAbuseErrorTest())
            //{
            //    throw new WorkflowOperationException(MessageCodesNotification.ERR_CLOUDABUSEERRORTEST, "Sospensione");
            //}
            //_askmeModelInterface.Sospensione(segnalazione.AskmeTicketID.Value, request.AskmeTicketComment, customerInfo.ContactData.Email);

            //Result = true;
        }
    }
}
