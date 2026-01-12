using Aruba.Business.DTO;
using Aruba.Business.ReadModel;
using Aruba.Business.ReadModel.Enums;
using Aruba.Business.ReadModel.TECHNORAIL.ESecurity.Spid;
using Aruba.Interfaces.Common;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.ServiceReferences;
using Aruba.Technorail.DAL;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.Entity.Core.Objects;
using System.IO;
using System.Linq;
using ServiceBillingData = Aruba.Business.ReadModel.ServiceBillingData;
using ServiceOwnerData = Aruba.Business.ReadModel.ServiceOwnerData;

namespace Aruba.Interfaces.ReadModel
{
    public partial class TECHNO_COMM_ReadModelInterface : ModelInterfaceBase
    {
        private ArubaTechnorailDAL dal;

        public TECHNO_COMM_ReadModelInterface(UserContext userContext)
            : base(userContext)
        {
            this.dal = new ArubaTechnorailDAL();
        }

        public TECHNO_COMM_ReadModelInterface(UserContext userContext, ArubaTechnorailDAL dal)
            : base(userContext)
        {
            this.dal = dal;
        }

        public void SetDAL(ArubaTechnorailDAL dal)
        {
            this.dal = dal;
        }

        public int GetSalesAreaIdByName(string salesAreaName)
        {
            return dal.ArubaTechnorailContext.USP_GetIdAreaVendita(salesAreaName).FirstOrDefault().Value;
        }

        public List<ItemDetails> GetItemDetails(int orderID)
        {
            var result = dal.ArubaTechnorailContext.USP_GetItemDetails(orderID).ToList();
            if (result != null && result.Any())
            {
                return result.Select(r => new ItemDetails()
                {
                    ItemID = r.IDItems,
                    OrderID = r.IDOrdine,
                    ArticleID = r.IDArticolo,
                    ArticleDescription = r.DescrizioneArt,
                    SaleAreaID = r.IDAreaVendita,
                    AnagFatID = r.IDAnagFat,
                    Cost = r.Costo,
                    FutureCost = r.CostoFuturo,
                    Duration = r.Durata,
                    Quantity = r.Quantita,
                    LinkID = r.IDCollegamento,
                    SaleTypeID = r.IDTipoVendita,
                    OrderedPackageID = r.IDPacchettoOrdinato
                }).ToList();
            }
            else
            {
                return null;
            }
        }

        public List<ItemDetails> GetItemsByOrderIds(int[] orderIds)
        {
            var result = dal.ArubaTechnorailContext.USP_GetItemsByOrderIds(orderIds.Any() ? string.Join(",", orderIds) : null).ToList();
            return result?.Select(r => new ItemDetails()
            {
                ItemID = r.IDItems,
                OrderID = r.IDOrdine,
                ArticleID = r.IDArticolo,
                ArticleDescription = r.DescrizioneArt,
                SaleAreaID = r.IDAreaVendita,
                AnagFatID = r.IDAnagFat,
                Cost = r.Costo,
                FutureCost = r.CostoFuturo,
                Duration = r.Durata,
                Quantity = r.Quantita,
                LinkID = r.IDCollegamento,
                SaleTypeID = r.IDTipoVendita,
                OrderedPackageID = r.IDPacchettoOrdinato
            }).ToList();
        }

        public OrderDetails GetOrderDetail(int orderId)
        {
            return dal
                .ArubaTechnorailContext
                .USP_Order_GetOrderByOrderID(orderId)
                .Select(o => new OrderDetails()
                {
                    Annullato = o.Annullato,
                    DataAttivazione = o.DataAttivazione,
                    DataScadenza = o.DataScadenza,
                    IDAliquotaIVA = o.IDAliquotaIVA,
                    IDArticolo = o.IDArticolo,
                    DataOrdine = o.DataOrdine,
                    IDArticoloConversione = o.IDArticoloConversione,
                    IDArticoloServizioOrdine = o.IDArticoloServizioOrdine,
                    IDOrdine = o.IDOrdine,
                    IDAnagrafica = o.IDAnagrafica,
                    IDValuta = o.IDValuta,
                    IpAddress = o.IpAddress,
                    LastUPDData = o.LastUPDData,
                    ServizioPrecedente = o.ServizioPrecedente,
                    TipoConversione = o.TipoConversione,
                    IDRivAna = o.IDRivAna,
                    FlagDateOK = o.FlagDateOK,
                    FlagFatturaChiusura = o.FlagFatturaChiusura,
                    FlagPerditaCredito = o.FlagPerditaCredito,
                    IDPacchettoOrdinato = o.IDPacchettoOrdinato,
                    IDPagamento = o.IDPagamento,
                    TipoPagamento = o.TipoPagamento,
                })
                .FirstOrDefault();

        }

        /// <summary>
        /// Sulle identità non rinnovate ma estese torna true
        /// </summary>
        /// <param name="itemId"></param>
        /// <returns></returns>
        public bool IsItemExtended(int itemId)
        {
            var orderLines = dal.ArubaTechnorailContext.W_SPID_Ordini.Where(x => x.IDItems.Equals(itemId)).ToList();
            if (orderLines.Any())
            {
                return orderLines.Single().Estensione.GetValueOrDefault();
            }
            return false;
        }

        /// <summary>
        /// Get total of Order or Multiorder
        /// </summary>
        /// <param name="orderID">OrderId or MultiorderId</param>
        /// <returns></returns>
        public OrderTotal GetOrderTotal(string orderID)
        {
            var result = dal.ArubaTechnorailContext.USP_GetOrderTotal(orderID).FirstOrDefault();
            if (result != null && result.Totale.HasValue)
            {
                return new OrderTotal()
                {
                    TotalWithoutVat = decimal.Round(result.Totale.Value, 2),
                    TotalWithVat = decimal.Round(result.Totale.Value * (1 + (result.PercentualeIVA ?? 0) / 100), 2),
                    VatRate = result.PercentualeIVA ?? 0,
                    CurrencyCode = result.Valuta,
                    CustomerId = result.IDAnagrafica.Value.ToInt(),
                    PaymentId = result.IDPagamento,
                    Duration = result.Durata ?? 0
                };
            }
            return null;
        }

        public string GetNewIdMultiOrdine()
        {
            var returnValue = new ObjectParameter("return", typeof(int));
            var res = dal.ArubaTechnorailContext.USP_GET_NewIDMultiOrdine(returnValue);
            return res.FirstOrDefault();
        }

        public bool IsCustomerValid(int loginId)
        {
            var isValid = false;
            var customer = dal.ArubaTechnorailContext.USP_Anagrafica_GetCustomerDetail(loginId).SingleOrDefault();

            if (customer == null)
            {
                return isValid;
            }

            isValid = true;

            isValid &= !string.IsNullOrWhiteSpace(customer.BussinesName);
            isValid &= !string.IsNullOrWhiteSpace(customer.Address);
            isValid &= !string.IsNullOrWhiteSpace(customer.Commune);
            isValid &= !string.IsNullOrWhiteSpace(customer.ProvinceCode);
            isValid &= !string.IsNullOrWhiteSpace(customer.StateCode);
            isValid &= !string.IsNullOrWhiteSpace(customer.ZipCode);
            isValid &= !string.IsNullOrWhiteSpace(customer.PhoneNumber);
            isValid &= !string.IsNullOrWhiteSpace(customer.Email);

            // Indyvidual
            if (customer.CustomerTypeId == 1)
            {
                isValid &= !string.IsNullOrWhiteSpace(customer.FirstName);
                isValid &= !string.IsNullOrWhiteSpace(customer.FiscalCode);
            }
            else
            {
                isValid &= !string.IsNullOrWhiteSpace(customer.VatNumber);
            }

            return isValid;
        }

        public List<int> GetOrdersCreatedFromDays(string tableNameLink, int daysFromOrder)
        {
            return dal.ArubaTechnorailContext.USP_GetOrdersCreatedFromDays(tableNameLink, daysFromOrder)
                .Select(a => a.Value)
                .ToList();
        }


        public MultiOrderDetail GetMultiorderdetail(string multiOrderId)
        {
            var lstBase = dal.ArubaTechnorailContext.USP_GetMultiorderDetail(multiOrderId).ToList();
            var multiorderDetail = new MultiOrderDetail();
            multiorderDetail.MultiOrderId = multiOrderId;

            multiorderDetail.Orders = lstBase.Select(o => new OrderDetail()
            {
                Cancelled = o.order_Annullato ?? false,
                OrderId = o.order_IDOrdine,
                Items = lstBase.Where(i => i.order_IDOrdine == o.order_IDOrdine)
                    .Select(i => new ItemDetail()
                    {
                        ArticleId = i.item_IDArticolo ?? 0,
                        Duration = i.item_Durata,
                        EndDate = i.item_DataFineCompetenza,
                        EvasionDate = i.item_DataEvasione,
                        FuturePrice = i.item_CostoFuturo,
                        IsInvoicingClosed = i.item_FlagFatturaChiusura,
                        IsRenew = i.item_Rinnovo > 0 ? true : false,
                        ItemId = i.item_IDItems,
                        OrderedPackageId = i.item_IDPacchettoOrdinato,
                        PaymentId = i.item_IDPagamento,
                        PaymentTypeId = i.item_IDTipoPagamenti,
                        Price = i.item_Costo ?? 0,
                        SalesTypeId = i.item_IDTipoVendita,
                        ServiceLinkId = i.item_IdCollegamento,
                        ServiceLinkTableName = i.item_NomeTabCollegamento,
                        StartDate = i.item_DataInizioCompetenza

                    }).ToList()
            })
            .GroupBy(x => new { x.OrderId })
            .Select(x => x.First()).ToList();

            return multiorderDetail;
        }

        public List<ArubaPromotion> GetArubaActivePromotions()
        {
            return dal.ArubaTechnorailContext.USP_GetPromozioniAttive()
                .Select(a => new ArubaPromotion()
                {
                    PromotionID = a.IDPromozione,
                    Description = a.Descrizione,
                    ServiceTypeID = a.IDTabellaServizio,
                    StartDate = a.DataInizio,
                    EndDate = a.DataFine,
                    PromotionCode = a.CodicePromozione
                })
                .ToList();
        }

        public ServiceBillingData GetBillingData(int serviceId, string serviceTableName)
        {
            return dal.ArubaTechnorailContext.USP_GetBillingData(serviceId, serviceTableName)
                .Select(b => new ServiceBillingData()
                {
                    Address = b.Indirizzo,
                    BillingDataId = b.IDDatiFatturazioneServizio,
                    City = b.Comune,
                    Country = b.Stato,
                    CustomerId = b.IdAnagrafica,
                    DocumentNumber = b.DocumentoIdentita,
                    Email = b.Email,
                    FaxNumber = b.Fax,
                    FiscalCode = b.CodiceFiscale,
                    LastUpdateDate = b.LastUpdate,
                    Name = b.Nome,
                    PhoneNumber = b.Tel,
                    Province = b.Pr,
                    ServiceTabId = b.IDTabServizio,
                    ServiceTabName = b.NomeTabServizio,
                    SurName = b.CognomeRs,
                    UserTypeFatDes = b.DescrizioneUtenteFat,
                    UserTypeFatId = b.IDTipoUtenteFat,
                    VatNumber = b.PartitaIva,
                    ZipCode = b.Cap
                })
                .FirstOrDefault();
        }

        /// <summary>
        /// Get Billing data by billing data ID or customer ID
        /// </summary>
        /// <param name="billingDataID">The billing data ID to get</param>
        /// <param name="customerID">The customer ID to get his billing data</param>
        /// <returns>GetBillingData</returns>
        public ServiceBillingData GetBillingData(int? billingDataID, int? customerID)
        {
            return dal.ArubaTechnorailContext.USP_GetBillingDataByIDOrCustomerID(billingDataID, customerID)
                .Select(b => new ServiceBillingData()
                {
                    Address = b.Indirizzo,
                    BillingDataId = b.IDDatiFatturazioneServizio,
                    City = b.Comune,
                    Country = b.Stato,
                    CustomerId = b.IDAnagrafica,
                    DocumentNumber = b.DocumentoIdentita,
                    Email = b.Email,
                    FaxNumber = b.Fax,
                    FiscalCode = b.CodiceFiscale,
                    LastUpdateDate = b.LastUpdate,
                    Name = b.Nome,
                    PhoneNumber = b.Tel,
                    Province = b.Pr,
                    SurName = b.CognomeRS,
                    UserTypeFatDes = ((STD_TipoUtente)b.IDTipoUtente).ToString("g"),
                    UserTypeFatId = b.IDTipoUtente,
                    VatNumber = b.PartitaIva,
                    ZipCode = b.Cap
                })
                .FirstOrDefault();
        }

        public ServiceOwnerData GetOwnerData(int serviceId, string serviceTableName)
        {
            return dal.ArubaTechnorailContext.USP_GetOwnerData(serviceId, serviceTableName)
                .Select(b => new ServiceOwnerData()
                {
                    Address = b.Indirizzo,
                    OwnerDataId = b.IDDatiIntestatarioServizio,
                    City = b.Comune,
                    Country = b.Stato,
                    CustomerId = b.IDAnagrafica.Value,
                    DocumentNumber = b.DocumentoIdentita,
                    Email = b.Email,
                    FaxNumber = b.Fax,
                    FiscalCode = b.CodiceFiscale,
                    LastUpdateDate = b.LastUpdate,
                    Name = b.Nome,
                    PhoneNumber = b.Tel,
                    Province = b.Pr,
                    ServiceTabId = b.IDTabServizio,
                    ServiceTabName = b.NomeTabServizio,
                    Surname = b.CognomeRs,
                    VatNumber = b.PartitaIva,
                    ZipCode = b.Cap,
                    BirthCity = b.Comunenascita,
                    BirthCountry = b.NazioneNascita,
                    BirthDate = b.DataNascita,
                    BirthProvince = b.ProvinciaNascita,
                    BusinessName = b.RagioneSociale,
                    CompanyRif = b.AziendaRiferimento,
                    Gender = b.Sesso,
                    MobilePhoneNumber = b.NumeroCellulare,
                    Nationality = b.Nazionalita,
                    VatNumberRif = b.PivaRiferimento,
                    FlagValidatedDoc = b.FlagDocumentazioneValidata,
                    DateValidatedDoc = b.DataDocumentazioneValidata
                })
                .FirstOrDefault();
        }

        /// <summary>
        /// Get Owner data by owner data id or customer ID
        /// </summary>
        /// <param name="ownerDataID">The owner data ID to get</param>
        /// <param name="customerID">The customer ID to get his owner data</param>
        /// <returns>ServiceOwnerData</returns>
        public ServiceOwnerData GetOwnerData(int? ownerDataID, int? customerID)
        {
            return dal.ArubaTechnorailContext.USP_GetOwnerDataByIDOrCustomerID(ownerDataID, customerID)
                .Select(b => new ServiceOwnerData()
                {
                    Address = b.Indirizzo,
                    OwnerDataId = b.IDDatiIntestatarioServizio,
                    City = b.Comune,
                    Country = b.Stato,
                    CustomerId = b.IDAnagrafica.Value,
                    DocumentNumber = b.DocumentoIdentita,
                    Email = b.Email,
                    FaxNumber = b.Fax,
                    FiscalCode = b.CodiceFiscale,
                    LastUpdateDate = b.LastUpdate,
                    Name = b.Nome,
                    PhoneNumber = b.Tel,
                    Province = b.Pr,
                    Surname = b.CognomeRS,
                    VatNumber = b.PartitaIva,
                    ZipCode = b.Cap,
                    BirthCity = b.ComuneNascita,
                    BirthCountry = b.NazioneNascita,
                    BirthDate = b.DataNascita,
                    BirthProvince = b.ProvinciaNascita,
                    BusinessName = b.RagioneSociale,
                    CompanyRif = b.AziendaRiferimento,
                    Gender = b.Sesso,
                    MobilePhoneNumber = b.NumeroCellulare,
                    Nationality = b.Nazionalita,
                    VatNumberRif = b.PIvaRiferimento,
                    FlagValidatedDoc = b.FlagDocumentazioneValidata,
                    DateValidatedDoc = b.DataDocumentazioneValidata
                })
                .FirstOrDefault();
        }

        public List<ArubaOrderItem> GetOrderItemsByOrderID(int orderID)
        {
            return dal.ArubaTechnorailContext.USP_Items_GetItemsByOrderId(orderID).Select(i => new ArubaOrderItem
            {
                OrderID = i.IDOrdine,
                SaleAreaID = i.IDAreaVendita,
                AnagFatID = i.IDAnagFat,
                Duration = i.Durata,
                EndDateCompetence = i.DataFineCompetenza,
                LooseCreditFlag = i.FlagPerditaCredito,
                SaleTypeID = i.IDTipoVendita,
                InvoiceClosedFlag = i.FlagFatturaChiusura,
                BeginDateCompetence = i.DataInizioCompetenza,
                DismissFlag = i.FlagDisdetto,
                PaymentId = i.IDPagamento,
                FuturePrice = i.CostoFuturo,
                StatusArticleID = i.IDStatusArticoli,
                AnagraphicCode = i.CodiceAnagrafico,
                UnitPrice = i.CostoUnitario,
                LinkID = i.IDCollegamento,
                ArticleRenewFlag = i.FlagArticoloRinnovo,
                ArticleID = i.IDArticolo,
                ItemsID = i.IDItems,
                Quantity = i.Quantita,
                Renew = i.Rinnovo,
                OrderedPackageID = i.IDPacchettoOrdinato,
                PaymentTypeId = i.IDTipoPagamenti,
                ConversionTypeId = i.IDTipoConversione,
                Price = i.Costo,
                EvadedFlag = i.FlagEvaso,
                ModifyType = i.TipoModifica,
                SalePromotionTypeID = i.IDOffertaVendita,
                EvadedDate = i.DataEvasione,
                TableNameLink = i.NomeTabCollegamento,
                Description = i.Descrizione
            }).ToList();
        }

        public List<ArubaOrderItem> GetPaidOrdersItemsByIdCollegamento(int idCollegamento, string nomeTabCollegamento)
        {
            return dal.ArubaTechnorailContext.USP_Items_GetPaidOrdersItemsByIdCollegamento(idCollegamento, nomeTabCollegamento).Select(i => new ArubaOrderItem
            {
                OrderID = i.IDOrdine,
                SaleAreaID = i.IDAreaVendita,
                AnagFatID = i.IDAnagFat,
                Duration = i.Durata,
                EndDateCompetence = i.DataFineCompetenza,
                LooseCreditFlag = i.FlagPerditaCredito,
                SaleTypeID = i.IDTipoVendita,
                InvoiceClosedFlag = i.FlagFatturaChiusura,
                BeginDateCompetence = i.DataInizioCompetenza,
                DismissFlag = i.FlagDisdetto,
                PaymentId = i.IDPagamento,
                FuturePrice = i.CostoFuturo,
                StatusArticleID = i.IDStatusArticoli,
                AnagraphicCode = i.CodiceAnagrafico,
                UnitPrice = i.CostoUnitario,
                LinkID = i.IDCollegamento,
                ArticleRenewFlag = i.FlagArticoloRinnovo,
                ArticleID = i.IDArticolo,
                ItemsID = i.IDItems,
                Quantity = i.Quantita,
                Renew = i.Rinnovo,
                OrderedPackageID = i.IDPacchettoOrdinato,
                PaymentTypeId = i.IDTipoPagamenti,
                ConversionTypeId = i.IDTipoConversione,
                Price = i.Costo,
                EvadedFlag = i.FlagEvaso,
                ModifyType = i.TipoModifica,
                SalePromotionTypeID = i.IDOffertaVendita,
                EvadedDate = i.DataEvasione,
                TableNameLink = i.NomeTabCollegamento,
                Description = i.Descrizione
            }).ToList();
        }

        public DeliveryServiceOrder GetDeliveryServiceOrder(int orderId)
        {
            var data = this.dal.ArubaTechnorailContext.USP_Delivery_GetOrderById(orderId).ToArray();
            var order = data.FirstOrDefault();

            if (order == null) return null;

            var lines = data
                .Select(line => new DeliveryServiceOrderLine
                {
                    IsCanceled = order.OrderIsCanceled.GetValueOrDefault(false),
                    IsProcessed = line.IsProcessed,
                    ProcessedOn = line.ProcessedOn,
                    SalesTypeId = line.SalesTypeId,
                    SalesTypeDescription = line.SalesTypeDescription,
                    IsRenewal = line.IsRenewal == 1,
                    IsUpgradeOrDowngrade = line.IsUpgradeOrDowngrade == 1,
                    IsPaid = line.IsPaid == 1,
                    ServiceSqlTableLink = line.ServiceSqlTableLink,
                    ServiceStartsOn = line.ServiceStartsOn,
                    ServiceEndsOn = line.ServiceEndsOn,
                    BundleId = line.BundleId,
                    OrderedBundleId = line.OrderedBundleId,
                    ItemId = line.ItemId,
                    BundleItemId = line.BundleItemId,
                    UniqueItemId = line.UniqueItemId,
                    ItemDescription = line.ItemDescription,
                    Quantity = line.Quantity,
                    Duration = line.Duration,
                    Price = line.Price,
                    PaymentId = line.PaymentId,
                    PaymentTypeId = line.PaymentTypeId,
                    PaymentDate = line.PaymentDate,
                    ConversionTypeId = line.ConversionTypeId,
                    ServiceLinkId = line.ServiceLinkID,
                    OrderId = line.OrderId
                }).ToList();

            var custType = order.RegistryCustomerTypeId.HasValue
                    ? (Business.ReadModel.Enums.SubjectLegalType)order.RegistryCustomerTypeId.Value
                    : Business.ReadModel.Enums.SubjectLegalType.Unknown;

            return new DeliveryServiceOrder
            {
                MultiOrderId = (order.MultiOrderId ?? "").Trim(),
                Id = order.OrderId,
                OrderItemId = (int)order.OrderItemId,
                Description = order.OrderDescription,
                CreatedOn = order.OrderDate,
                ExpirationDate = order.OrderExpirationDate,
                IsCanceled = order.OrderIsCanceled.GetValueOrDefault(false),
                RegistryCustomerTypeId = custType,
                RegistryCustomerId = order.RegistryCustomerId,
                CustomerFirstName = order.CustomerFirstName,
                CustomerLastNameOrBusinessName = order.CustomerLastNameOrBusinessName,
                CustomerFiscalCode = order.CustomerFiscalCode,
                CustomerVatNo = order.CustomerVatNo,
                CustomerAddress = order.CustomerAddress,
                CustomerZipCode = order.CustomerZipCode,
                CustomerMunicipality = order.CustomerMunicipality,
                CustomerProvince = order.CustomerProvince,
                CustomerCountry = order.CustomerCountry,
                CustomerEmail = order.CustomerEmail,
                Lines = lines,
                ConventionCode = order.ConventionCode
            };
        }

        public int? GetIdLanguageByDomainName(string domainName)
        {
            return dal.ArubaTechnorailContext.USP_GetLanguageIdByDomainName(domainName).FirstOrDefault();
        }

        public IEnumerable<DeliveryServiceOrder> GetDeliveryServiceOrder(int iDCollegamento, string nomeTabCollegamento, int? lastOrderID)
        {
            var deliveryServiceOrders = new List<DeliveryServiceOrder>();

            var data = this.dal.ArubaTechnorailContext.USP_Delivery_GetOrderByIdCollegamento(iDCollegamento, nomeTabCollegamento, lastOrderID)
                .ToArray().GroupBy(p => p.OrderId);

            foreach (var item in data)
            {
                var order = item.FirstOrDefault();

                var lines = item
                    .Select(line => new DeliveryServiceOrderLine
                    {
                        IsCanceled = order.OrderIsCanceled.GetValueOrDefault(false),
                        IsProcessed = line.IsProcessed,
                        ProcessedOn = line.ProcessedOn,
                        SalesTypeId = line.SalesTypeId,
                        SalesTypeDescription = line.SalesTypeDescription,
                        IsRenewal = line.IsRenewal == 1,
                        IsUpgradeOrDowngrade = line.IsUpgradeOrDowngrade == 1,
                        IsPaid = line.IsPaid == 1,
                        ServiceSqlTableLink = line.ServiceSqlTableLink,
                        ServiceStartsOn = line.ServiceStartsOn,
                        ServiceEndsOn = line.ServiceEndsOn,
                        BundleId = line.BundleId,
                        OrderedBundleId = line.OrderedBundleId,
                        ItemId = line.ItemId,
                        BundleItemId = line.BundleItemId,
                        UniqueItemId = line.UniqueItemId,
                        ItemDescription = line.ItemDescription,
                        Quantity = line.Quantity,
                        Duration = line.Duration,
                        Price = line.Price,
                        PaymentId = line.PaymentId,
                        PaymentTypeId = line.PaymentTypeId,
                        ConversionTypeId = line.ConversionTypeId,
                    }).ToList();

                var custType = order.RegistryCustomerTypeId.HasValue
                        ? (Business.ReadModel.Enums.SubjectLegalType)order.RegistryCustomerTypeId.Value
                        : Business.ReadModel.Enums.SubjectLegalType.Unknown;

                deliveryServiceOrders.Add(new DeliveryServiceOrder
                {
                    MultiOrderId = (order.MultiOrderId ?? "").Trim(),
                    Id = order.OrderId,
                    OrderItemId = (int)order.OrderItemId,
                    Description = order.OrderDescription,
                    CreatedOn = order.OrderDate,
                    ExpirationDate = order.OrderExpirationDate,
                    IsCanceled = order.OrderIsCanceled.GetValueOrDefault(false),
                    RegistryCustomerTypeId = custType,
                    RegistryCustomerId = order.RegistryCustomerId,
                    CustomerFirstName = order.CustomerFirstName,
                    CustomerLastNameOrBusinessName = order.CustomerLastNameOrBusinessName,
                    CustomerFiscalCode = order.CustomerFiscalCode,
                    CustomerVatNo = order.CustomerVatNo,
                    CustomerAddress = order.CustomerAddress,
                    CustomerZipCode = order.CustomerZipCode,
                    CustomerMunicipality = order.CustomerMunicipality,
                    CustomerProvince = order.CustomerProvince,
                    CustomerCountry = order.CustomerCountry,
                    CustomerEmail = order.CustomerEmail,
                    Lines = lines
                });
            }

            return deliveryServiceOrders;
        }

        public int? GetIDLoginFromAnagrafica(string login)
        {
            var getLoginFromAnagraficaResult = this.dal.ArubaTechnorailContext.USP_GetLoginFromAnagrafica(login);
            var result = getLoginFromAnagraficaResult.FirstOrDefault();

            return result;
        }

        public List<DomainInfo> GetActiveDomainsByLogin(string login)
        {
            var descErrore = new ObjectParameter("descErrore", typeof(string));
            var returnValue = new ObjectParameter("return", typeof(int));

            var result = dal.ArubaTechnorailContext.USP_GetActiveDomainsByLogin(login, descErrore, returnValue).ToList();
            if (result != null && result.Any())
            {
                return result.Select(r => new DomainInfo()
                {
                    DomainID = r.IDDominio,
                    DomainName = r.NomeDominio

                }).ToList();
            }
            else
            {
                return null;
            }
        }

        public List<Office365StatisticItem> GetOffice365OrderStatistics(DateTime? activeDateBegin, DateTime? activeDateEnd)
        {
            var items = dal.ArubaTechnorailContext.USP_Office365_GetOrderStatistics(activeDateBegin, activeDateEnd)
                .Select(r => new Office365StatisticItem()
                {
                    OfferTypeId = r.IDArticolo ?? 0,
                    OfferType = r.DescrizioneArt,
                    SoldAmount = r.FatturatoIva ?? 0,
                    TotSold = r.Licences ?? 0,
                    IsRenewed = r.IsRenew,
                }).ToList();

            return items ?? new List<Office365StatisticItem>();
        }

        public TechnorailArticleInfo GetArticleInfo(int articleId)
        {
            return dal.ArubaTechnorailContext.USP_GetArticleInfo(articleId)
                .Select(item => new TechnorailArticleInfo
                {
                    ArticleId = item.IDArticolo,
                    Code = item.Codice,
                    CategoryId = item.IDCategoria,
                    SubCategoryId = item.IDSottoCategoria,
                    DescriptionArt = item.DescrizioneArt,
                    DescriptionFullArt = item.DescrizioneFullArt,
                    Costo = item.Costo,
                    ActivationRentPrice = item.PrezzoAttivazioneNoleggio,
                    ActivationSalePrice = item.PrezzoAttivazioneVendita,
                    RentPrice = item.PrezzoNoleggio,
                    SalePrice = item.PrezzoVendita
                }).FirstOrDefault();
        }

        public byte[] GetPrecompiledPaymentSlipForOrder(int orderId, string multiOrderId = null)
        {
            var orderForTotalInfo = !string.IsNullOrWhiteSpace(multiOrderId) ? multiOrderId : orderId.ToString();
            var orderTotalInfo = GetOrderTotal(orderForTotalInfo);
            if (orderTotalInfo != null)
            {
                //Get invoice data
                var invoicereadModelInterface = new INVOICE_ReadModelInterface(UserContext);

                if (!string.IsNullOrWhiteSpace(multiOrderId))
                {
                    var moDetails = GetMultiorderdetail(multiOrderId);
                    if (moDetails == null || moDetails.Orders == null || !moDetails.Orders.Any())
                    {
                        throw new WorkflowOperationException(MessageCodesPayment.ERR_GET_PAYMENTSLIP_FOR_ORDER_ORDER_NOTFOUND.AddPar(multiOrderId));
                    }
                    else
                    {
                        orderId = moDetails.Orders.First().OrderId;
                    }
                }

                var invoiceData = invoicereadModelInterface.GetConsolidateInvoicingData(orderId, UserContext.CompanyID);

                if (invoiceData != null)
                {
                    string completeName = invoiceData.CustomerType == InvoiceCustomerType.Individual || invoiceData.CustomerType == InvoiceCustomerType.Freelance ?
                        string.Format("{0} {1}", invoiceData.Surname, invoiceData.Firstname)
                        : invoiceData.BusinessName;

                    string address = invoiceData.Address;
                    string city = invoiceData.City;
                    decimal price = orderTotalInfo.TotalWithVat;

                    return GetPrecompiledPaymentSlip(completeName, address, city, price, orderForTotalInfo);
                }
                else
                {
                    throw new WorkflowOperationException(MessageCodesPayment.ERR_GET_PAYMENTSLIP_FOR_ORDER_CUSTOMER_NOTFOUND.AddPar(orderTotalInfo.CustomerId));
                }

            }
            else
            {
                throw new WorkflowOperationException(MessageCodesPayment.ERR_GET_PAYMENTSLIP_FOR_ORDER_ORDER_NOTFOUND.AddPar(orderId));
            }

        }

        public byte[] GetPrecompiledPaymentSlip(string completeName, string address, string city, decimal price, string orderId)
        {
            var localPathDocService = ConfigurationManager.AppSettings["PrecompiledPaymentSlipTempPath"];
            var nomeFile = string.Format("PrecompiledPaymentSlip_{0}.pdf", orderId);
            var wsDocGenClient = new ServiceManager().GetGeneraDocumentoService();
            var completePathPaymentSlip = System.IO.Path.Combine(localPathDocService, nomeFile);
            string priceStr = Math.Round(price, 2, MidpointRounding.AwayFromZero).ToString("F2");
            string resultPathFilePDF = wsDocGenClient.creaBollettinoPremarcatoPdf(completeName, address, city, price.ToString(), orderId, completePathPaymentSlip);

            if (System.IO.Path.GetFileName(resultPathFilePDF).Equals(System.IO.Path.GetFileName(completePathPaymentSlip)))
            {
                var sr = new System.IO.FileStream(resultPathFilePDF, System.IO.FileMode.Open);
                long srLen = sr.Length;
                byte[] buffer = new byte[srLen];
                sr.Read(buffer, 0, buffer.Length);
                sr.Close();
                File.Delete(resultPathFilePDF);

                return buffer;
            }

            return null;
        }

        public List<CustomerDeviceService> GetCustomerDeviceServices(int deviceId, Aruba.Business.ReadModel.Enums.DeviceType deviceType)
        {
            return dal.ArubaTechnorailContext.USP_Customer_GetDeviceServices(deviceId, (int)deviceType)
                .Select(s => new CustomerDeviceService
                {
                    ServiceId = s.ServiceId,
                    ServiceName = s.ServiceName,
                    ServiceType = (Aruba.Business.ReadModel.Enums.ServiceType)s.ServiceType,
                    IsEnabled = s.IsEnabled,
                    ExpireDate = s.ExpirationDate
                }).ToList();
        }

        public List<CloudAutomaticCharge> GetCloudAutomaticCharges(List<int> deviceIds, DeviceType deviceType)
        {
            return dal.ArubaTechnorailContext.USP_GetServiziAddebitiAutomaticiCloud(string.Join(",", deviceIds), (int)deviceType)
                .Select(saa => new CloudAutomaticCharge()
                {

                    CustomerID = saa.IDAnagrafica ?? 0,
                    DeviceID = saa.DeviceID,
                    DeviceType = (DeviceType)saa.DeviceType,
                    Email = saa.Email,
                    Login = saa.Login,
                    LoginID = saa.IDLogin,
                    ServiceID = saa.ServiceID,
                    CompanyId = saa.CompanyId ?? 0,
                    ParentCompanyId = saa.ParentCompanyId
                }).ToList();
        }

        public List<DcServiceAutomaticCharge> GetDcServiceAutomaticCharges(List<int> deviceIds, DeviceType deviceType)
        {
            return dal.ArubaTechnorailContext.USP_GetServiziAddebitiAutomaticiDcServices(string.Join(",", deviceIds), (int)deviceType)
                .Select(saa => new DcServiceAutomaticCharge()
                {

                    CustomerID = saa.IDAnagrafica ?? 0,
                    DeviceID = saa.DeviceID,
                    DeviceType = (DeviceType)saa.DeviceType,
                    Email = saa.Email,
                    Login = saa.Login,
                    LoginID = saa.IDLogin,
                    ServiceID = saa.ServiceID,
                    ServiceType = (DcServiceType)saa.ServiceType
                }).ToList();
        }

        public bool CheckUserEnableForDcService(int loginId)
        {
            return (GetCountOfDcServicesByLoginId(loginId) ?? 0) > 0;
        }

        public int? GetCountOfDcServicesByLoginId(int loginId)
        {
            return dal.ArubaTechnorailContext.USP_DcService_GetCountOfDcServicesByLoginId(loginId).FirstOrDefault();
        }
        public bool CheckUserEnableForFiberService(int loginId)
        {
            return (GetCountOfFiberServicesByLoginId(loginId) ?? 0) > 0;
        }

        public int? GetCountOfFiberServicesByLoginId(int loginId)
        {
            return dal.ArubaTechnorailContext.USP_Fiber_GetCountOfFiberServicesByLoginId(loginId).FirstOrDefault();
        }

        public int? GetServiceIdByOrderId(int orderId)
        {
            var items = GetItemDetails(orderId);
            if (items != null && items.Any(i => i.LinkID.HasValue))
            {
                return items.FirstOrDefault(i => i.LinkID.HasValue).LinkID;
            }
            return (int?)null;
        }

        public string GetIstatCode(string cityCode)
        {
            return dal.ArubaTechnorailContext.USP_Comuni_GetIstatCode(cityCode).SingleOrDefault();
        }

        public string GetCityNameByIstatCode(int istatCode)
        {
            return dal.ArubaTechnorailContext.USP_Comuni_GetNameByIstatCode(istatCode).FirstOrDefault();
        }

        public List<FiberNotificationContact> GetFiberNotificationContacts()
        {
            return dal.ArubaTechnorailContext.USP_Fiber_GetContacts()
                .Select(s => new FiberNotificationContact
                {
                    ContactId = s.ContactId,
                    CreatedDate = s.CreatedDate,
                    Email = s.Email,
                    ExtraData = s.ExtraData,
                    IsNotificationSent = Convert.ToBoolean(s.IsNotificationSent)
                })
                .ToList();
        }

        public IEnumerable<Business.DTO.TECHNORAIL.ESecurity.Spid.OrdersToPayResult> GetEsecurityOrdersToPay(int technorailArticle, DateTime fromDate)
        {
            List<Business.DTO.TECHNORAIL.ESecurity.Spid.OrdersToPayResult> response = null;

            var collection = dal.ArubaTechnorailContext.USP_SPID_GetEsecurityOrdersToPay(technorailArticle, fromDate);

            if (collection != null)
            {
                response = new List<Business.DTO.TECHNORAIL.ESecurity.Spid.OrdersToPayResult>();
                foreach (var item in collection.ToList())
                {
                    response.Add(
                    new Business.DTO.TECHNORAIL.ESecurity.Spid.OrdersToPayResult(
                        string.IsNullOrWhiteSpace(item.Ordine) ? null : item.Ordine.Trim(),
                        string.IsNullOrWhiteSpace(item.Convenzione) ? null : item.Convenzione.Trim(),
                        item.Totale.GetValueOrDefault(decimal.Zero),
                        item.DataOrdine
                        ));
                }
            }

            return response;
        }

        public List<Business.DTO.ESecurity.DtoSpidOrder> GetSpidPayedOrdersInlastDays(int daysRange, bool includeDeleted = false, bool? renew = null)
        {
            var retVal = new ObjectParameter("ReturnValue", typeof(int));
            var errDesc = new ObjectParameter("ErrorDesc", typeof(string));
            var payedOrders = dal.ArubaTechnorailContext.USP_SPID_GetOrders(
                daysRange,
                true,
                renew,
                false,
                errDesc,
                retVal);

            return payedOrders
                .Select(x =>
                    new Business.DTO.ESecurity.DtoSpidOrder
                    {
                        Ordine = x.Ordine,
                        Convenzione = x.Convenzione,
                        DataOrdine = x.DataOrdine,
                        Totale = x.Totale.Value,
                        Pagato = x.Pagato.Value,
                        Rinnovo = x.Rinnovo.Value,
                        Annullato = x.Annullato.Value
                    }
                )
                .ToList();
        }

        public List<Business.DTO.ESecurity.DtoSpidOrder> GetSpidOrdersInlastDays(int daysRange, bool includeDeleted = false, bool? renew = null)
        {
            var retVal = new ObjectParameter("ReturnValue", typeof(int));
            var errDesc = new ObjectParameter("ErrorDesc", typeof(string));

            var orders = dal.ArubaTechnorailContext.USP_SPID_GetOrders(
                daysRange,
                null,
                renew,
                includeDeleted,
                errDesc,
                retVal);

            return orders
                .Select(x =>
                    new Business.DTO.ESecurity.DtoSpidOrder
                    {
                        Ordine = x.Ordine,
                        Convenzione = x.Convenzione,
                        DataOrdine = x.DataOrdine,
                        Totale = x.Totale.Value,
                        Pagato = x.Pagato.Value,
                        Rinnovo = x.Rinnovo.Value,
                        Annullato = x.Annullato.Value
                    }
                )
                .ToList();
        }

        public IEnumerable<USP_SPID_GetServicesToRevoke_Result> GesSpidServicesToRevoke(DateTime expirationMinDate, int orderWindowDays, int dayFromNoteToSkip, int offset)
        {
            var retVal = new ObjectParameter("ReturnValue", typeof(int));
            var errDesc = new ObjectParameter("ErrorDesc", typeof(string));

            var result = dal.ArubaTechnorailContext.USP_SPID_GetServicesToRevoke(expirationMinDate, orderWindowDays, dayFromNoteToSkip, offset, errDesc, retVal);

            if (retVal != null && retVal.Value != null && Convert.ToInt32(retVal.Value) < 0)
                throw new Exception(errDesc.Value.ToString());

            return result.ToList();
        }

        public string GetAuthModeDestination(string destinationUrl)
        {
          return dal.ArubaTechnorailContext.GetAuthModeDestination(destinationUrl).FirstOrDefault();
        }

        public IEnumerable<int?> USP_SPID_GetServicesHasOrderFromDate(DateTime fromDate, bool includeDeleted = false, bool? renew = null)
        {
            var retVal = new ObjectParameter("ReturnValue", typeof(int));
            var errDesc = new ObjectParameter("ErrorDesc", typeof(string));

            var retrieved = dal.ArubaTechnorailContext.USP_SPID_GetServicesHasOrderFromDate(
                fromDate,
                includeDeleted,
                renew,
                errDesc,
                retVal);

            if (errDesc != null && errDesc.Value != null && !string.IsNullOrWhiteSpace(errDesc.Value.ToString()))
                throw new Exception(errDesc.Value.ToString());

            if (retrieved == null)
                return null;

            return retrieved;

        }

        public DeliveryServiceOrder GetOrdersByMultiOrderId(string idMultiOrder)
        {
            var resultT = this.dal.ArubaTechnorailContext.USP_Delivery_GetOrdersByMultiOrderId(idMultiOrder);


            if (resultT == null) return null;

            // get list for fix error on enumerable twice 
            var result = resultT.ToList();

            var order = result.First();

            var listItems = result
                .Select(line => new DeliveryServiceOrderLine
                {
                    IsCanceled = order.OrderIsCanceled.GetValueOrDefault(false),
                    IsProcessed = line.IsProcessed,
                    ProcessedOn = line.ProcessedOn,
                    SalesTypeId = line.SalesTypeId,
                    SalesTypeDescription = line.SalesTypeDescription,
                    IsRenewal = line.IsRenewal == 1,
                    IsUpgradeOrDowngrade = line.IsUpgradeOrDowngrade == 1,
                    IsPaid = line.IsPaid == 1,
                    ServiceSqlTableLink = line.ServiceSqlTableLink,
                    ServiceStartsOn = line.ServiceStartsOn,
                    ServiceEndsOn = line.ServiceEndsOn,
                    BundleId = line.BundleId,
                    OrderedBundleId = line.OrderedBundleId,
                    ItemId = line.ItemId,
                    BundleItemId = line.BundleItemId,
                    UniqueItemId = line.UniqueItemId,
                    ItemDescription = line.ItemDescription,
                    Quantity = line.Quantity,
                    Duration = line.Duration,
                    Price = line.Price,
                    PaymentId = line.PaymentId,
                    PaymentTypeId = line.PaymentTypeId,
                    ConversionTypeId = line.ConversionTypeId,
                    ServiceLinkId = line.ServiceLinkID,
                    OrderId = line.OrderId
                }).ToList();


            var custType = order.RegistryCustomerTypeId.HasValue
                    ? (Business.ReadModel.Enums.SubjectLegalType)order.RegistryCustomerTypeId.Value
                    : Business.ReadModel.Enums.SubjectLegalType.Unknown;

            return new DeliveryServiceOrder
            {
                MultiOrderId = order.MultiOrderId.Trim(),
                Description = order.OrderDescription,
                CreatedOn = order.OrderDate,
                ExpirationDate = order.OrderExpirationDate,
                IsCanceled = order.OrderIsCanceled.GetValueOrDefault(false),
                RegistryCustomerTypeId = custType,
                RegistryCustomerId = order.RegistryCustomerId,
                CustomerFirstName = order.CustomerFirstName,
                CustomerLastNameOrBusinessName = order.CustomerLastNameOrBusinessName,
                CustomerFiscalCode = order.CustomerFiscalCode,
                CustomerVatNo = order.CustomerVatNo,
                CustomerAddress = order.CustomerAddress,
                CustomerZipCode = order.CustomerZipCode,
                CustomerMunicipality = order.CustomerMunicipality,
                CustomerProvince = order.CustomerProvince,
                CustomerCountry = order.CustomerCountry,
                CustomerEmail = order.CustomerEmail,
                Lines = listItems,
                ConventionCode = order.ConventionCode
            };
        }

        public List<FiberProvinceInfo> GetFiberProvinces(string provinceCode = null, bool? isObsolete = null)
        {
            return dal.ArubaTechnorailContext.USP_Fiber_GetProvinces(isObsolete, provinceCode)
                .Select(province => new FiberProvinceInfo
                {
                    ProvinceName = province.ProvinceName,
                    ProvinceCode = province.ProvinceCode,
                    RegioneCode = province.RegioneCode,
                    IsObsolete = province.IsObsolete
                }).ToList();
        }

        public List<FiberIstatCodeCityToResolve> GetFiberIstatCodeCitiesToResolve(string istatCode)
        {
            return dal.ArubaTechnorailContext.USP_Fiber_GetIstatCodeCitiesToResolve(istatCode)
                .Select(city => new FiberIstatCodeCityToResolve
                {
                    CityName = city.CityName,
                    IstatCode = city.IstatCode,
                    IsObsolete = city.IsObsolete
                }).ToList();
        }

        public List<FiberVoiceRechargeDetailsModel> GetFiberVoiceRechargeDetails(int? detailsId, int? fiberServiceId, int? itemsId)
        {
            var result = this.dal.ArubaTechnorailContext.USP_FiberVoiceDettagliRicariche_GetDettagli(detailsId, fiberServiceId, itemsId);

            return result.Select(details => new FiberVoiceRechargeDetailsModel
            {
                DetailsId = details.IDDettaglio,
                FiberServiceId = details.IDFiberService,
                ItemsId = details.IDItems,
                OrderId = details.IDOrdine,
                Status = (FiberServiceVoiceRechargeStatus)details.Stato,
                Amount = details.Costo,
                LastElaborationDate = details.DataUltimaElaborazione,
                RequestId = details.IDRichiesta,
                WorkOrderId = details.IDWorkOrder
            }).ToList();
        }

        public TechnorailArticleInfo GetArticleInfoByCode(string code)
        {
            return dal.ArubaTechnorailContext.USP_GetArticoloByCodice(code)
                .Select(item => new TechnorailArticleInfo
                {
                    ArticleId = item.IDArticolo,
                    Code = item.Codice,
                    DescriptionFullArt = item.DescrizioneFullArt,
                    Costo = item.Costo,
                }).FirstOrDefault();
        }

        public FiberServiceCustomOrderProductsInfoResponse GetCustomOrderProductsInfo(int serviceId, int idServiceType)
        {
            var toReturn = new FiberServiceCustomOrderProductsInfoResponse();

            var productCodesEnabledArray = ConfigurationManager.AppSettings["Fiber.CustomOrder.EnabledProductCodes"]?.Split(';');
            if (productCodesEnabledArray?.Any() ?? false)
            {
                foreach (var productCode in productCodesEnabledArray)
                {
                    var articolo = GetArticleInfoByCode(productCode);
                    if (articolo != null)
                    {
                        toReturn.ProductsInfo.Add(new FiberServiceCustomOrderProductInfo()
                        {
                            ProductCode = productCode,
                            Description = articolo.DescriptionFullArt,
                            Price = articolo.Costo.HasValue ? articolo.Costo.Value : 0
                        });
                    }
                }
            }

            var technoServReadModelInterface = new TECHNO_SERV_ReadModelInterface(UserContext);
            var autoPayDevice = technoServReadModelInterface.GetServizioAddebitoAutomatico(idServiceType, serviceId);
            toReturn.CanAutoPay = autoPayDevice != null && autoPayDevice.Enabled;

            return toReturn;
        }

        public IEnumerable<int> GetCancelledSubConservationServices(IEnumerable<int> serviceIds)
        {
            string param = string.Join(",", serviceIds);
            string query = $"Select Distinct ServiceId from W_ConservazioneSostitutiva_Ordini where ServiceID in ({param}) and Annullato = 1";

            return dal.ArubaTechnorailContext.Database.SqlQuery<int>(query);
        }

        public bool ExistsNonFiberOrder(string login)
        {
            var result = dal.ArubaTechnorailContext.USP_Fiber_ExistsNonFiberOrder(login).FirstOrDefault();

            return result.HasValue && result.Value;
        }

        public Get_CloudArticoliCreditoExtra_ByID_Result Get_CloudArticoliCreditoExtra_ByID(string technorailID)
        {
            var result = dal.ArubaTechnorailContext.Get_CloudArticoliCreditoExtra_ByID(technorailID);

            return result.FirstOrDefault();
        }

        public List<FiberEInvoicingOrderQueueItem> GetFiberEInvoicingOrderQueueItems()
        {
            return dal.ArubaTechnorailContext.USP_Fiber_GetEInvoicingOrderQueueItems().Select(queueItem => new FiberEInvoicingOrderQueueItem
            {
                OrderId = queueItem.OrderId,
                InsertedOnUtc = queueItem.InsertedOnUtc
            }).ToList();
        }
    }
}