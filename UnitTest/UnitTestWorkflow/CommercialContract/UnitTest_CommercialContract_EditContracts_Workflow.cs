using Aruba.Business.DTO;
using Aruba.Workflow.Operator;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;

namespace UnitTestWorkflow
{
    [TestClass]
    public class UnitTest_CommercialContract_EditContracts_Workflow : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void WFUpdateCommercialContractInvoicingNote_OK()
        {
            // Instantiate workflow
            var updateContractInvoicingNoteRequest = new UpdateCommercialContractInvoicingNoteRequest
            {
                ContractId = 4221,
                BillingNote = string.Format("testNote: {0}", DateTime.Now)
            };

            var messageBrokerRequest = GetMessageBrokerRequest(updateContractInvoicingNoteRequest, "Aruba", "admin-cart@aruba.it");
            var workflow = new WFUpdateCommercialContractInvoicingNote(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }
        [TestMethod]
        public void WFUpdateCommercialContract_OK()
        {
            // Instantiate workflow
            var contractToUpdate = new CommercialContractUpdate
            {
                ForceNewVersion = false,
                ContractStamp = "637973708844500000",
                ContractId = 1044,
                ContractVersionId = 1,
                CompanyId = 1,
                BrandId = 2,
                LoginId = 10042255,
                ContractCode = "01sTestExpired10",
                OfferCode = null,
                ContractEmail = null,
                NegotiationInProgress = false,
                RenewalFromCustomerArea = false,
                IsDraft = false,
                IsDummy = false,
                ContractDate = System.DateTime.Parse("2022-05-27 00:00:00"),
                ContractDurationMonth = 12,
                IsAutoRenew = false,
                RenewDurationMonth = 0,
                PaymentTermId = 3,
                OneTimePaymentTermId = 3,
                BillingTypeId = 2,
                BillingMonthlyFrequency = null,
                Notes = new List<CommercialContractNote>(),
                BillingNote = null,
                SendMailToCustomer = true,
                IsBillingBody = true,
                IsBillingLocked = false,
                AccountingCode = null,
                SalesOperatorAddressId = null,
                IsBillingPostponed = false,
                IsFlexible = false,
                OfferCodeCurrent = null,
                ContractServices = new List<CommercialContractService>{
                    new CommercialContractService{
                    ServiceId = 21965,
                    ServiceArticleId = 1674,
                    Description = "Basic 1.2",
                    PriceOneTime = (Decimal)0.0,
                    PriceMonthly = (Decimal)15.0,
                    Note = null,
                    Quantity = 1,
                    HasPricesInItemsDetail = true,
                    ServiceMetadataCollection = new List<CommercialContractServiceMetadataItem>(),
                    IsMetadataReady = null,
                    IdPosizioneSAP = 10,
                    ServiceType = (Aruba.Business.DTO.CommercialContractServiceType)(CommercialContractServiceType)1,
                    Items = new List<CommercialContractServiceItem>{
                        new CommercialContractServiceItem{
                            ServiceItemId = 226151,
                            ArticleId = 1672,
                            Description = "Basic 1.2 - Hardware",
                            Quantity = 1,
                            ProductCode = null,
                            IsBaseConfig = false,
                            IsBundle = true,
                            IsMasterServiceArticle = true,
                            IsDiscountArticle = false,
                            PriceOneTime = (Decimal)0.0,
                            PriceMonthly = (Decimal)15.0,
                            IdPosizioneSAP = 20,
                            ActivationDate = null,
                            ExpirationDate = null,
                            IdPosizioneSAPRif = null
                        },
                        new CommercialContractServiceItem{
                            ServiceItemId = 226153,
                            ArticleId = 2582,
                            Description = "connettività flat 10 Mbit/s (garantiti 100%)",
                            Quantity = 1,
                            ProductCode = null,
                            IsBaseConfig = false,
                            IsBundle = true,
                            IsMasterServiceArticle = false,
                            IsDiscountArticle = false,
                            PriceOneTime = null,
                            PriceMonthly = (Decimal)0.0,
                            IdPosizioneSAP = 40,
                            ActivationDate = null,
                            ExpirationDate = null,
                            IdPosizioneSAPRif = null
                        },
                        new CommercialContractServiceItem{
                            ServiceItemId = 226154,
                            ArticleId = 1325,
                            Description = "Hard Disk 160GB SATA",
                            Quantity = 1,
                            ProductCode = null,
                            IsBaseConfig = true,
                            IsBundle = false,
                            IsMasterServiceArticle = false,
                            IsDiscountArticle = false,
                            PriceOneTime = null,
                            PriceMonthly = null,
                            IdPosizioneSAP = null,
                            ActivationDate = null,
                            ExpirationDate = null,
                            IdPosizioneSAPRif = null
                        },
                        new CommercialContractServiceItem{
                            ServiceItemId = 226155,
                            ArticleId = null,
                            Description = "Atom DC",
                            Quantity = 1,
                            ProductCode = "CPNV1",
                            IsBaseConfig = true,
                            IsBundle = false,
                            IsMasterServiceArticle = false,
                            IsDiscountArticle = false,
                            PriceOneTime = null,
                            PriceMonthly = null,
                            IdPosizioneSAP = null,
                            ActivationDate = null,
                            ExpirationDate = null,
                            IdPosizioneSAPRif = null
                        },
                        new CommercialContractServiceItem{
                            ServiceItemId = 226156,
                            ArticleId = null,
                            Description = "2GB RAM",
                            Quantity = 1,
                            ProductCode = "RAMNV1",
                            IsBaseConfig = true,
                            IsBundle = false,
                            IsMasterServiceArticle = false,
                            IsDiscountArticle = false,
                            PriceOneTime = null,
                            PriceMonthly = null,
                            IdPosizioneSAP = null,
                            ActivationDate = null,
                            ExpirationDate = null,
                            IdPosizioneSAPRif = null
                        },
                        new CommercialContractServiceItem{
                            ServiceItemId = 226157,
                            ArticleId = null,
                            Description = "Assemblato",
                            Quantity = 1,
                            ProductCode = "assemblato",
                            IsBaseConfig = true,
                            IsBundle = false,
                            IsMasterServiceArticle = false,
                            IsDiscountArticle = false,
                            PriceOneTime = null,
                            PriceMonthly = null,
                            IdPosizioneSAP = null,
                            ActivationDate = null,
                            ExpirationDate = null,
                            IdPosizioneSAPRif = null
                        },
                        new CommercialContractServiceItem{
                            ServiceItemId = 226158,
                            ArticleId = null,
                            Description = "1 Alimentatore",
                            Quantity = 1,
                            ProductCode = "POWNV1",
                            IsBaseConfig = true,
                            IsBundle = false,
                            IsMasterServiceArticle = false,
                            IsDiscountArticle = false,
                            PriceOneTime = null,
                            PriceMonthly = null,
                            IdPosizioneSAP = null,
                            ActivationDate = null,
                            ExpirationDate = null,
                            IdPosizioneSAPRif = null
                        },
                        new CommercialContractServiceItem{
                            ServiceItemId = 226159,
                            ArticleId = null,
                            Description = "Atom DC",
                            Quantity = 1,
                            ProductCode = "CPNV1_15A",
                            IsBaseConfig = true,
                            IsBundle = false,
                            IsMasterServiceArticle = false,
                            IsDiscountArticle = false,
                            PriceOneTime = null,
                            PriceMonthly = null,
                            IdPosizioneSAP = null,
                            ActivationDate = null,
                            ExpirationDate = null,
                            IdPosizioneSAPRif = null
                        },
                        new CommercialContractServiceItem{
                            ServiceItemId = 226160,
                            ArticleId = null,
                            Description = "2GB RAM",
                            Quantity = 1,
                            ProductCode = "RAMNV1_15A",
                            IsBaseConfig = true,
                            IsBundle = false,
                            IsMasterServiceArticle = false,
                            IsDiscountArticle = false,
                            PriceOneTime = null,
                            PriceMonthly = null,
                            IdPosizioneSAP = null,
                            ActivationDate = null,
                            ExpirationDate = null,
                            IdPosizioneSAPRif = null
                        },
                        new CommercialContractServiceItem{
                            ServiceItemId = 226161,
                            ArticleId = null,
                            Description = "Assemblato",
                            Quantity = 1,
                            ProductCode = "assemblato_15A",
                            IsBaseConfig = true,
                            IsBundle = false,
                            IsMasterServiceArticle = false,
                            IsDiscountArticle = false,
                            PriceOneTime = null,
                            PriceMonthly = null,
                            IdPosizioneSAP = null,
                            ActivationDate = null,
                            ExpirationDate = null,
                            IdPosizioneSAPRif = null
                        },
                        new CommercialContractServiceItem{
                            ServiceItemId = 226162,
                            ArticleId = null,
                            Description = "1 Alimentatore",
                            Quantity = 1,
                            ProductCode = "POWNV1_15A",
                            IsBaseConfig = true,
                            IsBundle = false,
                            IsMasterServiceArticle = false,
                            IsDiscountArticle = false,
                            PriceOneTime = null,
                            PriceMonthly = null,
                            IdPosizioneSAP = null,
                            ActivationDate = null,
                            ExpirationDate = null,
                            IdPosizioneSAPRif = null
                        }
                    }
                },
                    new CommercialContractService{
                        ServiceId = 26249,
                        ServiceArticleId = 1674,
                        Description = "Basic 1.2 new per split",
                        PriceOneTime = (Decimal)15.0,
                        PriceMonthly = (Decimal)45.0,
                        Note = null,
                        Quantity = 1,
                        HasPricesInItemsDetail = true,
                        ServiceMetadataCollection = new List<CommercialContractServiceMetadataItem>(),
                        IsMetadataReady = null,
                        IdPosizioneSAP = 50,
                        ServiceType = (Aruba.Business.DTO.CommercialContractServiceType)(CommercialContractServiceType)1,
                        Items = new List<CommercialContractServiceItem>{
                            new CommercialContractServiceItem{
                                ServiceItemId = 270101,
                                ArticleId = 1672,
                                Description = "Basic 1.2 - Hardware",
                                Quantity = 1,
                                ProductCode = null,
                                IsBaseConfig = false,
                                IsBundle = true,
                                IsMasterServiceArticle = true,
                                IsDiscountArticle = false,
                                PriceOneTime = (Decimal)0.0,
                                PriceMonthly = (Decimal)15.0,
                                IdPosizioneSAP = 60,
                                ActivationDate = null,
                                ExpirationDate = null,
                                IdPosizioneSAPRif = null
                            },
                            new CommercialContractServiceItem{
                                ServiceItemId = 270102,
                                ArticleId = 1678,
                                Description = "Banda 10 Mbit/s FLAT",
                                Quantity = 1,
                                ProductCode = null,
                                IsBaseConfig = false,
                                IsBundle = true,
                                IsMasterServiceArticle = false,
                                IsDiscountArticle = false,
                                PriceOneTime = (Decimal)5.0,
                                PriceMonthly = (Decimal)0.0,
                                IdPosizioneSAP = 70,
                                ActivationDate = null,
                                ExpirationDate = null,
                                IdPosizioneSAPRif = null
                            },
                            new CommercialContractServiceItem{
                                ServiceItemId = 270103,
                                ArticleId = 1325,
                                Description = "Hard Disk 160GB SATA",
                                Quantity = 1,
                                ProductCode = null,
                                IsBaseConfig = true,
                                IsBundle = false,
                                IsMasterServiceArticle = false,
                                IsDiscountArticle = false,
                                PriceOneTime = null,
                                PriceMonthly = null,
                                IdPosizioneSAP = null,
                                ActivationDate = null,
                                ExpirationDate = null,
                                IdPosizioneSAPRif = null
                            },
                            new CommercialContractServiceItem{
                                ServiceItemId = 270104,
                                ArticleId = null,
                                Description = "Atom DC",
                                Quantity = 1,
                                ProductCode = "CPNV1",
                                IsBaseConfig = true,
                                IsBundle = false,
                                IsMasterServiceArticle = false,
                                IsDiscountArticle = false,
                                PriceOneTime = null,
                                PriceMonthly = null,
                                IdPosizioneSAP = null,
                                ActivationDate = null,
                                ExpirationDate = null,
                                IdPosizioneSAPRif = null
                            },
                            new CommercialContractServiceItem{
                                ServiceItemId = 270105,
                                ArticleId = null,
                                Description = "2GB RAM",
                                Quantity = 1,
                                ProductCode = "RAMNV1",
                                IsBaseConfig = true,
                                IsBundle = false,
                                IsMasterServiceArticle = false,
                                IsDiscountArticle = false,
                                PriceOneTime = null,
                                PriceMonthly = null,
                                IdPosizioneSAP = null,
                                ActivationDate = null,
                                ExpirationDate = null,
                                IdPosizioneSAPRif = null
                            },
                            new CommercialContractServiceItem{
                                ServiceItemId = 270106,
                                ArticleId = null,
                                Description = "Assemblato",
                                Quantity = 1,
                                ProductCode = "assemblato",
                                IsBaseConfig = true,
                                IsBundle = false,
                                IsMasterServiceArticle = false,
                                IsDiscountArticle = false,
                                PriceOneTime = null,
                                PriceMonthly = null,
                                IdPosizioneSAP = null,
                                ActivationDate = null,
                                ExpirationDate = null,
                                IdPosizioneSAPRif = null
                            },
                            new CommercialContractServiceItem{
                                ServiceItemId = 270107,
                                ArticleId = null,
                                Description = "1 Alimentatore",
                                Quantity = 1,
                                ProductCode = "POWNV1",
                                IsBaseConfig = true,
                                IsBundle = false,
                                IsMasterServiceArticle = false,
                                IsDiscountArticle = false,
                                PriceOneTime = null,
                                PriceMonthly = null,
                                IdPosizioneSAP = null,
                                ActivationDate = null,
                                ExpirationDate = null,
                                IdPosizioneSAPRif = null
                            },
                            new CommercialContractServiceItem{
                                ServiceItemId = 270108,
                                ArticleId = null,
                                Description = "Atom DC",
                                Quantity = 1,
                                ProductCode = "CPNV1_15A",
                                IsBaseConfig = true,
                                IsBundle = false,
                                IsMasterServiceArticle = false,
                                IsDiscountArticle = false,
                                PriceOneTime = null,
                                PriceMonthly = null,
                                IdPosizioneSAP = null,
                                ActivationDate = null,
                                ExpirationDate = null,
                                IdPosizioneSAPRif = null
                            },
                            new CommercialContractServiceItem{
                                ServiceItemId = 270109,
                                ArticleId = null,
                                Description = "2GB RAM",
                                Quantity = 1,
                                ProductCode = "RAMNV1_15A",
                                IsBaseConfig = true,
                                IsBundle = false,
                                IsMasterServiceArticle = false,
                                IsDiscountArticle = false,
                                PriceOneTime = null,
                                PriceMonthly = null,
                                IdPosizioneSAP = null,
                                ActivationDate = null,
                                ExpirationDate = null,
                                IdPosizioneSAPRif = null
                            },
                            new CommercialContractServiceItem{
                                ServiceItemId = 270110,
                                ArticleId = null,
                                Description = "Assemblato",
                                Quantity = 1,
                                ProductCode = "assemblato_15A",
                                IsBaseConfig = true,
                                IsBundle = false,
                                IsMasterServiceArticle = false,
                                IsDiscountArticle = false,
                                PriceOneTime = null,
                                PriceMonthly = null,
                                IdPosizioneSAP = null,
                                ActivationDate = null,
                                ExpirationDate = null,
                                IdPosizioneSAPRif = null
                            },
                            new CommercialContractServiceItem{
                                ServiceItemId = 270111,
                                ArticleId = null,
                                Description = "1 Alimentatore",
                                Quantity = 1,
                                ProductCode = "POWNV1_15A",
                                IsBaseConfig = true,
                                IsBundle = false,
                                IsMasterServiceArticle = false,
                                IsDiscountArticle = false,
                                PriceOneTime = null,
                                PriceMonthly = null,
                                IdPosizioneSAP = null,
                                ActivationDate = null,
                                ExpirationDate = null,
                                IdPosizioneSAPRif = null
                            },
                            new CommercialContractServiceItem{
                                ServiceItemId = 270112,
                                ArticleId = 1330,
                                Description = "2 dischi SATA 3,5\\ 1 TB aggiuntivi",
                                Quantity = 1,
                                ProductCode = null,
                                IsBaseConfig = false,
                                IsBundle = false,
                                IsMasterServiceArticle = false,
                                IsDiscountArticle = false,
                                PriceOneTime = (Decimal)10.0,
                                PriceMonthly = (Decimal)30.0,
                                IdPosizioneSAP = 80,
                                ActivationDate = null,
                                ExpirationDate = null,
                                IdPosizioneSAPRif = null
                            }
                        }
                    }
                },
                IdDocumento = null,
                CodiceCIG = null,
                IsBillingManually = false,
                ForcedActivationDate = null,
                ContractExpirationDate = System.DateTime.Parse("2023-08-25T00:00:00"),
                Attachments = new List<CommercialContractAttachmentInfo>()
            };

            var messageBrokerRequest = GetMessageBrokerRequest(contractToUpdate, "Aruba", "admin-cart@aruba.it");
            var workflow = new WFUpdateCommercialContract(messageBrokerRequest);
            workflow.OnExecuteWorkflow = MockOnExecuteWorkflow;
            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }
    }
}