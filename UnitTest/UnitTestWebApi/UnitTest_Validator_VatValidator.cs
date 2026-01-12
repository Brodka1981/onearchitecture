using Aruba;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.WebApi.Controllers.Customer;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace UnitTestWebApi
{
    [TestClass]
    public class UnitTest_Validator_VatValidator
    {
        [TestMethod]
        public void Test_ITVatFormat_OK()
        {
            var countryCode = "IT";
            var vat = "08644420963";

            VatValidator vatValidator = new VatValidator();
            vatValidator.Validate(vat, countryCode);
        }

        [TestMethod]
        public void Test_ITVatFormat_2_OK()
        {
            var countryCode = "IT";
            var vat = "IT08644420963";

            VatValidator vatValidator = new VatValidator();
            vatValidator.Validate(vat, countryCode);
        }

        [TestMethod]
        public void Test_ITVatFormat_KO()
        {
            var countryCode = "IT";
            var vat = "IT0864AA420963";

            WorkflowOperationException ex = new WorkflowOperationException();

            VatValidator vatValidator = new VatValidator();
            try
            {
                vatValidator.Validate(vat, countryCode);
            }
            catch (WorkflowOperationException e)
            {
                ex = e;
            }

            Assert.IsTrue(ex.MessageCode.Code == MessageCodesCustomer.VLD_INVALID_VAT_FORMAT.Code);
        }

        [TestMethod]
        public void Test_ITVatFormat_2_KO()
        {
            var countryCode = "IT";
            var vat = "IT0864A420963";

            WorkflowOperationException ex = new WorkflowOperationException();

            VatValidator vatValidator = new VatValidator();
            try
            {
                vatValidator.Validate(vat, countryCode);
            }
            catch (WorkflowOperationException e)
            {
                ex = e;
            }

            Assert.IsTrue(ex.MessageCode.Code == MessageCodesCustomer.VLD_INVALID_VAT_FORMAT.Code);
        }

        [TestMethod]
        public void Test_DEVatFormat_2_KO()
        {
            var countryCode = "DE";
            var vat = "DE1234567891";

            WorkflowOperationException ex = new WorkflowOperationException();

            VatValidator vatValidator = new VatValidator();
            try
            {
                vatValidator.Validate(vat, countryCode);
            }
            catch (WorkflowOperationException e)
            {
                ex = e;
            }

            Assert.IsTrue(ex.MessageCode.Code == MessageCodesCustomer.VLD_INVALID_VAT_FORMAT.Code);
        }

        [TestMethod]
        public void Test_DEVatFormat_OK()
        {
            var countryCode = "DE";
            var vat = "DE123456789";

            VatValidator vatValidator = new VatValidator();
            vatValidator.Validate(vat, countryCode);
        }
    }
}
