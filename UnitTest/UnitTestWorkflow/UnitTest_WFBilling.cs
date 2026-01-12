using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Aruba.Business.Billing.DTO;
using Aruba.Interfaces.BillingProvider.Oceano;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.ArubaWF.WFContract;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using DTO = Aruba.Business.Billing.DTO;

namespace UnitTestWorkflow
{
    /// <summary>
    /// Summary description for UnitTest_WFBilling
    /// </summary>
    [TestClass]
    public class UnitTest_WFBilling : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void OceanoProviderInsertOrder()
        {
            OceanoBillingProvider provider = new OceanoBillingProvider();

            BillingCustomerData customerData = new BillingCustomerData() 
            {
                AnagraphicCode = "",
                BirthCity = "Rimini",
                BirthCityCode = "RN",
                BirthCountryCode = "IT",
                BirthDate = new DateTime(1984,11,29),
                BirthProvince = "Forlì-Cesena",
                BirthProvinceCode = "FC",
                BusinessName = "Nicola Eusebi",
                CertifiedEmail = "test@pec.it",
                City = "Rimini",
                CityCode = "RN",
                CountryCode = "IT",
                Email = "test@email.it",
                FirstName = "Nicola",
                FiscalCode = "SBENCL84S29C573I",
                Gender = 'M',
                PhoneNumber = "054153321",
                Province = "Rimini",
                ProvinceCode = "RN",
                StreetAddress = "Via pippo",
                StreetNumber = "44",
                ZipCode = "47921",
                LastName="Eusebi"
            };

            OrderElement element = new OrderElement() 
            {
                ElementNumber = 1,
                //ProductCode = "HOS1.ONE",
                //TotalPriceWithVat = 10,
                Quantity = 1
            };

            DTO.Order order = new DTO.Order()
            {
                BillingInfo = customerData,
                BillingStatus = Aruba.Business.Billing.Enums.OrderBillingStatus.Billing,
                BrandCode = "Test",
                BrandName = "Test",
                BusinessName = "Nicola Eusebi",
                CompanyCode = "9NET",
                CustomerCode = "123123",
                FirstName = "Nicola",
                InsertedOnUtc = DateTime.Now,
                LastName = "Eusebi",
                OrderCode = "01/2014/00016",
                OrderElements = new List<OrderElement>() { element },
                OrderPaymentStatusID = 2,
                PaidOnUtc = DateTime.Now,
                PaymentPrice = 10,
                ProcessedOnUtc = DateTime.Now,
                
            };

            provider.InsertOrder(order);

        }

        [TestMethod]
        public void OceanoProviderInsertPayment()
        {
            OceanoBillingProvider provider = new OceanoBillingProvider();

            List<PaymentOrderDetails> details = new List<PaymentOrderDetails>();

            PaymentOrderDetails detail = new PaymentOrderDetails() 
            {
                OrderCode = "01/2014/00016",
                Amount = 10
            };
            details.Add(detail);

            OrderPayment payment = new OrderPayment() 
            {
                PaymentID = 1,
                PaymentDate = DateTime.Now,
                PaymentTypeSubCode = "PAY",
                PaymentOrderDetails = details,
                CompanyCode = "9NET"
            };

            provider.InsertOrderPayment(payment);

        }
    }
}
