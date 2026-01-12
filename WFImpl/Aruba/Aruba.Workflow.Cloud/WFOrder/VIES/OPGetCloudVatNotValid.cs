using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Aruba.Interfaces.ReadModel;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Cloud
{
    public class OPGetCloudVatNotValid : OperationBase<DTO.SendCloudViesReportInput, bool, NullWorkflowOperationValidator<DTO.SendCloudViesReportInput>>
    {
        private int _maxVieRetry;
        private TECHNO_CLOUD_ReadModelInterface _technoCloudReadModelInterface;
        private TECHNO_CUST_ReadModelInterface _technoCustReadModelInterface;
        private CUST_ReadModelInterface _custReadModelInterface;

        public OPGetCloudVatNotValid(DTO.SendCloudViesReportInput parameter) : base(parameter)
        {
        }

        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return true; } }

        public override void Run()
        {
            _maxVieRetry = Parameter.MaxViesRetry;
            _technoCloudReadModelInterface = new TECHNO_CLOUD_ReadModelInterface(UserContext);
            _technoCustReadModelInterface = new TECHNO_CUST_ReadModelInterface(UserContext);
            _custReadModelInterface = new CUST_ReadModelInterface(UserContext);

            //Get orders "In Evasione"
            var ordersToProcess = _technoCloudReadModelInterface.GetOrdersForViesReport(_maxVieRetry);
            foreach (var order in ordersToProcess)
            {
                //Get customer info
                var customer = _custReadModelInterface.GetCustomer(order.Login, order.CustomerCode.ToString());
                if (customer == null)
                    throw new Exception(string.Format("Customer for loginid {0} is not available", order.LoginID));

                var vatNumber = customer.ContactData.VatNumber1;
                var countryCode = customer.ContactData.CountryCode;

                //Check if VAT was already validated, in this option we must exclude it from report
                var vatIsValid = ValidateVies(vatNumber, countryCode);
                
                if(vatIsValid)
                    continue;

                if (Parameter.ElementsToValidate.FirstOrDefault(elem => elem.Login == order.Login) == null)
                    Parameter.ElementsToValidate.Add(new DTO.ViesReportElement {Login = order.Login, VAT = vatNumber});
            }

            //Order return list by P.IVA then Login
            Parameter.ElementsToValidate =
                Parameter.ElementsToValidate.OrderBy(e => e.VAT).ThenBy(e => e.Login).ToList();

            Result = true;
        }

        private bool ValidateVies(string vat, string country)
        {
            if (string.IsNullOrEmpty(vat) || country == "IT")
                return true; //We are italian or we do not have a VAT, therefore no VIES validation is required

            //always do the verification in case
            var checkValidated = _technoCustReadModelInterface.ValidateVatNumberVIES(country, vat, true);

            return checkValidated.State == ReadModel.Enums.ValidationVatNumberVIESState.CountryNotInEU ||
               checkValidated.State == ReadModel.Enums.ValidationVatNumberVIESState.Valid;
        }

        public override void Reverse(){ }
    }
}
