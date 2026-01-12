using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Aruba.MessageBrokerSystem.Entities;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;
using Aruba.Interfaces.ReadModel;
using System.Collections.Specialized;
using System.Web;

namespace Aruba.Workflow.ArubaWF.WFCustomer
{
    public class RegisterCustomerValidator : WorkflowOperationValidatorBase<DTO.CustomerInternal>
    {
        public override void Validate(DTO.CustomerInternal body)
        {
            if (body.ContactData == null)
                throw new WorkflowOperationException(MessageCodesCustomer.VLD_CUSTOMER_DATA_REQUIRED);

            if (body.ContactData.SubjectLegalTypeID == (int)ReadModel.Enums.SubjectLegalType.Individual)
                body.ContactData.VatNumber1 = null;
            if (body.CreateNewMailbox)
            {
                if (body.NewMailbox == null || string.IsNullOrWhiteSpace(body.NewMailbox.MailboxName) || body.NewMailbox.Password == null)
                {
                    throw new WorkflowOperationException(MessageCodesCustomer.VLD_CUSTOMER_MAILBOX_INCOMPLETE_DATA);
                }

                Guid sessionId;

                if (!Guid.TryParse(SessionID, out sessionId))
                {
                    throw new WorkflowOperationException(MessageCodesCustomer.VLD_CUSTOMER_MAILBOX_INCOMPLETE_DATA);
                }

                NameValueCollection queryString = HttpUtility.ParseQueryString(string.Empty);
                queryString.Add("orig_ip", ClientIP);
                queryString.Add("session_id", sessionId.ToString());


                string _querystring = $"{body.ContactData.Email}&{queryString}";

                var technoCustreadModelInterface = new TECHNO_CUST_ReadModelInterface(UserContext);
                if (!technoCustreadModelInterface.CheckNewMailBoxAvailability(_querystring))
                {
                    throw new WorkflowOperationException(MessageCodesCustomer.VLD_CUSTOMER_MAILBOX_NOT_AVAILABLE);
                }
            }            

        }
    }
}
