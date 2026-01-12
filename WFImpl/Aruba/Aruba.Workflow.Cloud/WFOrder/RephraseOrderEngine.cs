using System;
using Aruba.Business.DTO.Enums;
using Aruba.Business.ReadModel;
using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;

namespace Aruba.Workflow.Cloud.WFOrder
{
    public class RephraseOrderEngine
    {
        private readonly TECHNO_CLOUD_ModelInterface _cloudModel;
        private readonly TECHNO_CLOUD_ReadModelInterface _cloudReadModel;
        private readonly TECHNO_COMM_ModelInterface _technoCommModel;
        private readonly TECHNO_COMM_ReadModelInterface _technoCommReadModel;
        private readonly TECHNO_SERV_ReadModelInterface _tReadModel;

        private readonly string _tableNameLink;


        public RephraseOrderEngine(TECHNO_CLOUD_ModelInterface cloudModel
            , TECHNO_CLOUD_ReadModelInterface cloudReadModel
            , TECHNO_COMM_ReadModelInterface technoCommReadModel
            , TECHNO_SERV_ReadModelInterface technoServReadModel
            , TECHNO_COMM_ModelInterface technoCommModel
            , string tableNameLink)
        {
            _cloudModel = cloudModel;
            _cloudReadModel = cloudReadModel;
            _technoCommReadModel = technoCommReadModel;
            _tReadModel = technoServReadModel;
            _technoCommModel = technoCommModel;
            _tableNameLink = tableNameLink;
        }

        public bool NeedToGenerateNewCCService(Business.ReadModel.CloudComputing cloudComputingService)
        {
            return (cloudComputingService.ServiceState == Business.ReadModel.Enums.CloudServiceState.WaitingForPayment);
        }

        public int GetCloudComputing(Business.ReadModel.CloudComputing cloudComputingService)
        {
            //Get CloudComputingService
            int cloudComputingID;

            //Test cloud computing service status
            if (NeedToGenerateNewCCService(cloudComputingService))
            {
                //Make new CloudComputingService: the 'original' one will be deleted in the final step because the SP test if cloud computing service status is 6 'Attesa pagamento'
                cloudComputingID = InsertCloudComputing(cloudComputingService);
                if (cloudComputingID <= 0)
                    throw new WorkflowOperationException(
                        MessageCodesCloud.ERR_REPHRASE_ORDER_ADMIN_INSERT_NEW_CCSRV);
            }
            else
            {
                //Else the cloud computing service is good keep it
                cloudComputingID = cloudComputingService.IDCloudComputing;
            }

            return cloudComputingID;
        }

        public int InsertOrder(Business.ReadModel.CloudOrderDetails orderDetails, int vatRateID)
        {
            var insertOrderResult = _technoCommModel.InsertOrder(orderDetails.ArticleID.Value, orderDetails.CustomerID.Value,
                orderDetails.PaymentID, orderDetails.PaymentType, orderDetails.OrderDate,
                orderDetails.ActivationDate, orderDetails.ExpirationDate, orderDetails.RivAnaID,
                orderDetails.IPAddress, orderDetails.Discarded, orderDetails.ConversionType,
                orderDetails.PreviousService, orderDetails.ConversionArticleID, orderDetails.DateOKFlag,
                orderDetails.UpdateDate, orderDetails.InvoiceClosedFlag, orderDetails.LooseCreditFlag,
                orderDetails.OrderServiceArticleID, orderDetails.OrderedPackageID,
                vatRateID, orderDetails.CurrencyID);

            if (insertOrderResult.ReturnValue <= 0)
                throw new WorkflowOperationException(MessageCodesCloud.ERR_CLOUD_ORDER_INSERT_FAILED.AddPar(insertOrderResult.DescErrore));

            return insertOrderResult.ReturnValue;
        }

        public int InsertCloudOrderDetails(int orderID, int newOrderID, decimal amount)
        {
            var ordiniCloudResult = _cloudReadModel.GetOrdineCloud(orderID);
            if (ordiniCloudResult == null || ordiniCloudResult.OrderID <= 0)
                throw new WorkflowOperationException(MessageCodesCloud.ERR_REPHRASE_ORDER_ADMIN_GET_CLOUD_ORDER);

            //Make ordini cloud 
            var insertOrdiniCloudResult = _cloudModel.InsertCloudOrderDetail(new Business.DTO.CloudComputingOrderDetail
            {
                OrderDate = ordiniCloudResult.OrderDate,
                IsFirstOrder = true,
                OrderId = newOrderID,
                RechargePrice = amount
            });

            if (insertOrdiniCloudResult <= 0)
                throw new WorkflowOperationException(MessageCodesCloud.ERR_REPHRASE_ORDER_ADMIN_INSERT_CLOUD_ORDER);

            return insertOrdiniCloudResult;
        }

        public void InsertOrderItemsAndRechargeDetails(Business.ReadModel.CloudOrderDetails orderDetails, decimal amount, int newOrderID, int cloudComputingID)
        {
            if (orderDetails == null) throw new ArgumentNullException(nameof(orderDetails));
            //Insert items and Recharge Details
            foreach (var item in orderDetails.Items)
            {
                var price = (item.IDArticolo == 1643 || item.IDArticolo == 1644) ? amount : item.Costo; //1643 and 1644 are 'Cloud Computing' and 'Ricarica Credito'. Other possible value is 1708 'Sconto Cloud', in this case we must keep original amount.

                var tempItem = new Business.DTO.ArubaOrderItem
                {
                    AnagFatID = item.IDAnagFat,
                    OrderID = newOrderID,
                    AnagraphicCode = item.CodiceAnagrafico,
                    LooseCreditFlag = item.FlagPerditaCredito,
                    SaleTypeID = item.IDTipoVendita,
                    InvoiceClosedFlag = item.FlagFatturaChiusura,
                    ArticleID = item.IDArticolo,
                    ArticleRenewFlag = item.FlagArticoloRinnovo,
                    BeginDateCompetence = item.DataInizioCompetenza,
                    ConversionTypeId = item.IDTipoConversione,
                    Description = item.Descrizione,
                    DismissFlag = item.FlagDisdetto,
                    Duration = item.Durata,
                    EndDateCompetence = item.DataFineCompetenza,
                    EvadedDate = item.DataEvasione,
                    EvadedFlag = item.FlagEvaso,
                    FuturePrice = item.CostoFuturo,
                    LinkID = cloudComputingID, //LinkID is CloudComputing Service ID
                    ModifyType = item.TipoModifica,
                    OrderedPackageID = item.IDPacchettoOrdinato,
                    PaymentId = item.IDPagamento,
                    PaymentTypeId = item.IDTipoPagamenti,
                    Price = price,
                    Quantity = item.Quantita,
                    Renew = item.Rinnovo,
                    SaleAreaID = item.IDAreaVendita,
                    SalePromotionTypeID = item.IDOffertaVendita,
                    StatusArticleID = item.IDStatusArticoli,
                    TableNameLink = item.NomeTabCollegamento,
                    UnitPrice = item.CostoUnitario
                };

                var insertItemResult = _technoCommModel.InsertItem(tempItem);

                if (insertItemResult.ReturnValue <= 0)
                    throw new WorkflowOperationException(
                        MessageCodesCloud.ERR_REPHRASE_ORDER_ADMIN_INSERT_ORDER_ITEM.AddPar(
                            insertItemResult.ReturnValue, insertItemResult.DescErrore));

                //If item has payment then blank it
                if (item.IDPagamento.HasValue)
                {
                    item.IDPagamento = null;
                    _technoCommModel.UpdateItem(fromDalToDTO(item));
                }

                //Recharge details
                if (item.Detail != null)
                {
                    var cloudRechargeDetail = new Business.DTO.CloudRechargeDetail()
                    {
                        CloudRechargeState = (CloudRechargeState)item.Detail.StatusId,
                        IdItem = insertItemResult.ReturnValue,
                        IdCloudComputing = cloudComputingID
                    };

                    var rechargeDetailId = _cloudModel.InsertCloudRechargeDetail(cloudRechargeDetail);
                    if (rechargeDetailId <= 0)
                        throw new WorkflowOperationException(
                            MessageCodesCloud.ERR_CLOUD_RECHARGE_DETAIL_INSERT_FAILED);
                }
            }
        }

        public void InsertCorrelationServiceData(Business.ReadModel.CloudComputing cloudComputingService, int newCloudComputingId)
        {
            if (cloudComputingService == null) throw new ArgumentNullException(nameof(cloudComputingService));

            if (!NeedToGenerateNewCCService(cloudComputingService))
                return;

            //Get billing and service owner data 
            var billingData = _technoCommReadModel.GetBillingData(cloudComputingService.IDCloudComputing, _tableNameLink);
            var ownerData = _technoCommReadModel.GetOwnerData(cloudComputingService.IDCloudComputing, _tableNameLink);

            //Insert correlation
            var correlationServiceData = new Business.DTO.CorrelationServiceData()
            {
                ServiceBillingDataId = billingData.BillingDataId,
                ServiceOwnerDataId = ownerData.OwnerDataId,
                ServiceTabId = newCloudComputingId,
                ServiceTabName = _tableNameLink
            };
            var retCorrelationServiceData = _technoCommModel.InsertCorrelationServiceData(correlationServiceData);
            if (retCorrelationServiceData.ReturnValue <= 0)
            {
                throw new WorkflowOperationException(MessageCodesCloud.ERR_CLOUD_CORRELATION_SERVICE_DATA_INSERT_FAILED.AddPar(retCorrelationServiceData.DescErrore));
            }
        }




        private int InsertCloudComputing(Business.ReadModel.CloudComputing existingService)
        {
            if (existingService == null) throw new ArgumentNullException(nameof(existingService));

            var cloudComputingToInsert = new Business.DTO.CloudComputing();
            cloudComputingToInsert.IDLogin = existingService.IDLogin;
            cloudComputingToInsert.ServiceState = (CloudServiceState)existingService.ServiceState;
            cloudComputingToInsert.ThresholdAlertSMS = existingService.ThresholdAlertSMS;
            cloudComputingToInsert.LanguageCode = existingService.LanguageCode;
            cloudComputingToInsert.SMSAlert = existingService.SMSAlert;
            cloudComputingToInsert.CompanyID = existingService.CompanyID;
            cloudComputingToInsert.ParentCompanyID = existingService.ParentCompanyId;
            cloudComputingToInsert.FriendCodeID = existingService.FriendCodeID;
            cloudComputingToInsert.GeneratedFriendCoupon = existingService.GeneratedFriendCoupon;
            cloudComputingToInsert.UserType = (CloudComputingUserType)existingService.ServiceType;
            cloudComputingToInsert.ResellerName = existingService.ResellerName;
            cloudComputingToInsert.ResellerTag = existingService.ResellerTag;
            cloudComputingToInsert.PaymentTypeId = existingService.PaymentTypeId;

            return _cloudModel.InsertCloudComputing(cloudComputingToInsert);
        }

        private Business.DTO.ArubaOrderItem fromDalToDTO(Business.ReadModel.CloudOrderItemWithRechargeDetail item)
        {
            if (item == null) throw new ArgumentNullException(nameof(item));
            return new Business.DTO.ArubaOrderItem
            {
                ItemsID = item.IDItems,
                AnagFatID = item.IDAnagFat,
                OrderID = item.IDOrdine,
                AnagraphicCode = item.CodiceAnagrafico,
                LooseCreditFlag = item.FlagPerditaCredito,
                SaleTypeID = item.IDTipoVendita,
                InvoiceClosedFlag = item.FlagFatturaChiusura,
                ArticleID = item.IDArticolo,
                ArticleRenewFlag = item.FlagArticoloRinnovo,
                BeginDateCompetence = item.DataInizioCompetenza,
                ConversionTypeId = item.IDTipoConversione,
                Description = item.Descrizione,
                DismissFlag = item.FlagDisdetto,
                Duration = item.Durata,
                EndDateCompetence = item.DataFineCompetenza,
                EvadedDate = item.DataEvasione,
                EvadedFlag = item.FlagEvaso,
                FuturePrice = item.CostoFuturo,
                LinkID = item.IDCollegamento,
                ModifyType = item.TipoModifica,
                OrderedPackageID = item.IDPacchettoOrdinato,
                PaymentId = item.IDPagamento,
                PaymentTypeId = item.IDTipoPagamenti,
                Price = item.Costo,
                Quantity = item.Quantita,
                Renew = item.Rinnovo,
                SaleAreaID = item.IDAreaVendita,
                SalePromotionTypeID = item.IDOffertaVendita,
                StatusArticleID = item.IDStatusArticoli,
                TableNameLink = item.NomeTabCollegamento,
                UnitPrice = item.CostoUnitario
            };
        }

        public void CleanUpRephrasedOrderPayment(Business.ReadModel.CloudOrderDetails orderDetails)
        {
            if (orderDetails == null) throw new ArgumentNullException(nameof(orderDetails));
            //Blank PaymentID on original order
            var updateOrderResult = _technoCommModel.UpdateOrder(orderDetails.OrderID, orderDetails.ArticleID.Value, orderDetails.CustomerID.Value,
                null, orderDetails.PaymentType, orderDetails.OrderDate,
                orderDetails.ActivationDate, orderDetails.ExpirationDate, orderDetails.RivAnaID,
                orderDetails.IPAddress, orderDetails.Discarded, orderDetails.ConversionType,
                orderDetails.PreviousService, orderDetails.ConversionArticleID, orderDetails.DateOKFlag,
                orderDetails.UpdateDate, orderDetails.InvoiceClosedFlag, orderDetails.LooseCreditFlag,
                orderDetails.OrderServiceArticleID, orderDetails.OrderedPackageID,
                orderDetails.VatRateCodeID, orderDetails.CurrencyID);

            if (updateOrderResult.ReturnValue <= 0)
                throw new WorkflowOperationException(MessageCodesCloud.ERR_REPHRASE_ORDER_ADMIN_UPDATE_ORDER.AddPar(updateOrderResult.ReturnValue, updateOrderResult.DescErrore));

        }

        public void CancelRephrasedOrder(int orderID)
        {
            var cancelResult = _tReadModel.CancelOrder(orderID);

            if (cancelResult.HasValue && cancelResult.Value < 0)
            {
                var errorCode = cancelResult ?? -1;
                throw new WorkflowOperationException(MessageCodesCloud.ERR_REPHRASE_ORDER_ADMIN_CANCEL_ORDER.AddPar(errorCode, "Not available. For more information see description on DB."));
            }
        }

        public void InsertCloudComputingRephrasedOrdersAssociation(int orderID, int newOrderID, DateTime insertDate, string rephraseOperator)
        {
            _cloudModel.InsertCloudComputingRephrasedOrdersAssociation(orderID, newOrderID, insertDate, rephraseOperator);
        }

        public void AddOrUpdateServiceNotes(int idCloudComputing, int orderID, int newOrderID, string rephraseOperator)
        {
            _technoCommModel.AddOrUpdateServiceNotes(new Business.DTO.ServiceNote()
            {
                Operator = rephraseOperator,
                Priority = null,
                ServiceId = idCloudComputing,
                ServiceTableName = "CloudComputing",
                Text = string.Format(@"Sostituzione Ordine {0} con Ordine {1} per partita iva errata", orderID, newOrderID)
            });
        }

        public int GenerateNewCCServiceIfNeeded(CloudComputing cloudComputingService)
        {
            var newCloudComputing = 0;
            if (!NeedToGenerateNewCCService(cloudComputingService))
            {
                return cloudComputingService.IDCloudComputing;
            }

            newCloudComputing = InsertCloudComputing(cloudComputingService);
            if (newCloudComputing <= 0)
                throw new WorkflowOperationException(
                    MessageCodesCloud.ERR_REPHRASE_ORDERS_ADMIN_INSERT_NEW_CCSRV);

            return newCloudComputing;
        }
    }
}