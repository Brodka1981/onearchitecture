using System;
using System.Collections.Generic;
using System.Linq;
using Aruba.Business.DTO;
using Aruba.WebApi.Operator.Controllers.CommercialContract;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace UnitTestWebApi
{
    [TestClass]
    public class UnitTest_WebApi_CommercialContractsValidator : UnitTest_WebApi_Base<CommercialContractController>
    {
        [TestMethod]
        public void Test_ContractEvasionValidation_OK()
        {
            CommercialContractEvasionValidator validator = new CommercialContractEvasionValidator(null);

            CommercialContractEvasion contract = new CommercialContractEvasion()
            {
                ContractId = 2865,
                VersionId = 2,
                EvasionDate = DateTime.Now,
                ServiceItemsToEvade = new List<ServiceItemToEvade>()
                {
                    new ServiceItemToEvade
                    {
                        ServiceId = 7485,
                        ServiceItemId = 53481
                    },
                    new ServiceItemToEvade
                    {
                        ServiceId = 7485,
                        ServiceItemId = 53482
                    },
                    new ServiceItemToEvade
                    {
                        ServiceId = 7485,
                        ServiceItemId = 53483
                    },
                    new ServiceItemToEvade
                    {
                        ServiceId = 7485,
                        ServiceItemId = 53485
                    },
                    new ServiceItemToEvade
                    {
                        ServiceId = 7485,
                        ServiceItemId = 53486
                    },
                    new ServiceItemToEvade
                    {
                        ServiceId = 7485,
                        ServiceItemId = 53487
                    },
                    new ServiceItemToEvade
                    {
                        ServiceId = 7485,
                        ServiceItemId = 53488
                    },
                    new ServiceItemToEvade
                    {
                        ServiceId = 7485,
                        ServiceItemId = 53489
                    }
                }
            };

            var result = validator.ValidateEvasion(contract);
            Assert.IsFalse(result.ValidationResult.DedicatedServersActivationResult.Any(s => !s.IsReady));
            Assert.IsFalse(result.ValidationResult.CloudServicesActivationResult.Any());
            Assert.IsTrue(result.IsSuccess);
        }

        [TestMethod]
        public void Test_ContractResourceAssignementsValidation_OK()
        {
            CommercialContractEvasionValidator validator = new CommercialContractEvasionValidator(null);
            CommercialContractEvasion contract = new CommercialContractEvasion() { ContractId = 62, VersionId = 2 };

            var x = new CommercialContractServiceAssignedResources
            {
                ContractId = 212,
                ContractVersionId = 1,
                ContractServiceId = 575,
                LoginId = 6687986,
                AssignedResources = new List<CommercialContractServiceItemAssignedResource>
                {
                    new CommercialContractServiceItemAssignedResource()
                    {
                        ServiceItemId = 4636,
                        ArticleId = 3206,
                        Quantity = 16,
                        ResourceCode = "7896",
                        ResourceIsCustomProduct = false,
                        ResourceAssignDate = DateTime.Now.Date
                    }
                }
            };

            var result = validator.ValidateResourceAssignements(x);
        }
    }
}