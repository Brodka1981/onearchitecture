using System.Linq;
using Aruba.Business.DTO;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using RM = Aruba.Business.ReadModel;
using DTO = Aruba.Business.DTO;

namespace Aruba.WebApi.Sms.Controllers.Sms
{
    public class PostSmsOrderValidator : ApiControllerValidatorBase<DTO.Order>
    {
        private readonly CUST_ReadModelInterface _custReadModel;
        private readonly TECHNO_CUST_ReadModelInterface _technoCustReadModel;

        public PostSmsOrderValidator(ApiControllerBase controller) : base(controller)
        {
            _custReadModel = new CUST_ReadModelInterface(Controller.UserContext);
            _technoCustReadModel = new TECHNO_CUST_ReadModelInterface(Controller.UserContext);
        }

        public override void Validate(Order order)
        {
            if (order == null)
            {
                throw new WorkflowOperationException(MessageCodesSms.VLD_ORDERELEMENTS_REQUIRED);
            }

            LEGL_ReadModelInterface leglReadModel = new LEGL_ReadModelInterface(Controller.UserContext);

            var products = order.OrderElements.Select(p => p.ProductCode).ToList();

            var mandatoryContracts = leglReadModel.GetLegalContractsForProducts(order.CompanyCode, products).Where(c => c.IsMandatory);
            if (mandatoryContracts.Any())
            {
                if (order.ContractSignatures == null)
                {
                    var missingContractCodes = string.Join(", ", mandatoryContracts.Select(contract => contract.ContractCode));
                    throw new WorkflowOperationException(MessageCodesSms.VLD_SIGNATURE_CONTRACT_MISSING.AddPar(missingContractCodes));
                }

                foreach (var contract in mandatoryContracts)
                {
                    if (!order.ContractSignatures.Any(p => p.ContractCode == contract.ContractCode && p.IsSigned))
                    {
                        throw new WorkflowOperationException(MessageCodesSms.VLD_SIGNATURE_CONTRACT_MISSING.AddPar(contract.ContractCode));
                    }
                }
            }

            if (!_technoCustReadModel.IsAllowed(Controller.UserContext.UserName))
            {
                throw new WorkflowOperationException(MessageCodesSms.ERR_SMS_CUSTOMER_EMAIL_BLACKLISTED.AddPar(order.CustomerCode, Controller.UserContext.UserName));
            }

            var customerData = _custReadModel.GetCustomer(Controller.UserContext.UserName, Controller.UserContext.IDAnagraficaTechnorail.ToString());

            //Check for registered customer that has some registration data in blacklist
            var checkMailResult = _custReadModel.GetBlacklistCheckItem(customerData.ContactData.Email, (int)DTO.Blacklist.BlacklistItemTypes.EMail);
            if (!checkMailResult.Allowed)
            {
                throw new WorkflowOperationException(MessageCodesSms.ERR_SMS_CUSTOMER_EMAIL_BLACKLISTED.AddPar(order.CustomerCode, customerData.ContactData.Email));
            }

            string domain = customerData.ContactData.Email.Split('@')[1];

            var checkDomainResult = _custReadModel.GetBlacklistCheckItem(domain, (int)DTO.Blacklist.BlacklistItemTypes.Domain);
            if (!checkDomainResult.Allowed)
            {
                throw new WorkflowOperationException(MessageCodesSms.ERR_SMS_CUSTOMER_DOMAIN_BLACKLISTED.AddPar(order.CustomerCode, domain));
            }

            CheckBlackListPhoneNumber(customerData.ContactData.PhoneNumber, MessageCodesSms.ERR_SMS_CUSTOMER_PHONE_BLACKLISTED);
            CheckBlackListPhoneNumber(customerData.ContactData.MobilePhoneNumber, MessageCodesSms.ERR_SMS_CUSTOMER_MOBILE_BLACKLISTED);
            CheckBlackListPhoneNumber(customerData.ContactData.FaxNumber, MessageCodesSms.ERR_SMS_CUSTOMER_FAX_BLACKLISTED);
        }

        private void CheckBlackListPhoneNumber(RM.PhoneNumber phoneNumber, MessageCode errorMessageCode)
        {
            if (phoneNumber != null)
            {
                string formattedPhoneNumber = string.Format("{0} {1}", phoneNumber.Prefix, phoneNumber.Number);
                var checkResult = _custReadModel.GetBlacklistCheckItem(formattedPhoneNumber, (int)DTO.Blacklist.BlacklistItemTypes.PhoneNumber);

                if (!checkResult.Allowed)
                {
                    throw new WorkflowOperationException(errorMessageCode.AddPar(Controller.UserContext.SubjectCode, formattedPhoneNumber));
                }
            }
        }
    }
}