using Aruba.Business.ReadModel;
using Aruba.Interfaces.ReadModel;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using DTO = Aruba.Business.DTO;
using Aruba.Business.DTO.Enums;

namespace Aruba.Workflow.ESecurity.Spid
{
    public class SpidImportHelper
    {
        //private readonly List<string> _PRODUCTSNEEDSHIPMENT = ConfigurationManager.AppSettings["Spid.ProductNeedShipment"].ToListString('|');
        //private readonly string IDENTIFICATIONTYPE = ConfigurationManager.AppSettings["Spid.Import.DefaultIdentificatioType"];
        //private readonly string SHIPPINGCOSTPRODUCTCODE = ConfigurationManager.AppSettings["Spid.ShippingCostProductCode"];
        private readonly List<string> _PRODUCTSNEEDSHIPMENT = ConfigurationManager.AppSettings["Spid.ProductNeedShipment"].ToListString('|');
        private readonly string IDENTIFICATIONTYPE = ConfigurationManager.AppSettings["Spid.Import.DefaultIdentificatioType"];
        private readonly string SHIPPINGCOSTPRODUCTCODE = ConfigurationManager.AppSettings["Spid.ShippingCostProductCode"];
        private string IMPORT_CONVENTION_CODE = ConfigurationManager.AppSettings["Spid.Import.ConventionCodeImportBE"];

        public DTO.ESecurityOrder MapImportOrderToESecurityOrder(DTO.PostImportSpidServiceRequest ImportRequest, CustomerResult Customer)
        {
            DTO.ESecurityOrder order = null;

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
                order = new Business.DTO.ESecurityOrder();

                bool isRenew = ImportRequest.IdentityService == null;

                Business.ReadModel.Enums.PricingType pricingType = Business.ReadModel.Enums.PricingType.FirstPurchase;

                int? IdentityService = null;
                string IdentityTypeCode = string.Empty;
                if (isRenew)
                {   //Getting active identity service
                    var deliveryReadModelInterface = new DELIVERY_ReadModelInterface(null);
                    var spidService = deliveryReadModelInterface.GetSpidIdentityServicesForCustomer(Customer.CustomerCode.ToInt()).FirstOrDefault();
                    if (spidService != null)
                    {
                        IdentityService = spidService.ServiceID;
                        IdentityTypeCode = spidService.SpidIdentityTypeCode;
                    }
                }


                order.AnagraphicData = GetAnagraphicData(Customer);

                order.SpidOrder = new DTO.SpidOrder()
                {
                    ConventionCode = conventionCode,
                    IsAutoRenew = false,
                    RootProductCode = GetProductCode(ImportRequest, Customer.CustomerCode.ToInt()),
                    IdentityRecognitionSelectedCode = IDENTIFICATIONTYPE,
                    PricingType = isRenew ? Business.ReadModel.Enums.PricingType.Upgrade : pricingType,
                    OrderItems = new List<DTO.ESecurityOrderItem>(),
                    SpidIdentityId = IdentityService
                };

                DTO.IdentityService identity = ImportRequest.IdentityService;
                //Check if identity item exist
                if (identity != null)
                {
                    order.SpidOrder.OrderItems.Add(new DTO.ESecurityOrderItem()
                    {
                        IsRoot = true,
                        ProductCode = identity.IdentityTypeCode,
                        Quantity = 1,
                        Duration = identity.DurationYears,
                        PricingType = pricingType
                    });
                }
                else
                {
                    order.SpidOrder.OrderItems.Add(new DTO.ESecurityOrderItem()
                    {
                        IsRoot = true,
                        ProductCode = IdentityTypeCode,
                        Quantity = 1,
                        Duration = 0,
                        PricingType = Business.ReadModel.Enums.PricingType.Renew,
                        Renew_ServiceID = IdentityService
                    });
                }

                //Add otps
                //bool needShipmentData = false;
                if ((ImportRequest.OptServices != null) && (ImportRequest.OptServices.Any()))
                {
                    foreach (DTO.SpidOTPServices item in ImportRequest.OptServices)
                    {
                        string productCode = Enum.GetName(typeof(SpidOtpType), item.OTPType);

                        //Check if shipment need for otp
                        //if (_PRODUCTSNEEDSHIPMENT.Contains(productCode))
                        //{
                        //    needShipmentData = true;
                        //}

                        order.SpidOrder.OrderItems.Add(
                            new DTO.ESecurityOrderItem()
                            {
                                IsRoot = false,
                                ProductCode = productCode,
                                Duration = item.DurationYears,
                                PricingType = pricingType,
                                Quantity = 1
                            });
                    }
                }

                /* le spese di spedizione non vengono mai aggiunte: l'articolo è già stato consegnato
                if (needShipmentData)
                {
                    //Adding shipping cost article
                    order.SpidOrder.OrderItems.Add(
                        new DTO.ESecurityOrderItem()
                        {
                            IsRoot = false,
                            ProductCode = SHIPPINGCOSTPRODUCTCODE,
                            Duration = 0,
                            Quantity = 1,
                            PricingType = pricingType
                        });

                    //adding shipment detail data
                    order.SpidOrder.ShipmentDetail = new DTO.ShipmentDetail()
                    {
                        UseResidenceAddress = true,
                        Name = Customer.CustomerFirstName,
                        LastName = Customer.CustomerLastName,
                        Place = Customer.CustomerBusinessName,
                        CountryCode = Customer.StateCode,
                        ProvinceCode = Customer.ProvinceCode,
                        CityName = Customer.Commune,
                        Address = Customer.Address,
                        ZipCode = Customer.ZipCode,
                        ShipmentPhone = Customer.MobilePhoneNumber.ToStringEx(),
                        ShipmentEmail = Customer.Email
                    };
                }
                */
            }

            return order;
        }

        private string GetProductCode(DTO.PostImportSpidServiceRequest ImportRequest, int CustomerID)
        {
            if (ImportRequest.IdentityService != null)
            {   //If identity is specified use it
                return ImportRequest.IdentityService.IdentityTypeCode;
            }

            // No identity specified get the purchased spid type
            var deliveryReadModelInterface = new DELIVERY_ReadModelInterface(null);
            var spidService = deliveryReadModelInterface.GetSpidIdentityServicesForCustomer(CustomerID).FirstOrDefault();

            if (spidService == null)
            {
                string msg = String.Concat("Upselling order but identity product not found for customer ", CustomerID.ToString());
                MessageCode code = MessageCodesESecurity.ERR_SPID_IMPORT_CREATE_ANAG_ERROR.AddPar(msg);
                throw new Exception(code.Message);
            }

            return spidService.SpidIdentityTypeCode;
        }

        public WebApi.Entities.ApiResponse<bool> ValidateOrder(DTO.ESecurityOrder order, string requestClientIp)
        {
            var webApiCaller = new Aruba.WebApi.Client.WebApiCaller(Aruba.WebApi.Client.WebApiCaller.enWebApiUrlType.Common);

            var apiRequestAuth = Utilities.GetEsecAdminAuthRequest(requestClientIp);
            var apiResponseAuth = webApiCaller.Authenticate(apiRequestAuth);


            webApiCaller = new Aruba.WebApi.Client.WebApiCaller(Aruba.WebApi.Client.WebApiCaller.enWebApiUrlType.ESecurity);
            var apiRequest = Utilities.CreateApiGetRequest<DTO.ESecurityOrder>(apiResponseAuth.Body.SsoToken, order, requestClientIp);

            var apiResponse = webApiCaller.CallEncodedWebApiPost<DTO.ESecurityOrder, bool>(apiRequest,
                            "Order",
                            "PostValidateEsecurityOrder");

            return apiResponse;
        }

        private AnagraficaExtended GetAnagraphicData(CustomerResult customer)
        {
            AnagraficaExtended result = null;

            if (customer != null)
            {
                result = new AnagraficaExtended()
                {
                    Anagrafica = new Anagrafica()
                    {
                        CodCliente = customer.CustomerCode.ToInt(),
                        CodiceFiscale = customer.FiscalCode,
                        CognomeRs = customer.SubjectLegalTypeID == Business.ReadModel.Enums.SubjectLegalType.Company_Business ? customer.CustomerBusinessName : customer.CustomerLastName,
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
            COMM_ReadModelInterface CommSysReadOnly = new COMM_ReadModelInterface(null);
            if (!string.IsNullOrEmpty(conventionCode))
            {
                ConventionData ConventionData = CommSysReadOnly.GetConventionData(conventionCode, DateTime.Now).FirstOrDefault();

                if (ConventionData != null)
                {
                    return ConventionData.ConventionTypeID == Aruba.Business.DTO.Enums.CommConventionType.Import;
                }
            }
            return false;
        }
    }
}
