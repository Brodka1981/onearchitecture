using Aruba;
using Aruba.Business.DTO;
using Aruba.WebApi.Operator.Controllers.CommercialContract;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Net.Http;

namespace UnitTestWebApi
{
    [TestClass]
    public class UnitTest_WebApi_CommercialContracts : UnitTest_WebApi_Base<CommercialContractController>
    {
        [TestMethod]
        public void Test_GetCommercialContractsCloud_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetCommercialContractsCloud");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPI
            var apiResponse = Controller.GetCommercialContractsCloud();
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void Test_GetCommercialContracts_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetCommercialContracts");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPI
            var apiResponse = Controller.GetCommercialContracts();
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void Test_GetCommercialContract_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetCommercialContract");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPI
            var contractId = 1948;
            var apiResponse = Controller.GetCommercialContract(contractId);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void Test_GetCommercialContractEvasion_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetCommercialContractEvasion");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPI
            //var contractId = 117;
            var apiResponse = Controller.GetCommercialContractEvasion(1948, null);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void Test_GetCommercialContractInvoicingDetails_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetCommercialContractInvoicingDetails");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPI
            var contractId = 87;
            var apiResponse = Controller.GetCommercialContractInvoicingDetails(contractId, 1);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void Test_GetArticles_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetArticles");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPI
            var apiResponse = Controller.GetArticles();
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void Test_GetInitialServerConfiguration_NewArch_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetInitialServerConfiguration");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPI
            //1915
            var apiResponse = Controller.GetInitialServerConfiguration(1, 6821);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void Test_GetInitialServerConfiguration_OldArch_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetInitialServerConfiguration");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPI
            var apiResponse = Controller.GetInitialServerConfiguration(1, 1372);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void Test_GetSearchLookup_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetSearchLookup");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPI
            var apiResponse = Controller.GetSearchLookup();
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void Test_GetEvasionLookup_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetEvasionLookup");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPI
            var apiResponse = Controller.GetEvasionLookup();
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }


        [TestMethod]
        public void Test_GetEditorLookup_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetEditorLookup");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPI
            var apiResponse = Controller.GetEditorLookup();
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void Test_GetCloudOrderDetail_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetCloudOrderDetail");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPI
            var orderId = 34189330;
            var apiResponse = Controller.GetOrderDetail(orderId);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void Test_GetAssignedServices_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetAssignedServices");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPI
            var serviceId = 613;
            var apiResponse = Controller.GetAssignedServices(serviceId);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void Test_GetMultiOrders_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetMultiOrders");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPI
            var apiResponse = Controller.GetMultiOrders(320);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void Test_PostAssignServiceResources_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Post, "PostAssignServiceResources");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            var assignedResources = new CommercialContractServiceAssignedResources()
            {
                AssignedResources = new List<CommercialContractServiceItemAssignedResource>
                {
                    new CommercialContractServiceItemAssignedResource
                    {
                        ArticleId = 3235,
                        Quantity = 1,
                        ResourceAssignDate = new DateTime(2017,2,13),
                        ResourceCode = "1001-9557",
                        ResourceIsCustomProduct = false,
                        ServiceItemId = 10942
                    },
                    new CommercialContractServiceItemAssignedResource
                    {
                        ArticleId = 3235,
                        Quantity = 1,
                        ResourceAssignDate = new DateTime(2017,2,13),
                        ResourceCode = "1001-9557",
                        ResourceIsCustomProduct = false,
                        ServiceItemId = 10943
                    }
                },
                ContractId = 410,
                ContractServiceId = 1589,
                ContractVersionId = 1,
                LoginId = 1225985
            };

            // Call WebAPI
            var apiResponse = Controller.PostAssignServiceResources(assignedResources);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void Test_PostContractEvasion_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "PostContractEvasion");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPI

            var stringParameter = "{\"ContractId\":1115,\"VersionId\":1,\"EvasionDate\":\"2022-02-15T01:00:00+01:00\",\"ResourceAssignmentDatesKind\":0,\"ServiceItemsToEvade\":[{\"ServiceId\":23868,\"ServiceItemId\":246097},{\"ServiceId\":23868,\"ServiceItemId\":246098},{\"ServiceId\":23868,\"ServiceItemId\":246099},{\"ServiceId\":23868,\"ServiceItemId\":246109},{\"ServiceId\":23868,\"ServiceItemId\":246110}],\"ServiceItemSubstitutions\":null,\"SendMail\":null}";
            Aruba.Business.DTO.CommercialContractEvasion parameter = JsonSerializer.StringToObject<Aruba.Business.DTO.CommercialContractEvasion>(stringParameter);
            var apiResponse = Controller.PostContractEvasion(parameter);

/*            var apiResponse = Controller.PostContractEvasion(new Aruba.Business.DTO.CommercialContractEvasion
            {
                ContractId = 411,
                VersionId = 1,
                ServiceItemsToEvade = new List<ServiceItemToEvade>
                {
                    new ServiceItemToEvade
                    {
                        ServiceId = 1591,
                        ServiceItemId = 10945
                    },
                    new ServiceItemToEvade
                    {
                        ServiceId = 1591,
                        ServiceItemId = 10946
                    },
                    new ServiceItemToEvade
                    {
                        ServiceId = 1591,
                        ServiceItemId = 10947
                    },
                    new ServiceItemToEvade
                    {
                        ServiceId = 1591,
                        ServiceItemId = 10948
                    },
                    new ServiceItemToEvade
                    {
                        ServiceId = 1591,
                        ServiceItemId = 10949
                    },
                    new ServiceItemToEvade
                    {
                        ServiceId = 1591,
                        ServiceItemId = 10950
                    }
                }
*/
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void Test_PostContractEvasion_WithSubstitution_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "PostContractEvasion");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPI
            var apiResponse = Controller.PostContractEvasion(new Aruba.Business.DTO.CommercialContractEvasion()
            {
                ContractId = 112,
                VersionId = 1,
                ServiceItemSubstitutions = new Aruba.Business.DTO.ServiceItemSubstitutions
                {
                    ServiceItemsToSubstitute = new List<Aruba.Business.DTO.ServiceItemSubstitution>
                    {
                        new Aruba.Business.DTO.ServiceItemSubstitution() { CommContractsServicesItemsId = 2702, OldArticleId = 2584, NewArticleId = 1678 },
                        new Aruba.Business.DTO.ServiceItemSubstitution() { CommContractsServicesItemsId = 2712, OldArticleId = 2931, NewArticleId = 899 },
                        new Aruba.Business.DTO.ServiceItemSubstitution() { CommContractsServicesItemsId = 2713, OldArticleId = 2090, NewArticleId = 2063 }
                    }
                }
            });
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void Test_PostContractServiceMetadata_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Post, "PostContractServiceMetadata");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPI
            var apiResponse = Controller.PostContractServiceMetadata(new Aruba.Business.DTO.CommercialContractServiceMetadataCollection
            {
                ContractId = 218,
                ContractVersionId = 2,
                ServiceMetadataCollection = new List<Aruba.Business.DTO.CommercialContractServiceMetadata>
                {
                    new Aruba.Business.DTO.CommercialContractServiceMetadata
                    {
                        ServiceId = 594,
                        MetadataItems = new List<Aruba.Business.DTO.CommercialContractServiceMetadataItem>
                        {
                            new Aruba.Business.DTO.CommercialContractServiceMetadataItem
                            {
                                ContractServicesMetadataDefinitionId = 25,
                                Key = "Datacenter",
                                Value = "8"
                            },
                            new Aruba.Business.DTO.CommercialContractServiceMetadataItem
                            {
                                ContractServicesMetadataDefinitionId = 27,
                                Key = "Cell",
                                Value = "199"
                            },
                            new Aruba.Business.DTO.CommercialContractServiceMetadataItem
                            {
                                ContractServicesMetadataDefinitionId = 28,
                                Key = "NomeOrganizzazione",
                                Value = "2"
                            },
                            new Aruba.Business.DTO.CommercialContractServiceMetadataItem
                            {
                                ContractServicesMetadataDefinitionId = 29,
                                Key = "Username",
                                Value = "199"
                            },
                            new Aruba.Business.DTO.CommercialContractServiceMetadataItem
                            {
                                ContractServicesMetadataDefinitionId = 30,
                                Key = "Password",
                                Value = "2"
                            }
                        }
                    }
                }
            });

            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void Test_PostContractServiceMetadata_KO()
        {
            // Configure controller
            ConfigureController(HttpMethod.Post, "PostContractServiceMetadata");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPI
            var apiResponse = Controller.PostContractServiceMetadata(new Aruba.Business.DTO.CommercialContractServiceMetadataCollection
            {
                ContractId = 218,
                ContractVersionId = 2,
                //ContractVersionId = 1,
                ServiceMetadataCollection = new List<Aruba.Business.DTO.CommercialContractServiceMetadata>
                {
                    new Aruba.Business.DTO.CommercialContractServiceMetadata
                    {
                        ServiceId = 467,
                        //ServiceId = 594,
                        MetadataItems = new List<Aruba.Business.DTO.CommercialContractServiceMetadataItem>
                        {
                            new Aruba.Business.DTO.CommercialContractServiceMetadataItem
                            {
                                ContractServicesMetadataDefinitionId = 25,
                                Key = "Datacenter",
                                Value = "10"
                                //Value = "8"
                            },
                            //new Aruba.Business.DTO.CommercialContractServiceMetadataItem
                            //{
                            //    ContractServicesMetadataDefinitionId = 27,
                            //    Key = "Cell2222",
                            //    Value = "199"
                            //},
                            //new Aruba.Business.DTO.CommercialContractServiceMetadataItem
                            //{
                            //    ContractServicesMetadataDefinitionId = 28,
                            //    Key = "NomeOrganizzazione",
                            //    Value = "2"
                            //},
                            //new Aruba.Business.DTO.CommercialContractServiceMetadataItem
                            //{
                            //    ContractServicesMetadataDefinitionId = 29,
                            //    Key = "Username",
                            //    Value = "199"
                            //},
                            //new Aruba.Business.DTO.CommercialContractServiceMetadataItem
                            //{
                            //    ContractServicesMetadataDefinitionId = 30,
                            //    Key = "Password",
                            //    Value = "2"
                            //}
                        }
                    }
                }
            });

            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void Test_PostAttachmentFile_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Post, "PostAttachmentFile");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Arrange object
            var attachment = new Aruba.Business.ReadModel.CommercialContractAttachment()
            {
                Filename = "TestFile.txt",
                Content = new byte[5000000]
            };

            // Call WebAPI
            var apiResponse = Controller.PostAttachmentFile(attachment);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void Test_GetCommercialContractVision_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetCommercialContractVision");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPI
            var apiResponse = Controller.GetCommercialContractVision(1110, 2);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void Test_GetOperatorAddresses_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetOperatorAddresses");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPI
            var apiResponse = Controller.GetOperatorAddresses();
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void Test_PostOperatorAddress_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Post, "PostOperatorAddress");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPI
            var operatorAddressInfo = new Aruba.Business.DTO.CommercialContractOperatorAddressInfo
            {
                Email = "test@test.it",
                IsCustomerCare = true,
                IsOperator = true,
                IsAccounting = true,
            };
            var apiResponse = Controller.PostOperatorAddress(operatorAddressInfo);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void Test_PutOperatorAddress_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Put, "PutOperatorAddress");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPI
            var operatorAddressInfo = new Aruba.Business.DTO.CommercialContractOperatorAddressInfo
            {
                OperatorAddressId = 3,
                Email = "test2@test.it",
                IsCustomerCare = true,
                IsOperator = true,
                IsAccounting = true,
            };
            var apiResponse = Controller.PutOperatorAddress(operatorAddressInfo);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void Test_DeleteOperatorAddress_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Delete, "DeleteOperatorAddress");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPI
            int operatorAddressId = 10;

            var apiResponse = Controller.DeleteOperatorAddress(operatorAddressId);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void Test_GetExpiredContracts_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Delete, "DeleteOperatorAddress");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPI
            var apiResponse = Controller.GetExpiredContracts();
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void Test_GetExpiredResources_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Delete, "DeleteOperatorAddress");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPI
            var apiResponse = Controller.GetExpiredResources();
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void Test_GetServicesFromExpiredContract_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Delete, "DeleteOperatorAddress");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPI
            var contractId = 411;

            var apiResponse = Controller.GetServicesFromExpiredContract(contractId);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void Test_GetServicesFromExpiredResource_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Delete, "DeleteOperatorAddress");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPI
            var contractId = 411;

            var apiResponse = Controller.GetServicesFromExpiredResource(contractId);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void Test_PostMarkServiceExternal_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Post, "PostMarkServiceExternal");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPI
            var markServiceExternalRequest = new Aruba.Business.DTO.MarkServiceExternalRequest
            {
                ServiceId = 123
            };
            var apiResponse = Controller.PostMarkServiceExternal(markServiceExternalRequest);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void Test_PostCancelService_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Post, "PostCancelService");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPI
            var cancelServiceRequest = new Aruba.Business.DTO.CancelServiceRequest
            {
                ServiceId = 123
            };
            var apiResponse = Controller.PostCancelService(cancelServiceRequest);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void Test_PostMarkItemExternal_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Post, "PostMarkItemExternal");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPI
            var markItemExternalRequest = new Aruba.Business.DTO.MarkItemExternalRequest
            {
                ItemIds = new List<int>() { 123 }
            };
            var apiResponse = Controller.PostMarkItemExternal(markItemExternalRequest);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void Test_PostCancelItem_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Post, "PostCancelItem");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPI
            var cancelItemRequest = new Aruba.Business.DTO.CancelItemRequest
            {
                ServiceId = 1606,
                ItemIds = new List<int>() { 11042, 11044 }
            };

            var apiResponse = Controller.PostCancelItem(cancelItemRequest);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void Test_GetCustomerDetails_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetCustomerDetails");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPI
            var apiResponse = Controller.GetCustomerDetails(1020984); // 24884@aruba.it
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void Test_PutContractInvoicingNote_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Put, "PutContractInvoicingNote");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPI
            var updateInvoicingNoteRequest = new UpdateCommercialContractInvoicingNoteRequest
            {
                ContractId = 4221,
                BillingNote = string.Format("testNote: {0}", DateTime.Now)
            };

            var apiResponse = Controller.PutContractInvoicingNote(updateInvoicingNoteRequest);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }
    }
}