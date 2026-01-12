using Aruba.Business.DTO;
using Aruba.Business.DTO.Enums;
using Aruba.Business.ReadModel;
using Aruba.Interfaces.Common;
using Aruba.Managment.DAL.FullDAL;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.ServiceReferences;
using Aruba.ServiceReferences.CerberoService;
using Aruba.Technorail.DAL;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.Entity.Core.Objects;
using System.Data.SqlTypes;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Web.Security;


namespace Aruba.Interfaces.Model
{
    public class Payment_ModelInterface : ModelInterfaceBase
    {
        ArubaCommSysFullDAL dalCommSys = new ArubaCommSysFullDAL();
        ArubaTechnorailDAL dalTechnorail = new ArubaTechnorailDAL();
        private System.Data.Entity.DbContextTransaction _technorailTransaction;

        Aruba.Interfaces.ReadModel.COMM_ReadModelInterface comm_ReadModelInterface;
        TECHNO_COMM_ModelInterface techno_comm_ModelInterface;

        public Payment_ModelInterface(UserContext userContext)
            : base(userContext)
        {
            this.comm_ReadModelInterface = new Aruba.Interfaces.ReadModel.COMM_ReadModelInterface(UserContext);
            this.techno_comm_ModelInterface = new TECHNO_COMM_ModelInterface(UserContext);
        }

        public void BeginTransaction()
        {
            _technorailTransaction = dalTechnorail.ArubaTechnorailContext.Database.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
        }

        public void RollbackTransaction()
        {
            if (_technorailTransaction != null)
            {
                _technorailTransaction.Rollback();
                _technorailTransaction = null;
            }
        }

        public void CommitTransaction()
        {
            if (_technorailTransaction != null)
            {
                _technorailTransaction.Commit();
                _technorailTransaction = null;
            }
        }

        public InsertPaymentResult InsertPayment(Aruba.Business.DTO.Payment parameter, string createdBy)
        {
            var insertPaymentResult = new InsertPaymentResult();

            var updatedSignalledPaymentStatus =  default(SignalledPaymentStatus?);

            var orderCodes_ToBeProcessed_Result_List = new List<string>();
            var order_Result_List = new List<OrderInfo>();

            ObjectParameter PaymentID = new ObjectParameter("PaymentID", typeof(int));

            using (var dbContextTransaction = dalCommSys.Context.Database.BeginTransaction())
            {
                var existsPaymentWithSameTransactionID = dalCommSys.Context.GetPayments(null, null, parameter.TransactionID, null, null, null, null, null, null, null, null, null, null, null, null, null, null).Any(); //TODO
                var paymentStatus = (existsPaymentWithSameTransactionID ? PaymentStatus.Duplicated: PaymentStatus.Received);

                dalCommSys.Context.InsertPayment(
                    parameter.CompanyCode
                    , parameter.PaymentTypeCode
                    , parameter.PaymentTypeSubCode
                    , (int)paymentStatus
                    , parameter.CurrencyCode
                    , parameter.Amount
                    , parameter.CreditDate
                    , parameter.AuthorizationCode
                    , parameter.PaymentDate
                    , parameter.BankTransactionCode
                    , parameter.VCC
                    , parameter.PostOffice
                    , parameter.TransactionID
                    , parameter.PostalSlipRef
                    , parameter.PostalSlipCheck
                    , DateTime.UtcNow
                    , createdBy
                    , PaymentID
                    );

                if ((int)PaymentID.Value > 0)
                {
                    if (paymentStatus == PaymentStatus.Received)
                    {
                        //Inserting in the PaymentOrder Tables
                        foreach (PaymentOrder po in parameter.PaymentOrders)
                        {
                            ObjectParameter paymentOrderID = new ObjectParameter("PaymentOrderID", typeof(int));
                            int result1 = dalCommSys.Context.InsertPaymentOrder(
                                    po.OrderCode
                                    , (int)PaymentID.Value
                                    , po.Amount
                                    , po.ActiveRebate
                                    , po.PassiveRebate
                                    , paymentOrderID
                                );
                        }

                        var paymentWithOrderAlreadyPaid = false;

                        foreach (var orderCode in parameter.PaymentOrders.Select(po => po.OrderCode).Distinct().ToList())
                        {
                            var paymentsOrders = dalCommSys.Context.GetPaymentOrders(null, orderCode);
                            var paymentsOrders_TotalAmount = paymentsOrders.Select(x => x.Amount).Sum();

                            var comm_ReadModelInterface = new Aruba.Interfaces.ReadModel.COMM_ReadModelInterface(UserContext);
                            var orderInfo = this.comm_ReadModelInterface.GetOrders(null, null, null, null, orderCode, null, null, null, null, null,
                                null, null, null, null, null, null, null, null, null, null, null, null, null).OrderInfoList.Single();

                            paymentWithOrderAlreadyPaid |= (paymentsOrders_TotalAmount > orderInfo.TotalPriceWithVat);

                            if (paymentsOrders_TotalAmount >= orderInfo.TotalPriceWithVat)
                            {
                                UpdateOrderPaymentStatus(orderCode, OrderPaymentStatus.Paid.ToString());

                                if (orderInfo.Status == Aruba.Business.ReadModel.Enums.OrderStatus.Inserted) //TODO: need ? if false ?
                                {
                                    orderInfo.Status = Aruba.Business.ReadModel.Enums.OrderStatus.ToBeProcessed;

                                    dalCommSys.Context.UpdateOrderStatus(orderCode, (int)orderInfo.Status, UserContext.UserName, DateTime.UtcNow);

                                    orderCodes_ToBeProcessed_Result_List.Add(orderCode);
                                }
                            }

                            var order_Result = order_Result_List.Where(o => o.OrderCode == orderInfo.OrderCode).Single();
                            if (order_Result != null)
                            {
                                order_Result_List.Remove(order_Result);
                            }
                            order_Result_List.Add(orderInfo);
                        }

                        var paymentStatusID = paymentWithOrderAlreadyPaid
                            ? (int) PaymentStatus.OrderAlreadyPaid
                            : (int) PaymentStatus.Associated;

                        dalCommSys.Context.UpdatePaymentStatus((int)PaymentID.Value, paymentStatusID, UserContext.UserName, DateTime.UtcNow);


                        switch (parameter.PaymentTypeCode.ToUpperInvariantSmart())
                        {
                            case Consts.PaymentTypeCodes.CreditCard:

                                insertPaymentResult.SignalledPayment =
                                    this.comm_ReadModelInterface.GetSignalledPayment(null, null, parameter.TransactionID);

                                break;

                            case Consts.PaymentTypeCodes.PayPal:

                                insertPaymentResult.SignalledPayment =
                                    this.comm_ReadModelInterface.GetSignalledPayment(null, parameter.TransactionID, null);

                                break;

                            case Consts.PaymentTypeCodes.WireTransfer:
                            case Consts.PaymentTypeCodes.NonPrecompiledPaymentSlip:
                            case Consts.PaymentTypeCodes.PrecompiledPaymentSlip:
                                throw new NotImplementedException(parameter.PaymentTypeCode + ": TODO");
                            default:
                                throw new WorkflowOperationException(MessageCodesPayment.ERR_SIGNALLEDPAYMENT_PAYMENTTYPE_NOT_IMPLEMENTED);
                        }

                        if (insertPaymentResult.SignalledPayment != null)
                        {
                            updatedSignalledPaymentStatus = SignalledPaymentStatus.Confirmed;

                            dalCommSys.Context.UpdateSignalledPaymentStatus(insertPaymentResult.SignalledPayment.SignalledPaymentStatusID,
                                (int)updatedSignalledPaymentStatus, UserContext.UserName, DateTime.UtcNow);
                        }
                    }

                    dbContextTransaction.Commit();
                }

                insertPaymentResult.PaymentInfo = this.comm_ReadModelInterface.GetPayments(null, null, null, null, null, null, null, null,
                    (int)PaymentID.Value, null, null, null, null, null, null, null).PaymentInfoList.Single();

                insertPaymentResult.SignalledPayment.SignalledPaymentStatusID = (int)updatedSignalledPaymentStatus;

                insertPaymentResult.OrdersInfos = order_Result_List.ToArray();
                insertPaymentResult.OrderCodes_ToBeProcessed = orderCodes_ToBeProcessed_Result_List.ToArray();

                return insertPaymentResult;
            }
        }

        public bool ModifyPayment(Aruba.Business.DTO.Payment parameter, string modifiedBy)
        {
            return true;
            //ObjectParameter upd_result = new ObjectParameter("Result_Update", typeof(int));
            //dalCommSys.Context.UpdatePayment(parameter.PaymentID
            //    , parameter.CompanyID
            //    , parameter.PaymentTypeID
            //    , parameter.PaymentStatusID
            //    , parameter.Description
            //    , parameter.CurrencyID
            //    , parameter.Amount
            //    , parameter.CreditDate
            //    , parameter.InvoiceReference
            //    , parameter.ShopCode
            //    , parameter.AuthorizationCode
            //    , parameter.PayerName
            //    , parameter.PayerEmail
            //    , parameter.PaymentDate
            //    , parameter.BankTransactionCode
            //    , parameter.PaymentReason
            //    , parameter.VCC
            //    , parameter.PostOffice
            //    , parameter.PostalSlipRef
            //    , parameter.PostalSlipCheck
            //    , parameter.TransactionID
            //    , parameter.ExportedToBilling
            //    , parameter.ModifiedBy
            //    ,upd_result
            //    );

            //if ((int)upd_result.Value > 0)
            //{
            //    return true;
            //}
            //else
            //{
            //    return false;
            //}

        }

        public int InsertSignalledPayment(Aruba.Business.DTO.SignalledPayment parameter, string createdBy)
        {
            var signalledPaymentID = new ObjectParameter("SignalledPaymentID", typeof(int));

            using (var dbContextTransaction = dalCommSys.Context.Database.BeginTransaction())
            {
                // int paymentStatusID = 1;
                int result = 0;

                dalCommSys.Context.InsertSignalledPayment(
                        signalledPaymentID
                    , parameter.CompanyCode
                    , parameter.PaymentTypeCode
                    , parameter.PaymentTypeSubCode
                    , parameter.SignalledPaymentStatusID
                    , parameter.OrderCode
                    , parameter.Description
                    , parameter.CurrencyCode
                    , parameter.Amount
                    , parameter.ShopCode
                    , parameter.AuthorizationCode
                    , parameter.PayerName
                    , parameter.PayerEmail
                    , parameter.PaymentDate
                    , createdBy
                    );


                if (signalledPaymentID.Value != null)
                {
                    result = (int)signalledPaymentID.Value;

                    UpdateOrderPaymentStatus(parameter.OrderCode, OrderPaymentStatus.Signalled.ToString());

                    dalCommSys.Context.UpdateOrderStatus(parameter.OrderCode, (int)OrderStatus.ToBeProcessed, createdBy, DateTime.UtcNow);

                    dbContextTransaction.Commit();
                }

                return result;
            }

        }

        public bool UpdateOrderPaymentStatus(string orderCode, string payStatus)
        {
            try
            {
                ObjectParameter objOutParam = new ObjectParameter("Result", typeof(int));
                dalCommSys.Context.UpdateOrderPaymentStatus(orderCode, payStatus, objOutParam);
                if (objOutParam.Value != null)
                {
                    if ((int)objOutParam.Value == 1)
                    {
                        return true;
                    }
                    else
                    {
                        return false;
                    }

                }
                else
                { return false; }

            }
            catch (Exception)
            {
                return false;

            }
        }


        public int InsertPaymentFile(Aruba.Business.DTO.PaymentFile parameter, string createdBy)
        {
            int result = 0;
            try
            {

                ObjectParameter objOutParam = new ObjectParameter("PaymentFileID", typeof(int));

                dalCommSys.Context.InsertPaymentFile(parameter.CompanyCode
                                                     , parameter.PaymentFileTypeID
                                                     , parameter.Filename
                                                     , parameter.Size, 1
                                                     , createdBy
                                                     , objOutParam);

                result = (int)objOutParam.Value;

            }
            catch (Exception ex)
            {
                throw ex;

            }
            return result;

        }

        public TransationResult AddArubaPayment(decimal price, ArubaPaymentTypes paymentType, ArubaPaymentSubTypes? paymentSubTypes, string transactionId = null, decimal commissionPrice = 0)
        {
            var transationResult = new TransationResult();
            var gestionePagamentiService = new ServiceManager().GetGestionePagamentiService();
            Aruba.ServiceReferences.GestionePagamenti_ServiceReference.returnValues response = null;

            var priceAsString = price.ToString("F4", new CultureInfo("it-IT"));

            switch (paymentType){
                case ArubaPaymentTypes.MandatoDiPagamento:
                    response = gestionePagamentiService.InserisciMandatodiPagamento(priceAsString);
                    break;
                case ArubaPaymentTypes.Omaggio:
                    response = gestionePagamentiService.InserisciOmaggio();
                    break;
                case ArubaPaymentTypes.PagamentoPosticipato30ggFineMese:
                case ArubaPaymentTypes.PagamentoPosticipato60ggFineMese:
                case ArubaPaymentTypes.PagamentoPosticipato90ggFineMese:
                case ArubaPaymentTypes.PagamentoPosticipato120ggFineMese:
                    response = gestionePagamentiService.InserisciPagamentoPosticipato(priceAsString, (int)paymentType);
                    break;
                case ArubaPaymentTypes.Credito:
                    response = gestionePagamentiService.InserisciCredito(priceAsString);
                    break;
                case ArubaPaymentTypes.PayPal:
                    response = gestionePagamentiService.InserisciPagamentoPayPal(transactionId, null, price.ToDouble(), commissionPrice.ToDouble(), (price - commissionPrice).ToDouble());
                    break;
                case ArubaPaymentTypes.Ingenico:
                    if (paymentSubTypes == null)
                    {
                        //if i use ingenico i must have also subtype
                        //gestionePagamentiService.InserisciPagamentoIngenico check if subtype is in table TipoPagamentiIngenico
                        throw new WorkflowOperationException(MessageCodesPayment.ERR_ADDARUBAPAYMENT_PAYMENTSUBTYPE_REQUIRED);
                    }
                    response = gestionePagamentiService.InserisciPagamentoIngenico(transactionId, (int)paymentSubTypes, null, price.ToDouble());
                    break;
                case ArubaPaymentTypes.CartaDiCredito:
                    response = gestionePagamentiService.InserisciCartadiCredito(transactionId, DateTime.Now.ToString("dd/MM/yyyy"),
                                price.ToString("0.##", CultureInfo.InvariantCulture).Replace(".", ","),
                                null);
                    break;
            }

            if (response != null)
            {
                int resultNumber;
                bool isNumericResponse = int.TryParse(response.returnValue,out resultNumber);

                return new TransationResult()
                {
                    ReturnValue = isNumericResponse ? resultNumber : -1,
                    DescErrore = response.ErrorDescription
                };
            }
            else
            {
                return new TransationResult()
                {
                    ReturnValue = -1,
                    DescErrore = "Tipo pagamento non riconosciuto"
                };
            }

        }

        public TransationResult SetArubaPayment(ArubaPayment payment, bool flagFatturaChiusura = true)
        {
            var responseAddArubaPayment = AddArubaPayment(payment.Price, payment.PaymentType, payment.PaymentSubType, payment.TransactionId, payment.CommissionsPrice);

            if (responseAddArubaPayment.ReturnValue > 0)
            {
                int paymentId = responseAddArubaPayment.ReturnValue;

                var gestionePagamentiService = new ServiceManager().GetGestionePagamentiService();
                string orderIdStringList = null;
                string itemIdStringList = null;

                if (payment.OrderIds != null && payment.OrderIds.Any())
                {
                    orderIdStringList = string.Join(";", payment.OrderIds);
                }

                if (payment.ItemIds != null && payment.ItemIds.Any())
                {
                    itemIdStringList = string.Join(";", payment.ItemIds);
                }

                var response = gestionePagamentiService.ImpostaPagato(paymentId.ToString(), orderIdStringList, itemIdStringList, (int)payment.PaymentType, payment.SendMail);
                int responseValue = 0;
                if (response.ErrorNumber == "0")
                {
                    //If is Omaggio set all FlagFatturaChiusura
                    if (payment.PaymentType == ArubaPaymentTypes.Omaggio)
                    {
                        foreach (var orderId in payment.OrderIds)
                        {
                            techno_comm_ModelInterface.SetOrdersInvoicingClosedFlag(int.Parse(orderId), flagFatturaChiusura, payment.SetInvoicingClosedFlagForFreeDiscountArticles);
                        }
                    }

                    responseValue = paymentId;
                }
                else
                {
                    responseValue = -1;
                }

                return new TransationResult()
                {
                    ReturnValue = responseValue,
                    DescErrore = response.ErrorDescription
                };
            }
            else
            {
                return new TransationResult()
                {
                    ReturnValue = responseAddArubaPayment.ReturnValue,
                    DescErrore = responseAddArubaPayment.DescErrore
                };
            }
        }

        public void SetOrderBilled(OrderBilled orderBilled)
        {
            dalTechnorail.ArubaTechnorailContext.USP_ImpostaOrdineFatturato(orderBilled.OrderId, orderBilled.PaymentId);
        }

        /// <summary>
        /// Verifica se l'ordine non è pagato 
        /// se il valore di ritorno è 0, allora non è pagato
        /// se è negativo, è pagato
        /// </summary>
        /// <param name="orderId"></param>
        /// <returns>bool</returns>
        public bool CheckOrderIsNotPayed(string orderId, string itemsId)
        {
            bool result = false;

            if (string.IsNullOrWhiteSpace(orderId) && string.IsNullOrWhiteSpace(itemsId))
                throw new Exception("CheckOrderIsNotPayed - Null Arguments");

            using (var gestionePagamentiService = new ServiceManager().GetGestionePagamentiService())
            {
                if (gestionePagamentiService == null)
                    throw new NullReferenceException(nameof(gestionePagamentiService));

                var response = gestionePagamentiService.ControllaNonPagato(orderId, itemsId);
                if (response == null)
                    throw new Exception($"Error on GestionePagamenti.ControllaNonPagato - Parameter orderId : {orderId} - result is null");

                int codeResponse = 0;

                if (int.TryParse(response.ErrorNumber, out codeResponse))
                {
                    result = string.IsNullOrWhiteSpace(response.ErrorDescription) && codeResponse.Equals(0);
                }
            }

            return result;
        }
    }
}



