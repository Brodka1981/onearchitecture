using Aruba;
using Aruba.Business.DTO;
using Aruba.Business.DTO.Enums;
using Aruba.Business.ReadModel;
using System;
using System.Collections.Generic;
using System.Linq;

namespace UnitTestInterface.Esecurity
{
    public class SpidImportHelper
    {
        private readonly string IDENTIFICATIONTYPE = "SPID_IDENTIFICATION_PERSON";
        private string IMPORT_CONVENTION_CODE = "IMPFORUM18";
        private string IMPORT_RENEW_CONVENTION_CODE = "IMPCDRL22";

        public ESecurityOrder MapImportOrderToESecurityOrder(PostImportSpidServiceRequest ImportRequest, CustomerResult Customer)
        {
            ESecurityOrder order = null;

            //Manage convention
            string conventionCode = IMPORT_CONVENTION_CODE;
            if (!String.IsNullOrWhiteSpace(ImportRequest.ConventionCode))
            {
                conventionCode = ImportRequest.ConventionCode;
                if (!IsImportedConvention(conventionCode))
                {
                    conventionCode = IMPORT_CONVENTION_CODE;
                }
            }

            if ((ImportRequest != null) && (Customer != null))
            {
                order = new ESecurityOrder();

                bool isUpgrade = ImportRequest.IdentityService == null;
                //TODO
                bool isRenew = conventionCode.Equals(IMPORT_RENEW_CONVENTION_CODE);

                Aruba.Business.ReadModel.Enums.PricingType pricingType = Aruba.Business.ReadModel.Enums.PricingType.FirstPurchase;

                int? IdentityService = null;
                string IdentityTypeCode = string.Empty;
                if (isUpgrade)
                {
                    //Getting active identity service
                    //var deliveryReadModelInterface = new DELIVERY_ReadModelInterface(null);
                    //var spidService = deliveryReadModelInterface.GetSpidIdentityServicesForCustomer(Customer.CustomerCode.ToInt()).FirstOrDefault();
                    //if (spidService != null)
                    //{
                    //    IdentityService = spidService.ServiceID;
                    //    IdentityTypeCode = spidService.SpidIdentityTypeCode;
                    //}
                }


                order.AnagraphicData = GetAnagraphicData(Customer);

                order.SpidOrder = new Aruba.Business.DTO.SpidOrder()
                {
                    ConventionCode = conventionCode,
                    IsAutoRenew = false,
                    RootProductCode = GetProductCode(ImportRequest, Customer.CustomerCode.ToInt()),
                    IdentityRecognitionSelectedCode = IDENTIFICATIONTYPE,
                    PricingType = isUpgrade ? Aruba.Business.ReadModel.Enums.PricingType.Upgrade : isRenew ? Aruba.Business.ReadModel.Enums.PricingType.Renew : pricingType,
                    OrderItems = new List<ESecurityOrderItem>(),
                    SpidIdentityId = isRenew ? null : IdentityService
                };

                IdentityService identity = ImportRequest.IdentityService;
                //Check if identity item exist
                if (identity != null)
                {
                    order.SpidOrder.OrderItems.Add(new ESecurityOrderItem()
                    {
                        IsRoot = true,
                        ProductCode = identity.IdentityTypeCode.ToString(),
                        Quantity = 1,
                        Duration = identity.DurationYears,
                        PricingType = isRenew ? Aruba.Business.ReadModel.Enums.PricingType.Renew : pricingType
                    });
                }
                else
                {
                    order.SpidOrder.OrderItems.Add(new ESecurityOrderItem()
                    {
                        IsRoot = true,
                        ProductCode = IdentityTypeCode,
                        Quantity = 1,
                        Duration = 0,
                        PricingType = Aruba.Business.ReadModel.Enums.PricingType.Renew,
                        Renew_ServiceID = IdentityService
                    });
                }

                //Add otps
                if (ImportRequest.OptServices != null && ImportRequest.OptServices.Any())
                {
                    foreach (SpidOTPServices item in ImportRequest.OptServices)
                    {
                        string productCode = Enum.GetName(typeof(SpidOtpType), item.OTPType);

                        order.SpidOrder.OrderItems.Add(
                            new ESecurityOrderItem()
                            {
                                IsRoot = false,
                                ProductCode = productCode,
                                Duration = item.DurationYears,
                                PricingType = isRenew ? Aruba.Business.ReadModel.Enums.PricingType.Renew : pricingType,
                                Quantity = 1
                            });
                    }
                }

                //Add l3
                if (ImportRequest.L3Services != null && ImportRequest.L3Services.Any())
                {
                    foreach (SpidL3Services item in ImportRequest.L3Services)
                    {
                        string productCode = Enum.GetName(typeof(SpidL3Type), item.Type);

                        order.SpidOrder.OrderItems.Add(
                            new ESecurityOrderItem()
                            {
                                IsRoot = false,
                                ProductCode = productCode,
                                Duration = item.DurationYears,
                                PricingType = isRenew ? Aruba.Business.ReadModel.Enums.PricingType.Renew : pricingType,
                                Quantity = 1
                            });
                    }
                }
            }

            return order;
        }

        private string GetProductCode(PostImportSpidServiceRequest ImportRequest, int CustomerID)
        {
            if (ImportRequest.IdentityService != null)
            {   //If identity is specified use it
                return ImportRequest.IdentityService.IdentityTypeCode.ToString();
            }

            //No identity specified get the purchased spid type
            //var deliveryReadModelInterface = new DELIVERY_ReadModelInterface(null);
            //var spidService = deliveryReadModelInterface.GetSpidIdentityServicesForCustomer(CustomerID).FirstOrDefault();

            //if (spidService == null)
            //{
            //    string msg = String.Concat("Upselling order but identity product not found for customer ", CustomerID.ToString());
            //    MessageCode code = MessageCodesESecurity.ERR_SPID_IMPORT_CREATE_ANAG_ERROR.AddPar(msg);
            //    throw new Exception(code.Message);
            //}

            return "SPID_IDENTITY_INDIVIDUAL";
        }

        private AnagraficaExtended GetAnagraphicData(CustomerResult customer)
        {
            AnagraficaExtended result = null;

            if (customer != null)
            {
                result = new AnagraficaExtended()
                {
                    Anagrafica = new Aruba.Business.ReadModel.Anagrafica()
                    {
                        CodCliente = customer.CustomerCode.ToInt(),
                        CodiceFiscale = customer.FiscalCode,
                        CognomeRs = customer.SubjectLegalTypeID == Aruba.Business.ReadModel.Enums.SubjectLegalType.Company_Business ? customer.CustomerBusinessName : customer.CustomerLastName,
                        Nome = customer.CustomerFirstName,
                        Email = customer.Email,
                        Fax = customer.FaxNumber.ToStringEx(),
                        Telefono = customer.PhoneNumber.ToStringEx(),
                        Cell = customer.MobilePhoneNumber.ToStringEx(),
                        Comune = customer.Commune,
                        IDAnagrafica = customer.CustomerCode.ToInt(),
                        Provincia = customer.ProvinceCode,
                        Stato = customer.StateCode,
                        Indirizzo = customer.Address,
                        Importato = 0,
                        PartitaIva = customer.VatNumber1,
                        IDTipoUtenteAnagrafica = (int)customer.SubjectLegalTypeID,
                        UserName = customer.UserName
                    }
                };

            }

            return result;
        }

        public bool IsImportedConvention(string conventionCode)
        {
            return true;
        }
    }
}
