using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Aruba.MessageBrokerSystem.Entities;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;
using Aruba.Interfaces.ReadModel;
using Aruba.Interfaces.Model;
using Aruba.Business.ReadModel.Enums;
using System.Configuration;

namespace Aruba.Workflow.ArubaWF.WFCustomer
{
    public class OPRegisterCustomerHintsRequest : OperationBase<DTO.CustomerHintsInput, ReadModel.CustomerHints, RegisterCustomerHintsValidator>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public OPRegisterCustomerHintsRequest(DTO.CustomerHintsInput message) : base(message) { }

        public override void Run()
        {
            try
            {
                var readModel = new CUST_ReadModelInterface(UserContext);
                var model = new CUST_ModelInterface(UserContext);

                var mailList = readModel.SearchCustomers(Parameter.EMail, Parameter.FiscalCode, Parameter.VatNumber);
                if (mailList == null || !mailList.Any())
                    throw new WorkflowOperationException(MessageCodesCustomer.ERR_CUSTOMER_GET_CUSTOMERS_EMAILS_FAILED);

                var haskKey = ConfigurationManager.AppSettings["HashKey"];   

                var resultEmails = new Dictionary<string, string>();
                foreach (var email in mailList.Distinct())
                {
                    var hashedEmail = DESCryptoExtensions.Encrypt(email, haskKey);
                    var obfuscatedEmail = EmailHelper.ObfuscateEmail(email);
                    resultEmails.Add(hashedEmail, obfuscatedEmail);
                };

                var searchType = CustomerHintsSearchType.EMAIL;
                string searchValue = null;
                if (!string.IsNullOrEmpty(Parameter.EMail))
                {
                    searchType = CustomerHintsSearchType.EMAIL;
                    searchValue = Parameter.EMail;
                }
                else if (!string.IsNullOrEmpty(Parameter.FiscalCode))
                {
                    searchType = CustomerHintsSearchType.CF;
                    searchValue = Parameter.FiscalCode;
                }
                else if (!string.IsNullOrEmpty(Parameter.VatNumber))
                {
                    searchType = CustomerHintsSearchType.VAT;
                    searchValue = Parameter.VatNumber;
                }

                var requestToken = model.GenerateUsernameRemindRequest(searchType, searchValue, ContextUserName);
                Result = new ReadModel.CustomerHints
                {
                    RequestToken = requestToken,
                    Emails = resultEmails
                };
            }
            catch (WorkflowOperationException wex)
            {
                throw wex;
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesCustomer.ERR_CUSTOMER_REGISTERCUSTOMERHINTSREQUEST_FAILED)
                {
                    SystemException = ex
                };
            }
        }

        public override void Reverse()
        {
        }
    }
}
