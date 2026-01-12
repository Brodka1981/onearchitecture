using System;
using System.Collections.Generic;
using System.Data.Entity.Core.Objects;
using System.Data.SqlTypes;
using System.Linq;
using Aruba.Business.DTO;
using Aruba.Business.ReadModel.Enums;
using Aruba.Interfaces.Common;
using Aruba.ServiceReferences;
using Aruba.ServiceReferences.OceanoTechnorailAnagraficaService;
using Aruba.Technorail.DAL;

namespace Aruba.Interfaces.Model
{
    public partial class TECHNO_COMM_ModelInterface : ModelInterfaceBase
    {
        private readonly ArubaTechnorailDAL dal;
        private System.Data.Entity.DbContextTransaction _technorailTransaction;

        public TECHNO_COMM_ModelInterface(UserContext userContext)
            : base(userContext)
        {
            dal = new ArubaTechnorailDAL();
        }

        public TECHNO_COMM_ModelInterface(UserContext userContext, ArubaTechnorailDAL dal)
            : base(userContext)
        {
            this.dal = dal;
        }

        public void BeginTransaction()
        {
            _technorailTransaction = dal.ArubaTechnorailContext.Database.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
        }

        public void RollbackTransaction()
        {
            if (_technorailTransaction != null)
            {
                _technorailTransaction.Rollback();
                _technorailTransaction.Dispose();
                _technorailTransaction = null;
            }
        }

        public void CommitTransaction()
        {
            if (_technorailTransaction != null)
            {
                _technorailTransaction.Commit();
                _technorailTransaction.Dispose();
                _technorailTransaction = null;
            }
        }

        public TransationResult InsertOrder(decimal articleID, decimal customerID, int? paymentID, string paymentType,
            DateTime? orderDate, DateTime? activationDate, DateTime? expirationDate,
            int? rivAna, string ipAddress, bool? discarded, string convertionType, string previousService,
            int? conversionArticleID, bool dateOKFlag, DateTime? updateDate, bool invoiceClosedFlag, bool looseCreditFlag,
            int? orderServiceArticleID, int? orderedPackageID, int vatRateCodeID, int currencyID)
        {
            var transationResult = new TransationResult();
            var returnValue = new ObjectParameter("return", typeof(int));
            var descErrore = new ObjectParameter("descErrore", typeof(string));
            dal.ArubaTechnorailContext.USP_Ordini_Insert(
                articleID,
                customerID,
                paymentID,
                paymentType,
                orderDate,
                activationDate,
                expirationDate,
                rivAna,
                ipAddress,
                discarded,
                convertionType,
                previousService,
                conversionArticleID,
                dateOKFlag,
                updateDate,
                invoiceClosedFlag,
                looseCreditFlag,
                orderServiceArticleID,
                orderedPackageID,
                returnValue, descErrore);

            transationResult.ReturnValue = Convert.ToInt32(returnValue.Value);
            transationResult.DescErrore = descErrore.Value.ToString();
            return transationResult;
        }

        public TransationResult UpdateOrder(int orderID, decimal articleID, decimal customerID, int? paymentID, string paymentType,
            DateTime? orderDate, DateTime? activationDate, DateTime? expirationDate,
            int? rivAna, string ipAddress, bool? discarded, string convertionType, string previousService,
            int? conversionArticleID, bool dateOKFlag, DateTime? updateDate, bool invoiceClosedFlag, bool looseCreditFlag,
            int? orderServiceArticleID, int? orderedPackageID, int vatRateCodeID, int currencyID)
        {
            var transationResult = new TransationResult();
            var returnValue = new ObjectParameter("return", typeof(int));
            var descErrore = new ObjectParameter("descErrore", typeof(string));
            dal.ArubaTechnorailContext.USP_Ordini_Update(
                orderID,
                articleID,
                customerID,
                paymentID,
                paymentType,
                orderDate,
                activationDate,
                expirationDate,
                rivAna,
                ipAddress,
                discarded,
                convertionType,
                previousService,
                conversionArticleID,
                dateOKFlag,
                updateDate,
                invoiceClosedFlag,
                looseCreditFlag,
                orderServiceArticleID,
                orderedPackageID,
                returnValue, descErrore);

            transationResult.ReturnValue = Convert.ToInt32(returnValue.Value);
            transationResult.DescErrore = descErrore.Value.ToString();
            return transationResult;
        }


        public TransationResult InsertOrder(decimal articleID, decimal customerID, string paymentType, DateTime? orderDate, int? rivAna, string ipAddress)
        {
            var transationResult = new TransationResult();
            var returnValue = new ObjectParameter("return", typeof(int));
            var descErrore = new ObjectParameter("descErrore", typeof(string));
            dal.ArubaTechnorailContext.USP_InserisciOrdine(articleID, customerID, paymentType, orderDate, rivAna, ipAddress, returnValue, descErrore);

            transationResult.ReturnValue = Convert.ToInt32(returnValue.Value);
            transationResult.DescErrore = descErrore.Value.ToString();
            return transationResult;
        }

        public TransationResult InsertOrderConvention(int OrderID, string ConventionCode)
        {
            TransationResult transationResult = new TransationResult();
            var returnValue = new ObjectParameter("returnValue", typeof(int));
            var descErrore = new ObjectParameter("errorDesc", typeof(string));

            dal.ArubaTechnorailContext.USP_InsertOrderConvention(OrderID, ConventionCode, descErrore, returnValue);

            transationResult.ReturnValue = Convert.ToInt32(returnValue.Value);
            transationResult.DescErrore = descErrore.Value.ToString();
            return transationResult;
        }


        public TransationResult InsertOrder(ArubaOrder order)
        {
            var transationResult = new TransationResult();
            var returnValue = new ObjectParameter("return", typeof(int));
            var descErrore = new ObjectParameter("descErrore", typeof(string));
            dal.ArubaTechnorailContext.USP_Order_Insert(
                order.ArticleID,
                order.CustomerID,
                order.PaymentType,
                order.OrderDate,
                order.RivAna,
                order.IpAddress,
                order.VatRateCode,
                order.CurrencyID,
                returnValue, descErrore);

            transationResult.ReturnValue = Convert.ToInt32(returnValue.Value);
            transationResult.DescErrore = descErrore.Value.ToString();
            return transationResult;
        }

        public TransationResult InsertOrderedPackages(int? packageID, decimal? packagePrice)
        {
            var transationResult = new TransationResult();
            var returnValue = new ObjectParameter("return", typeof(int));
            var descErrore = new ObjectParameter("descErrore", typeof(string));
            dal.ArubaTechnorailContext.USP_PacchettiOrdinati_Inserisci(packageID, packagePrice, descErrore, returnValue);
            transationResult.ReturnValue = Convert.ToInt32(returnValue.Value);
            transationResult.DescErrore = descErrore.Value.ToString();
            return transationResult;
        }

        public TransationResult InsertItem(int? orderID, int? articleID, int? saleAreaID, int? anagFatID, decimal? cost, decimal? futureCost, int? duration, int? quantity, int? linkID, int? renew, int? orderedPackageID, int? saleTypeID)
        {
            var transationResult = new TransationResult();
            var returnValue = new ObjectParameter("return", typeof(int));
            var descErrore = new ObjectParameter("descErrore", typeof(string));
            dal.ArubaTechnorailContext.USP_InserisciItem(orderID, articleID, saleAreaID, anagFatID, cost, futureCost, duration, quantity, linkID, renew, orderedPackageID, saleTypeID, returnValue, descErrore);
            transationResult.ReturnValue = Convert.ToInt32(returnValue.Value);
            transationResult.DescErrore = descErrore.Value.ToString();
            return transationResult;
        }

        public DataValidazioneFiscaleServiceRequest UpdateDataValidazioneFiscale(ValidazioneFiscaleRequest validazioneFiscale)
        {
            var anagraficaService = new ServiceManager().GetAnagraficaService();
            var result = anagraficaService.SetDataValidazioneFiscale(validazioneFiscale.CodiceFiscale_Old, validazioneFiscale.PartitaIva_Old, validazioneFiscale.CodiceFiscale_New, validazioneFiscale.PartitaIva_New, validazioneFiscale.AppChange, validazioneFiscale.LoginChange);
            DataValidazioneFiscaleServiceRequest validazioneFiscaleResult = new DataValidazioneFiscaleServiceRequest();
            validazioneFiscaleResult.Value = result.Value;
            validazioneFiscaleResult.Success = result.Success;
            if(result.ExceptionInfo != null)
            {
                validazioneFiscaleResult.ExceptionInfo = new ExceptionInfo();
                validazioneFiscaleResult.ExceptionInfo.messageField = result.ExceptionInfo.Message;
                validazioneFiscaleResult.ExceptionInfo.fullStringField = result.ExceptionInfo.FullString;
                validazioneFiscaleResult.ExceptionInfo.stackTraceField = result.ExceptionInfo.StackTrace;
                validazioneFiscaleResult.ExceptionInfo.sourceField = result.ExceptionInfo.Source;
            }
            validazioneFiscaleResult.ResultCode = result.ResultCode;
            validazioneFiscaleResult.ResultMessage = result.ResultMessage;
            return validazioneFiscaleResult;
        }

        public TransationResult InsertItem(ArubaOrderItem orderItem)
        {
            var transationResult = new TransationResult();
            var returnValue = new ObjectParameter("return", typeof(int));
            var descErrore = new ObjectParameter("descErrore", typeof(string));
            
            dal.ArubaTechnorailContext.USP_Items_Insert(
                orderItem.OrderID,
                orderItem.ArticleID,
                orderItem.SaleAreaID,
                orderItem.AnagFatID,
                orderItem.AnagraphicCode,
                orderItem.Description,
                orderItem.UnitPrice,
                orderItem.Price,
                orderItem.FuturePrice,
                orderItem.ArticleRenewFlag,
                orderItem.Duration,
                orderItem.Quantity,
                orderItem.DismissFlag,
                orderItem.EvadedFlag,
                orderItem.EvadedDate,
                orderItem.BeginDateCompetence,
                orderItem.EndDateCompetence,
                orderItem.Renew,
                orderItem.StatusArticleID,
                orderItem.LinkID,
                orderItem.TableNameLink,
                orderItem.PaymentId,
                orderItem.PaymentTypeId,
                orderItem.InvoiceClosedFlag,
                orderItem.ModifyType,
                orderItem.ConversionTypeId,
                orderItem.SaleTypeID,
                orderItem.SalePromotionTypeID,
                orderItem.LooseCreditFlag,
                orderItem.OrderedPackageID,
                returnValue, descErrore);

            transationResult.ReturnValue = Convert.ToInt32(returnValue.Value);
            transationResult.DescErrore = descErrore.Value.ToString();
            return transationResult;
        }

        public TransationResult InsertItem(int? orderID, int? articleID, int? saleAreaID, int? anagFatID, int? anagraphicCode, decimal? cost, decimal? futureCost, int? duration, int? quantity, int? linkID, string tableNameLink, int? renew, int? orderedPackageID, int? saleTypeID)
        {
            var transationResult = new TransationResult();
            var returnValue = new ObjectParameter("return", typeof(int));
            var descErrore = new ObjectParameter("descErrore", typeof(string));
            dal.ArubaTechnorailContext.USP_Items_Insert(orderID, articleID, saleAreaID, anagFatID, anagraphicCode, null, null, cost, futureCost, null, duration, quantity, null, null, null, null, null, renew, null, linkID, tableNameLink, null, null, null, null, null, saleTypeID, null, null, orderedPackageID, returnValue, descErrore);

            transationResult.ReturnValue = Convert.ToInt32(returnValue.Value);
            transationResult.DescErrore = descErrore.Value.ToString();
            return transationResult;
        }

        public TransationResult InsertSpidOrdiniAdditionalData(int? itemId,bool extended)
        {
            var transationResult = new TransationResult();
            var returnValue = new ObjectParameter("return", typeof(int));
            var descErrore = new ObjectParameter("descErrore", typeof(string));
            dal.ArubaTechnorailContext.USP_SpidOrdiniAdditionalData_Insert(itemId, extended, returnValue, descErrore);

            transationResult.ReturnValue = Convert.ToInt32(returnValue.Value);
            transationResult.DescErrore = descErrore.Value.ToString();
            return transationResult;
        }

        public void SetOrdersInvoicingClosedFlag(int orderId, bool invoicingClosedFlag, bool onlyDiscountArticle)
        {
            dal.ArubaTechnorailContext.USP_SetOrdiniFlagFatturaChiusura(orderId, invoicingClosedFlag, onlyDiscountArticle);
        }

        public string InsertMultiorder(List<int> orderIds, string multiOrderId)
        {
            foreach (var orderId in orderIds)
            {
                InsertOrderOfMultiorder(multiOrderId, orderId);
            }

            return multiOrderId;
        }

        public void InsertOrderOfMultiorder(string multiorderId, int orderId)
        {
            var returnValue = new ObjectParameter("return", typeof(int));
            var descErrore = new ObjectParameter("descErrore", typeof(string));
            dal.ArubaTechnorailContext.USP_MultiOrdine_InserisciOrdine(multiorderId, orderId, descErrore, returnValue);
        }

        public TransationResult CancelOrder(int orderId, int? idOrdiniServiziAggiuntivi = null, bool? deleteMultiOrder = true)
        {
            var transationResult = new TransationResult();
            var returnValue = new ObjectParameter("return", typeof(int));
            var descErrore = new ObjectParameter("descErrore", typeof(string));
            dal.ArubaTechnorailContext.USP_AnnullaRipristinaOrdine(orderId, 0, UserContext.UserName, descErrore, returnValue, idOrdiniServiziAggiuntivi, !deleteMultiOrder);
            transationResult.ReturnValue = Convert.ToInt32(returnValue.Value);
            transationResult.DescErrore = descErrore.Value.ToString();
            return transationResult;
        }

        public TransationResult CancelSpidMultiOrder(int orderId)
        {
            var transationResult = new TransationResult();
            var returnValue = new ObjectParameter("return", typeof(int));
            var descErrore = new ObjectParameter("descErrore", typeof(string));
            dal.ArubaTechnorailContext.USP_SPID_AnnullaRipristinaMultiOrdine(orderId, 0, "", "S", descErrore, returnValue);
            transationResult.ReturnValue = Convert.ToInt32(returnValue.Value);
            transationResult.DescErrore = descErrore.Value.ToString();
            return transationResult;
        }

        public TransationResult InsertServiceBillingData(ServiceBillingData serviceBillingData)
        {
            var transationResult = new TransationResult();
            var returnValue = new ObjectParameter("return", typeof(int));
            var descErrore = new ObjectParameter("descErrore", typeof(string));
            dal.ArubaTechnorailContext.USP_NA_InserisciDatiFatturazione(
                serviceBillingData.Name,
                serviceBillingData.Surname,
                serviceBillingData.FiscalCode,
                serviceBillingData.VatNumber,
                serviceBillingData.DocumentNumber,
                serviceBillingData.Address,
                serviceBillingData.City,
                serviceBillingData.ZipCode,
                serviceBillingData.Province,
                serviceBillingData.Country,
                serviceBillingData.PhoneNumber,
                serviceBillingData.FaxNumber,
                serviceBillingData.Email,
                serviceBillingData.CustomerId,
                serviceBillingData.UserTypeIdIn,
                descErrore, returnValue);
            transationResult.ReturnValue = Convert.ToInt32(returnValue.Value);
            transationResult.DescErrore = descErrore.Value.ToString();
            return transationResult;
        }

        public TransationResult UpdateServiceInvoiceData(ServiceBillingData serviceInvoiceData)
        {
            var transationResult = new TransationResult();
            var returnValue = new ObjectParameter("return", typeof(int));
            var descErrore = new ObjectParameter("descErrore", typeof(string));
            dal.ArubaTechnorailContext.USP_NA_AggiornaDatiFatturazione(
                serviceInvoiceData.BillingDataId,
                serviceInvoiceData.Name,
                serviceInvoiceData.Surname,
                serviceInvoiceData.FiscalCode,
                serviceInvoiceData.VatNumber,
                serviceInvoiceData.DocumentNumber,
                serviceInvoiceData.Address,
                serviceInvoiceData.City,
                serviceInvoiceData.ZipCode,
                serviceInvoiceData.Province,
                serviceInvoiceData.Country,
                serviceInvoiceData.PhoneNumber,
                serviceInvoiceData.FaxNumber,
                serviceInvoiceData.Email,
                null,
                null,
                serviceInvoiceData.CustomerId,
                serviceInvoiceData.UserTypeIdIn,
                descErrore, returnValue);
            transationResult.ReturnValue = Convert.ToInt32(returnValue.Value);
            transationResult.DescErrore = descErrore.Value.ToString();
            return transationResult;
        }

        public TransationResult InsertServiceOwnerData(ServiceOwnerData serviceInvoiceData)
        {
            var transationResult = new TransationResult();
            var returnValue = new ObjectParameter("return", typeof(int));
            var descErrore = new ObjectParameter("descErrore", typeof(string));
            dal.ArubaTechnorailContext.USP_NA_InserisciDatiIntestatario(
                serviceInvoiceData.Name,
                serviceInvoiceData.Surname,
                serviceInvoiceData.FiscalCode,
                serviceInvoiceData.VatNumber,
                serviceInvoiceData.DocumentNumber,
                serviceInvoiceData.Address,
                serviceInvoiceData.City,
                serviceInvoiceData.ZipCode,
                serviceInvoiceData.Province,
                serviceInvoiceData.Country,
                serviceInvoiceData.Nationality,
                serviceInvoiceData.PhoneNumber,
                serviceInvoiceData.FaxNumber,
                serviceInvoiceData.MobilePhoneNumber,
                serviceInvoiceData.Email,
                serviceInvoiceData.VatNumberRif,
                serviceInvoiceData.CompanyRif,
                serviceInvoiceData.Gender,
                serviceInvoiceData.BirthDate,
                serviceInvoiceData.BirthCity,
                serviceInvoiceData.BirthProvince,
                serviceInvoiceData.BirthCountry,
                serviceInvoiceData.CustomerId,
                serviceInvoiceData.BusinessName,
                serviceInvoiceData.UserTypeIdIn,
                descErrore, returnValue);
            transationResult.ReturnValue = Convert.ToInt32(returnValue.Value);
            transationResult.DescErrore = descErrore.Value.ToString();
            return transationResult;
        }

        public TransationResult UpdateServiceOwnerData(ServiceOwnerData serviceInvoiceData)
        {
            var transationResult = new TransationResult();
            var returnValue = new ObjectParameter("return", typeof(int));
            var descErrore = new ObjectParameter("descErrore", typeof(string));
            dal.ArubaTechnorailContext.USP_NA_AggiornaDatiIntestatario(
                serviceInvoiceData.OwnerDataId,
                serviceInvoiceData.Name,
                serviceInvoiceData.Surname,
                serviceInvoiceData.FiscalCode,
                serviceInvoiceData.VatNumber,
                serviceInvoiceData.DocumentNumber,
                serviceInvoiceData.Address,
                serviceInvoiceData.City,
                serviceInvoiceData.ZipCode,
                serviceInvoiceData.Province,
                serviceInvoiceData.Country,
                serviceInvoiceData.Nationality,
                serviceInvoiceData.PhoneNumber,
                serviceInvoiceData.FaxNumber,
                serviceInvoiceData.MobilePhoneNumber,
                serviceInvoiceData.Email,
                serviceInvoiceData.CompanyRif,
                serviceInvoiceData.VatNumberRif,
                serviceInvoiceData.Gender,
                serviceInvoiceData.BirthDate,
                serviceInvoiceData.BirthCity,
                serviceInvoiceData.BirthProvince,
                serviceInvoiceData.BirthCountry,
                serviceInvoiceData.FlagValidatedDoc,
                serviceInvoiceData.DateValidatedDoc,
                null,
                null,
                serviceInvoiceData.CustomerId,
                serviceInvoiceData.BusinessName,
                serviceInvoiceData.UserTypeIdIn,
                descErrore, returnValue);
            transationResult.ReturnValue = Convert.ToInt32(returnValue.Value);
            transationResult.DescErrore = descErrore.Value.ToString();
            return transationResult;
        }

        public TransationResult InsertCorrelationServiceData(CorrelationServiceData correlationServiceData)
        {
            var transationResult = new TransationResult();
            var returnValue = new ObjectParameter("return", typeof(int));
            var descErrore = new ObjectParameter("descErrore", typeof(string));
            dal.ArubaTechnorailContext.USP_STD_CorrelazioneDatiServizio_Insert(
                correlationServiceData.ServiceTabId,
                correlationServiceData.ServiceTabName,
                correlationServiceData.ServiceOwnerDataId,
                correlationServiceData.ServiceBillingDataId,
                descErrore, returnValue);
            transationResult.ReturnValue = Convert.ToInt32(returnValue.Value);
            transationResult.DescErrore = descErrore.Value.ToString();
            return transationResult;
        }

        public TransationResult UpdateCorrelationServiceData(CorrelationServiceData oldCorrelationServiceData, CorrelationServiceData newCorrelationServiceData, string modifiedByLogin, string modifiedFromIpAddress)
        {
            var transationResult = new TransationResult();
            var returnValue = new ObjectParameter("return", typeof(int));
            var descErrore = new ObjectParameter("descErrore", typeof(string));
            dal.ArubaTechnorailContext.USP_STD_CorrelazioneDatiServizio_Update(
                oldCorrelationServiceData.ServiceTabId,
                oldCorrelationServiceData.ServiceTabName,
                oldCorrelationServiceData.ServiceOwnerDataId,
                oldCorrelationServiceData.ServiceBillingDataId,
                newCorrelationServiceData.ServiceTabId,
                newCorrelationServiceData.ServiceTabName,
                newCorrelationServiceData.ServiceOwnerDataId,
                newCorrelationServiceData.ServiceBillingDataId,
                modifiedByLogin,
                modifiedFromIpAddress,
                descErrore, returnValue);
            transationResult.ReturnValue = Convert.ToInt32(returnValue.Value);
            transationResult.DescErrore = descErrore.Value.ToString();
            return transationResult;
        }

        public List<int> RetrieveUnpaidOrders(string orderType, int days)
        {
            var unpaidOrders = new List<int>();

            var retVal = new ObjectParameter("ReturnValue", typeof(int));
            var errDesc = new ObjectParameter("ErrorDesc", typeof(string));
            var orders = dal.ArubaTechnorailContext.USP_Order_GetUnpaidOrders(orderType, days, errDesc, retVal);

            if (orders != null)
            {
                unpaidOrders.AddRange(orders.Select(o =>
                {
                    if (o != null) return o.Value;
                    return -1;
                }));
            }

            return unpaidOrders;
        }

        public void AddOrUpdateServiceNotes(ServiceNote serviceNote)
        {
            dal.ArubaTechnorailContext.USP_AddOrUpdateNota(
                serviceNote.ServiceId,
                serviceNote.ServiceTableName,
                serviceNote.Text,
                serviceNote.Operator,
                serviceNote.Priority);
        }

        /// <summary>
        /// Update an Item ([technorail].[dbo].[Items]). NB all the fields are required! If you miss a filed it'll be updated as NULL.
        /// </summary>
        /// <param name="orderItem">The item object to update</param>
        /// <returns></returns>
        public TransationResult UpdateItem(ArubaOrderItem orderItem)
        {
            var transationResult = new TransationResult();
            var returnValue = new ObjectParameter("return", typeof(int));
            var descErrore = new ObjectParameter("descErrore", typeof(string));
            dal.ArubaTechnorailContext.USP_Items_Update(
                orderItem.ItemsID,
                orderItem.OrderID,
                orderItem.ArticleID,
                orderItem.SaleAreaID,
                orderItem.AnagFatID,
                orderItem.AnagraphicCode,
                orderItem.Description,
                orderItem.UnitPrice,
                orderItem.Price,
                orderItem.FuturePrice,
                orderItem.ArticleRenewFlag,
                orderItem.Duration,
                orderItem.Quantity,
                orderItem.DismissFlag,
                orderItem.EvadedFlag,
                orderItem.EvadedDate,
                orderItem.BeginDateCompetence,
                orderItem.EndDateCompetence,
                orderItem.Renew,
                orderItem.StatusArticleID,
                orderItem.LinkID,
                orderItem.TableNameLink,
                orderItem.PaymentId,
                orderItem.PaymentTypeId,
                orderItem.InvoiceClosedFlag,
                orderItem.ModifyType,
                orderItem.ConversionTypeId,
                orderItem.SaleTypeID,
                orderItem.SalePromotionTypeID,
                orderItem.LooseCreditFlag,
                orderItem.OrderedPackageID,
                returnValue, descErrore);
            transationResult.ReturnValue = Convert.ToInt32(returnValue.Value);
            transationResult.DescErrore = descErrore.Value.ToString();
            return transationResult;
        }

        public bool TrySetSubConservationOrderProcessed(int orderId, out int errorCode, out string errorMessage)
        {
            ObjectParameter errorDescParam = new ObjectParameter("errorDesc", typeof(string)),
                            returnCodeParam = new ObjectParameter("returnValue", typeof(int));
            dal.ArubaTechnorailContext.USP_ConservazioneSostitutiva_EvadiPrimoOrdine(orderId, errorDescParam, returnCodeParam);

            errorMessage = (string)errorDescParam.Value ?? "";
            errorCode = (int)returnCodeParam.Value;
            return errorCode == 1;
        }

        public bool TrySetSubConservationRenewUpgradeOrderProcessed(int orderId, DateTime actualExpirationDateUtc, out int errorCode, out string errorMessage)
        {
            ObjectParameter errorDescParam = new ObjectParameter("errorDesc", typeof(string)),
                            returnCodeParam = new ObjectParameter("returnValue", typeof(int));

            dal.ArubaTechnorailContext.USP_ConservazioneSostitutiva_EvadiOrdineRinnovoUpgrade(orderId, actualExpirationDateUtc, errorDescParam, returnCodeParam);

            errorMessage = (string)errorDescParam.Value ?? "";
            errorCode = (int)returnCodeParam.Value;
            return errorCode == 1;
        }

        public bool TrySetSpidOrderProcessed(int orderId, out int errorCode, out string errorMessage)
        {
            ObjectParameter errorDescParam = new ObjectParameter("ErrorDesc", typeof(string)),
                            returnCodeParam = new ObjectParameter("ReturnValue", typeof(int));

            dal.ArubaTechnorailContext.USP_SPID_EvadiPrimoOrdine(orderId, errorDescParam, returnCodeParam);

            errorMessage = (string)errorDescParam.Value ?? String.Empty;
            errorCode = (int)returnCodeParam.Value;

            return errorCode == 1;
        }

        public bool TrySetSpidRenewOrderProcessed(int orderId, DateTime actualDateExpire, DateTime? actualIdentityExpire, out int errorCode, out string errorMessage)
        {
            ObjectParameter
                errorDescParam = new ObjectParameter("ErrorDesc", typeof(string)),
                returnCodeParam = new ObjectParameter("ReturnValue", typeof(int));

            dal.ArubaTechnorailContext.USP_SPID_EvadiOrdineRinnovo(orderId, actualDateExpire, actualIdentityExpire, errorDescParam, returnCodeParam);

            errorMessage = (string)errorDescParam.Value ?? String.Empty;
            errorCode = (int)returnCodeParam.Value;

            return errorCode == 1;
        }

        public TransationResult InserDatiSpedizioneOrdine(int orderId, int? idLoginTechnorail, ShipmentDetail shipmentDetail)
        {
            var transationResult = new TransationResult();
            ObjectParameter errorDescParam = new ObjectParameter("descErrore", typeof(string)),
                            returnCodeParam = new ObjectParameter("return", typeof(int));

            dal.ArubaTechnorailContext.USP_STD_DatiSpedizioneOrdine_Insert(orderId,
                shipmentDetail.Address,
                shipmentDetail.Place,
                shipmentDetail.ZipCode,
                shipmentDetail.CityName,
                shipmentDetail.ProvinceCode,
                shipmentDetail.CountryCode,
                idLoginTechnorail,
                shipmentDetail.Name,
                shipmentDetail.LastName,
                shipmentDetail.IdDeliveryPointType,
                shipmentDetail.ShipmentEmail,
                shipmentDetail.ShipmentPhone,
                shipmentDetail.DeliveryPointWeekTime,
                shipmentDetail.DeliveryPointSaturdayTime,
                errorDescParam,
                returnCodeParam);

            transationResult.ReturnValue = Convert.ToInt32(returnCodeParam.Value);
            transationResult.DescErrore = errorDescParam.Value.ToString();
            return transationResult;
        }

        public void InsertOrderCorrelation(int principalOrderID, int secondaryOrderID)
        {
            dal.ArubaTechnorailContext.USP_InsertOrderCorrelation(principalOrderID, secondaryOrderID);
        }

        /// <summary>
        /// Update anagrafica into Oceano with correct vat rate value
        /// </summary>
        /// <param name="idAnagrafica"></param>
        public UpdateOceanoAnagraficaVatRateValueResult UpdateOceanoAnagraficaVatRateValue(int idAnagrafica)
        {
            ServiceManager sm = new ServiceManager();
            var service = sm.GetOceanoTechnorailAnagraficaService();
            ValoreRitorno res = service.AggiornaCustomerValidate(idAnagrafica, "");
            return new UpdateOceanoAnagraficaVatRateValueResult()
            {
                ErrorDescription = res.DescrizioneErrore,
                ErrorNumber = res.NumeroErrore,
                Value = res.Valore
            };
        }

        /// <summary>
        /// Update anagrafica into Oceano with given vat rate value
        /// </summary>
        /// <param name="idAnagrafica"></param>
        /// <param name="rate"></param>
        /// <returns></returns>
        public UpdateOceanoAnagraficaVatRateValueResult UpdateOceanoAnagraficaVatRateValue(int idAnagrafica, string rate)
        {
            ServiceManager sm = new ServiceManager();
            var service = sm.GetOceanoTechnorailAnagraficaService();
            ValoreRitorno res = service.AggiornaCustomerValidate(idAnagrafica, rate);
            return new UpdateOceanoAnagraficaVatRateValueResult()
            {
                ErrorDescription = res.DescrizioneErrore,
                ErrorNumber = res.NumeroErrore,
                Value = res.Valore
            };
        }

        /// <summary>
        /// Insert note in case of error
        /// </summary>
        /// <param name="iDCloudComputing"></param>
        /// <param name="serviceTabName"></param>
        /// <param name="noteText"></param>
        /// <param name="op"></param>
        public void InsertNote(int iDTabServizio, string serviceTabName, string noteText, string operatore)
        {
            var descErrore = new ObjectParameter("DescErrore", typeof(string));
            var @return = new ObjectParameter("return", typeof(int));

            dal.ArubaTechnorailContext.USP_Note_Insert(iDTabServizio, serviceTabName, noteText, operatore, descErrore, @return);
        }

        /// <summary>
        ///
        /// </summary>
        /// <param name="iDTabServizio"></param>
        /// <param name="serviceTabName"></param>
        /// <param name="noteText"></param>
        /// <param name="operatore"></param>
        public void InsertNotDuplicatedNote(int iDTabServizio, string serviceTabName, string noteText, string operatore)
        {

            var note = dal.ArubaTechnorailContext.USP_Note_Get(iDTabServizio, serviceTabName);

            if (note != null && note.Any(x => x.Nota == noteText))
                return;

            InsertNote(iDTabServizio, serviceTabName, noteText, operatore);
        }


        public TransationResult InsertADSLFirstPurchaseOrder(DateTime dataOrdine, int iDAnagrafica, int iDArticoloServizio, string iPAddress, int? tipoPagamento, int iDAreaVendita, int durata, decimal costo, string nomeLinea, string cognomeLinea, string codiceFiscale, string partitaIva, string distrettoLinea, string numeroLinea, string distrettoRecapitoCliente, string numeroRecapitoCliente, string distrettoRecapitoFaxCliente, string numeroRecapitoFaxCliente, string comuneLinea, string codiceISTAT, string emailRecapitoCliente, string tipoIndirizzoRecapitoCliente, string indirizzoRecapitoCliente, string numeroCivicoRecapitoCliente, string login, string activationBuildingId, string cittaAttivazione, string codiceIstatAttivazione, string tipoIndirizzoAttivazione, string indirizzoAttivazione, string civicoAttivazione, string capAttivazione, string provinciaAttivazione, string codiceMigrazione, out int serviceId)
        {

            var transationResult = new TransationResult();
            ObjectParameter errorDescParam = new ObjectParameter("descErrore", typeof(string)),
                            returnCodeParam = new ObjectParameter("return", typeof(int)),
                            retServiceId = new ObjectParameter("serviceId", typeof(int));

            dal.ArubaTechnorailContext.USP_Adsl_InserisciOrdine_New(
                dataOrdine: dataOrdine,
                iDAnagrafica: iDAnagrafica,
                iDArticoloServizio: iDArticoloServizio,
                iPAddress: iPAddress,
                tipoPagamento: tipoPagamento,
                iDAreaVendita: iDAreaVendita,
                durata: durata,
                costo: costo,
                nomeLinea: nomeLinea,
                cognomeLinea: cognomeLinea,
                codiceFiscale: codiceFiscale,
                partitaIva: partitaIva,
                distrettoLinea: distrettoLinea,
                numeroLinea: numeroLinea,
                distrettoRecapitoCliente: distrettoRecapitoCliente,
                numeroRecapitoCliente: numeroRecapitoCliente,
                distrettoRecapitoFaxCliente: distrettoRecapitoFaxCliente,
                numeroRecapitoFaxCliente: numeroRecapitoFaxCliente,
                comuneLinea: comuneLinea,
                codiceISTAT: codiceISTAT,
                emailRecapitoCliente: emailRecapitoCliente,
                tipoIndirizzoRecapitoCliente: tipoIndirizzoRecapitoCliente,
                indirizzoRecapitoCliente: indirizzoRecapitoCliente,
                numeroCivicoRecapitoCliente: numeroCivicoRecapitoCliente,
                login: login,
                dispositivoChiamata: null,
                iDRivAna: 230,
                interfacciaPC: "win",
                iSDN: "No",
                oS: null,
                splitter: "No",
                activationBuildingId: activationBuildingId,
                cittaAttivazione: cittaAttivazione,
                codiceIstatAttivazione: codiceIstatAttivazione,
                tipoIndirizzoAttivazione: tipoIndirizzoAttivazione,
                indirizzoAttivazione: indirizzoAttivazione,
                civicoAttivazione: civicoAttivazione,
                cAPAttivazione: capAttivazione,
                provinciaAttivazione: provinciaAttivazione,
                codiceMigrazione: codiceMigrazione,
                descErrore: errorDescParam,
                @return: returnCodeParam,
                serviceId: retServiceId
            );

            transationResult.ReturnValue = Convert.ToInt32(returnCodeParam.Value);
            serviceId = Convert.ToInt32(retServiceId.Value);
            transationResult.DescErrore = errorDescParam.Value.ToString();

            return transationResult;

        }


        public TransationResult InsertADSLRenewOrder(int idAdsl, string iPAddress, int? tipoPagamento, int iDAreaVendita, int durata, decimal costo)
        {

            var transationResult = new TransationResult();
            ObjectParameter errorDescParam = new ObjectParameter("descErrore", typeof(string)),
                            returnCodeParam = new ObjectParameter("return", typeof(int));

            dal.ArubaTechnorailContext.USP_Adsl_InserisciRinnovo(
                tipoPagamento: tipoPagamento,
                iPAddress: iPAddress,
                iDAreaVendita: iDAreaVendita,
                durata: durata,
                iDAdsl: idAdsl,
                iDRivAna: 230,
                costo: costo,
                costoCavo: 0,
                descErrore: errorDescParam,
                @return: returnCodeParam
            );

            transationResult.ReturnValue = Convert.ToInt32(returnCodeParam.Value);
            transationResult.DescErrore = errorDescParam.Value.ToString();
            return transationResult;

        }

        public TransationResult InsertADSLUpgradeRenewOrder(int idAdsl, int idArticoloServizio, string iPAddress, int? tipoPagamento, int iDAreaVendita, int durata, decimal costo, decimal costoUpgrade)
        {

            var transationResult = new TransationResult();
            ObjectParameter errorDescParam = new ObjectParameter("descErrore", typeof(string)),
                            returnCodeParam = new ObjectParameter("return", typeof(int));

            dal.ArubaTechnorailContext.USP_Adsl_InserisciRinnovoUpgrade(
                tipoPagamento: tipoPagamento,
                iPAddress: iPAddress,
                iDAreaVendita: iDAreaVendita,
                durata: durata,
                iDAdsl: idAdsl,
                iDRivAna: 230,
                costo: costo,
                costoUpgrade: costoUpgrade,
                idArticoloServizio: idArticoloServizio,
                descErrore: errorDescParam,
                @return: returnCodeParam
            );

            transationResult.ReturnValue = Convert.ToInt32(returnCodeParam.Value);
            transationResult.DescErrore = errorDescParam.Value.ToString();
            return transationResult;

        }

        public void SetOrderEvaded(int orderId, DateTime evasionDate, DateTime validityBeginDate, DateTime validityEndDate)
        {
            dal.ArubaTechnorailContext.USP_EvadiOrdine(
                idOrdine: orderId,
                dataEvasione: evasionDate,
                dataInizioCompetenza: validityBeginDate,
                dataFineCompetenza: validityEndDate
            );
        }

        public void SetItemEvaded(int itemId, DateTime evasionDate, DateTime validityBeginDate, DateTime validityEndDate)
        {
            dal.ArubaTechnorailContext.USP_EvadiItem(
                idItem: itemId,
                dataEvasione: evasionDate,
                dataInizioCompetenza: validityBeginDate,
                dataFineCompetenza: validityEndDate
            );
        }

        public void SetConnectivityOrderMigrationCode(int orderId, string migrationCode)
        {
            dal.ArubaTechnorailContext.USP_CodiciMigrazioneConnettivita_Save(orderId, migrationCode);
        }

        public void AnonimizeContactForm(int contactId)
        {
            dal.ArubaTechnorailContext.USP_Form_Contatti_Anonymize(contactId);
        }

        public void InsertContactFormLog(int contactId, string description)
        {
            dal.ArubaTechnorailContext.USP_Form_Contatti_ProcessingLog_Insert(contactId, description);
        }

        public void InsertRegistroChiamate(int idOrdine, string codiceMigrazioneFonia, string meseRifTraffico, int? numeroChiamate, string durataTotale, string durataMedia, bool elaborata)
        {
            dal.ArubaTechnorailContext.USP_CodiciMigrazioneConnettivita_InsertRegistroChiamate(idOrdine, codiceMigrazioneFonia, meseRifTraffico, numeroChiamate, durataTotale, durataMedia, elaborata);
        }

        public void UpdateElaborataFromRegistroChiamate(int idOrdine, bool elaborata, int numeroTentativiElaborazioni)
        {
            dal.ArubaTechnorailContext.USP_CodiciMigrazioneConnettivita_UpdateElaborata(idOrdine, elaborata, numeroTentativiElaborazioni);
        }

        public void InsertFiberVoiceRechargeDetails(int fiberServiceId, int itemsId, FiberServiceVoiceRechargeStatus status, string requestId)
        {
            dal.ArubaTechnorailContext.USP_FiberVoiceDettagliRicariche_InsertDettaglio(fiberServiceId, itemsId, (int)status, requestId);
        }

        public void UpdateFiberVoiceRechargeDetailsStatus(int detailsId, FiberServiceVoiceRechargeStatus status)
        {
            dal.ArubaTechnorailContext.USP_FiberVoiceDettagliRicariche_UpdateStatus(detailsId, (int)status);
        }

        public void UpdateFiberVoiceRechargeDetailsWorkOrder(int detailsId, int workOrderId)
        {
            dal.ArubaTechnorailContext.USP_FiberVoiceDettagliRicariche_UpdateWorkOrderId(detailsId, workOrderId);
        }

        public void AddFiberEInvoicingOrderQueueItem(int orderId)
        {
            dal.ArubaTechnorailContext.USP_Fiber_AddEInvoicingOrderQueueItem(orderId);
        }

        public void DeleteFiberEInvoicingOrderQueueItem(int orderId)
        {
            dal.ArubaTechnorailContext.USP_Fiber_DeleteEInvoicingOrderQueueItem(orderId);
        }
    }
}