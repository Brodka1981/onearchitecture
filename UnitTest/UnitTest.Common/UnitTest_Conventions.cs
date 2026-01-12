using Aruba.Business.DTO.Enums;
using Aruba.Business.DTO.TECHNORAIL.ESecurity.Conventions;
using Aruba.Business.ReadModel;
using Aruba.Interfaces.ReadModel;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Configuration;

namespace UnitTest.Common
{
    [TestClass]
    public class UnitTest_Conventions
    {
        [TestMethod]
        public void Test_GetConfiguration_PrysmianConfigSection_OK()
        {
            var sectionName = PrysmianConventionConfigurationSection.Name;
            var configSection = ConfigurationManager.GetSection(sectionName);
            var checkerConfig = (PrysmianConventionConfigurationSection)configSection;

            Assert.AreEqual("PRYSMIAN20", checkerConfig.ConventionCode);
            Assert.AreEqual((int)ServiceType.SPID, checkerConfig.ServiceTypeId);

            //Assert.AreEqual(2, checkerConfig.EmailDomains.Count);
            //Assert.IsTrue(checkerConfig.EmailDomains.Contains("prysmiangroup.com"));
            //Assert.IsTrue(checkerConfig.EmailDomains.Contains("consultant.aruba.it"));

            Assert.AreEqual(1, checkerConfig.EmailDomains.Count);
            Assert.IsTrue(checkerConfig.EmailDomains.Contains("*"));
        }

        [TestMethod]
        public void Test_GetConfiguration_PrysmianConfigSection_NotExisting()
        {
            var sectionName = "THIS_SECTION_DOES_NOT_EXIST";
            var configSection = ConfigurationManager.GetSection(sectionName);
            var checkerConfig = (PrysmianConventionConfigurationSection)configSection;

            Assert.IsNull(checkerConfig);
        }

        [TestMethod]
        public void Test_ConventionChecker_SpidPrysmian_Constructor()
        {
            var checkerConfig = new PrysmianConventionConfigurationSection()
            {
                ServiceTypeId = (int)ServiceType.SPID,
                ConventionCode = "PRYSMIAN20",
                EmailDomains = new List<string>() {
                    "prysmiangroup.com", "consultant.aruba.it"
                }
            };
            var conventionChecker = new ConventionCheckerPrysmian(checkerConfig);

            Assert.AreEqual((int)ServiceType.SPID, conventionChecker.ServiceTypeId);
            Assert.AreEqual("PRYSMIAN20", conventionChecker.ConventionCode);
        }

        [TestMethod]
        public void Test_ConventionChecker_SpidPrysmian_EmailIsValid()
        {
            var checkerConfig = new PrysmianConventionConfigurationSection()
            {
                ServiceTypeId = (int)ServiceType.SPID,
                ConventionCode = "PRYSMIAN20",
                EmailDomains = new List<string>() {
                    "prysmiangroup.com", "consultant.aruba.it"
                }
            };
            var conventionChecker = new ConventionCheckerPrysmian(checkerConfig);

            //Request parameters
            var serviceTypeId = (int)ServiceType.SPID;
            var conventionCode = "PRYSMIAN20";
            var ownerData = new OwnerData() { Email = "test.name@prysmiangroup.com" };
            var internalRequest = new UserEnabledConventionCheckRequestInternal(serviceTypeId, conventionCode, ownerData);

            var result = conventionChecker.CheckUserEnabledToConvention(internalRequest);

            Assert.IsTrue(result.Success);
            Assert.IsTrue(string.IsNullOrEmpty(result.Message));
        }

        [TestMethod]
        public void Test_ConventionChecker_SpidPrysmian_EmailDomainIsNotValid()
        {
            var checkerConfig = new PrysmianConventionConfigurationSection()
            {
                ServiceTypeId = (int)ServiceType.SPID,
                ConventionCode = "PRYSMIAN20",
                EmailDomains = new List<string>() {
                    "prysmiangroup.com", "consultant.aruba.it"
                }
            };
            var conventionChecker = new ConventionCheckerPrysmian(checkerConfig);

            //Request parameters
            var serviceTypeId = (int)ServiceType.SPID;
            var conventionCode = "PRYSMIAN20";
            var ownerData = new OwnerData() { Email = "test.name@whateva.com" };
            var internalRequest = new UserEnabledConventionCheckRequestInternal(serviceTypeId, conventionCode, ownerData);

            var result = conventionChecker.CheckUserEnabledToConvention(internalRequest);

            Assert.IsFalse(result.Success);
            Assert.IsFalse(string.IsNullOrEmpty(result.Message));
        }

        [TestMethod]
        public void Test_ConventionChecker_SpidPrysmian_NoDomainRestriction()
        {
            try
            {
                var config = new PrysmianConventionConfigurationSection()
                {
                    ServiceTypeId = (int)ServiceType.SPID,
                    ConventionCode = "PRYSMIAN20",
                    EmailDomains = new List<string> { "*" }
                };

                var request = new UserEnabledConventionCheckRequestInternal(
                    conventionCode: "PRYSMIAN20",
                    serviceTypeId: (int)ServiceType.SPID,
                    ownerData: new OwnerData
                    {
                        Email = "test@whateva.com"
                    }
                );
                var conventionChecker = new ConventionCheckerPrysmian(config);
                var result = conventionChecker.CheckUserEnabledToConvention(request);

                Assert.IsNotNull(result);
                Assert.IsTrue(result.Success);
                Assert.IsNull(result.Message);
            }
            catch (Exception ex)
            {
                while (ex.InnerException != null)
                    ex = ex.InnerException;

                Assert.Fail(ex.Message);
            }
        }

        [TestMethod]
        public void Test_ConventionCheckerFactory_IsEmpty()
        {
            var conventionCheckerFactory = new ConventionCheckerFactory();

            var serviceTypeId = (int)ServiceType.SPID;
            var conventionCode = "PRYSMIAN20";
            var checker = conventionCheckerFactory.GetConventionChecker(serviceTypeId, conventionCode);

            Assert.IsTrue(conventionCheckerFactory.IsEmpty);
            Assert.IsInstanceOfType(checker, typeof(ConventionCheckerUnmanaged));
        }

        [TestMethod]
        public void Test_ConventionCheckerFactory_AddPrysmianChecker()
        {
            var checkerConfig = new PrysmianConventionConfigurationSection()
            {
                ServiceTypeId = (int)ServiceType.SPID,
                ConventionCode = "PRYSMIAN20",
                EmailDomains = new List<string>() {
                    "prysmiangroup.com", "consultant.aruba.it"
                }
            };

            var conventionCheckerFactory = new ConventionCheckerFactory();
            conventionCheckerFactory.AddConventionChecker(
                new ConventionCheckerPrysmian(checkerConfig));

            var serviceTypeId = (int)ServiceType.SPID;
            var conventionCode = checkerConfig.ConventionCode;
            var addedChecker = conventionCheckerFactory
                .GetConventionChecker(serviceTypeId, conventionCode);

            Assert.IsFalse(conventionCheckerFactory.IsEmpty);
            Assert.IsInstanceOfType(addedChecker, typeof(ConventionCheckerPrysmian));

        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentNullException))]
        public void Test_ConventionManager_Constructor_NullFactory()
        {
            var mockReadModel = new Mock<IConventionReadModelInterface>();
            new ConventionManager(null, mockReadModel.Object);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentNullException))]
        public void Test_ConventionManager_Constructor_NullReadModel()
        {
            var factory = new ConventionCheckerFactory();
            new ConventionManager(factory, null);
        }

        [TestMethod]
        public void Test_ConventionManager_IsConventionActive_NotExisting()
        {
            var factory = new ConventionCheckerFactory();

            var mockReadModel = new Mock<IConventionReadModelInterface>();
            mockReadModel.Setup(x => x.GetServiceConventionProducts(
                ServiceType.SPID.ToString(), "NOT_EXISTING", It.IsAny<DateTime?>())
            ).Returns(new List<ServiceConventionProduct>() { });

            var conventionManager = new ConventionManager(factory, mockReadModel.Object);

            //Request parameters
            var serviceTypeId = (int)ServiceType.SPID;
            var conventionCode = "NOT_EXISTING";
            var ownerData = new OwnerData() { Email = "test.name@prysmiangroup.com" };
            var internalRequest = new UserEnabledConventionCheckRequestInternal(serviceTypeId, conventionCode, ownerData);

            var result = conventionManager.IsConventionActive(internalRequest);

            Assert.IsFalse(result);
        }

        [TestMethod]
        public void Test_ConventionManager_SpidPrysmian_EmailIsValid()
        {
            var checkerConfig = new PrysmianConventionConfigurationSection()
            {
                ServiceTypeId = (int)ServiceType.SPID,
                ConventionCode = "PRYSMIAN20",
                EmailDomains = new List<string>() {
                    "prysmiangroup.com", "consultant.aruba.it"
                }
            };
            var factory = new ConventionCheckerFactory();
            factory.AddConventionChecker(new ConventionCheckerPrysmian(checkerConfig));

            var mockReadModel = new Mock<IConventionReadModelInterface>();
            mockReadModel.Setup(x => x.GetServiceConventionProducts(
                ServiceType.SPID.ToString(), "PRYSMIAN20", It.IsAny<DateTime?>())
            ).Returns(new List<ServiceConventionProduct>() {
                new ServiceConventionProduct
                {
                    ProductID = 1907,
                    ProductCode = "SPID_IDENTITY_INDIVIDUAL",
                    ProductCategoryID = 425,
                    ConventionActivatedOnUtc = new DateTime(2020, 7, 2, 12, 0, 0),
                    ConventionExpiresOnUtc = new DateTime(2020, 12, 31, 12, 0, 0)
                },
                new ServiceConventionProduct
                {
                    ProductID = 1911,
                    ProductCode = "SPID_IDENTIFICATION_DEVISU_ONLINE",
                    ProductCategoryID = 430,
                    ConventionActivatedOnUtc = new DateTime(2020, 7, 2, 12, 0, 0),
                    ConventionExpiresOnUtc = new DateTime(2020, 12, 31, 12, 0, 0)
                },
                new ServiceConventionProduct
                {
                    ProductID = 1909,
                    ProductCode = "SPID_OTP_MOBILE",
                    ProductCategoryID = 428,
                    ConventionActivatedOnUtc = new DateTime(2020, 7, 2, 12, 0, 0),
                    ConventionExpiresOnUtc = new DateTime(2020, 12, 31, 12, 0, 0)
                }
            });

            var conventionManager = new ConventionManager(factory, mockReadModel.Object);

            //Request parameters
            var serviceTypeId = (int)ServiceType.SPID;
            var conventionCode = "PRYSMIAN20";
            var ownerData = new OwnerData() { Email = "test.name@prysmiangroup.com" };

            var result = conventionManager.CheckUserEnabledToConvention(serviceTypeId, conventionCode, ownerData);

            Assert.IsTrue(result.Success);
            Assert.IsTrue(string.IsNullOrEmpty(result.Message));
        }

        [TestMethod]
        public void Test_ConventionManager_SpidPrysmian_AllEmailDomainsAllowed()
        {
            try
            {
                var config = new PrysmianConventionConfigurationSection()
                {
                    ServiceTypeId = (int)ServiceType.SPID,
                    ConventionCode = "PRYSMIAN20",
                    EmailDomains = new List<string> { "*" }
                };

                var conventionCheckFactory = new ConventionCheckerFactory();
                conventionCheckFactory.AddConventionChecker(
                    new ConventionCheckerPrysmian(config)
                );

                var mockReadModel = new Mock<IConventionReadModelInterface>();
                mockReadModel.Setup(x => x.GetServiceConventionProducts(
                    ServiceType.SPID.ToString(), "PRYSMIAN20", It.IsAny<DateTime?>())
                ).Returns(new List<ServiceConventionProduct>() {
                    new ServiceConventionProduct
                    {
                        ProductID = 1907,
                        ProductCode = "SPID_IDENTITY_INDIVIDUAL",
                        ProductCategoryID = 425,
                        ConventionActivatedOnUtc = new DateTime(2020, 7, 2, 12, 0, 0),
                        ConventionExpiresOnUtc = new DateTime(2020, 12, 31, 12, 0, 0)
                    },
                    new ServiceConventionProduct
                    {
                        ProductID = 1911,
                        ProductCode = "SPID_IDENTIFICATION_DEVISU_ONLINE",
                        ProductCategoryID = 430,
                        ConventionActivatedOnUtc = new DateTime(2020, 7, 2, 12, 0, 0),
                        ConventionExpiresOnUtc = new DateTime(2020, 12, 31, 12, 0, 0)
                    },
                    new ServiceConventionProduct
                    {
                        ProductID = 1909,
                        ProductCode = "SPID_OTP_MOBILE",
                        ProductCategoryID = 428,
                        ConventionActivatedOnUtc = new DateTime(2020, 7, 2, 12, 0, 0),
                        ConventionExpiresOnUtc = new DateTime(2020, 12, 31, 12, 0, 0)
                    }
                });

                var conventionManager = new ConventionManager(conventionCheckFactory, mockReadModel.Object);

                //Request parameters
                var serviceTypeId = (int)ServiceType.SPID;
                var conventionCode = "PRYSMIAN20";
                var ownerData = new OwnerData() { Email = "test.name@prysmiangroup.com" };

                var result = conventionManager.CheckUserEnabledToConvention(serviceTypeId, conventionCode, ownerData);

                Assert.IsNotNull(result);
                Assert.IsTrue(result.Success);
                Assert.IsNull(result.Message);
            }
            catch (Exception ex)
            {
                while (ex.InnerException != null)
                    ex = ex.InnerException;

                Assert.Fail(ex.Message);
            }
        }
    }
}
