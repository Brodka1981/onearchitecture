using System;
using System.Linq;
using Aruba.Business.ReadModel;
using Aruba.Workflow.Office365;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace UnitTestWorkflow.Office365.Domain
{
    [TestClass]
    public class DeliveryServiceOrderNormalizerTest
    {
        private RandomUtil rUtil;

        public DeliveryServiceOrderNormalizerTest()
        {
            rUtil = new RandomUtil();
        }

        [TestMethod]
        public void BusinessNameNormalization_neverAssigned()
        {
            var sut = DeliveryServiceOrderNormalizer.BusinessNameNormalizer(
                new DeliveryServiceOrder
                {
                    CustomerFirstName = "MyName",
                    CustomerLastNameOrBusinessName = "NySurname"
                }
            );

            StringAssert.Equals(sut.Normalize(null),"MyName MySurname");
            StringAssert.Equals(sut.Normalize(""), "MyName MySurname");
        }

        [TestMethod]
        public void GenericStringNormalization_tooLong()
        {
            var sut = DeliveryServiceOrderNormalizer.GenericStringLengthNormalizer();

            var companyNameSample = rUtil.RandomString(65);

            StringAssert.Equals(sut.Normalize(companyNameSample), $"{companyNameSample.Substring(0,61)}..");
        }

        [TestMethod]
        public void GenericStringNormalization_NullInput()
        {
            var sut = DeliveryServiceOrderNormalizer.GenericStringLengthNormalizer();

            string companyNameSample = null;

            StringAssert.Equals(sut.Normalize(companyNameSample), companyNameSample);
        }

    }

    internal class RandomUtil
    {
        private Random random;
        public RandomUtil()
        {
            random = new Random();
        }
        public string RandomString(int length)
        {
            const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
            return new string(Enumerable.Repeat(chars, length).Select(s => s[random.Next(s.Length)]).ToArray());
        }
    }
}
