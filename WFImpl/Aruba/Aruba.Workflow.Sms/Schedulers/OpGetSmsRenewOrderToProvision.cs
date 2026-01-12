using Aruba.Business.DTO;
using Aruba.Business.ReadModel;
using Aruba.Interfaces.ReadModel;
using System;
using System.Configuration;
using System.Linq;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Sms
{
    public class OpGetSmsRenewOrderToProvision : OperationBase<SetSmsOrdersToBeProvisioned, SetSmsOrderToProvisionResult, NullWorkflowOperationValidator<SetSmsOrdersToBeProvisioned>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return false; } }

        private readonly TECHNO_SERV_ReadModelInterface _technorailReadModelInterface;

        public OpGetSmsRenewOrderToProvision(SetSmsOrdersToBeProvisioned parameter) : base(parameter)
        {
            this._technorailReadModelInterface = new TECHNO_SERV_ReadModelInterface(UserContext);
        }

        public override void Run()
        {
            this.Result = new SetSmsOrderToProvisionResult();

            var technorailCustReadModelInterface = new TECHNO_CUST_ReadModelInterface(UserContext);
            var technorailCommReadModelInterface = new TECHNO_COMM_ReadModelInterface(UserContext);
            var customerReadModelInterface = new CUST_ReadModelInterface(UserContext);

            var minDate = DateTime.ParseExact(ConfigurationManager.AppSettings["Sms.RenewOrderAutomaticProvision.MinDate"], "yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture);
            var orders = _technorailReadModelInterface.GetSmsRenewOrderToProvision(minDate);

            // BLACKLIST
            orders = orders.Where(order =>
            {
                var customerData = customerReadModelInterface.GetCustomer(order.Login, order.IDAnagrafica.ToString());

                //Check for registered customer that has some registration data in blacklist
                var checkMailResult = customerReadModelInterface.GetBlacklistCheckItem(customerData.ContactData.Email, (int)DTO.Blacklist.BlacklistItemTypes.EMail);
                var isMailOk = checkMailResult.Allowed;

                var domain = customerData.ContactData.Email.Split('@')[1];
                var checkDomainResult = customerReadModelInterface.GetBlacklistCheckItem(domain, (int)DTO.Blacklist.BlacklistItemTypes.Domain);
                var isDomainOk = checkDomainResult.Allowed;

                var isPhoneNumberOk = CheckBlackListPhoneNumber(customerReadModelInterface, customerData.CustomerCode, customerData.ContactData.PhoneNumber);
                var isMobilePhoneNumberOk = CheckBlackListPhoneNumber(customerReadModelInterface, customerData.CustomerCode, customerData.ContactData.MobilePhoneNumber);
                var isFaxNumberOk = CheckBlackListPhoneNumber(customerReadModelInterface, customerData.CustomerCode, customerData.ContactData.FaxNumber);

                var isAllowedOnTechnorail = technorailCustReadModelInterface.IsAllowed(order.Login);

                return isMailOk && isDomainOk && isPhoneNumberOk && isMobilePhoneNumberOk && isFaxNumberOk && isAllowedOnTechnorail;
            })
            .ToList();

            this.Result.Orders = orders;
        }

        private bool CheckBlackListPhoneNumber(CUST_ReadModelInterface custReadModel, string customerCode, ReadModel.PhoneNumber phoneNumber)
        {
            if (phoneNumber != null)
            {
                string formattedPhoneNumber = string.Format("{0} {1}", phoneNumber.Prefix, phoneNumber.Number);
                var checkResult = custReadModel.GetBlacklistCheckItem(formattedPhoneNumber, (int)DTO.Blacklist.BlacklistItemTypes.PhoneNumber);

                return checkResult.Allowed;
            }

            return true;
        }

        public override void Reverse()
        {
            throw new NotImplementedException();
        }
    }
}
