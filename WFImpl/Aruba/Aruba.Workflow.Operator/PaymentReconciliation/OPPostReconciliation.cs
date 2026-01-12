using Aruba.Business.DTO;
using Aruba.Business.ReadModel;
using Aruba.Business.ReadModel.CONNECTIVITY.MessageNet;
using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.ServiceReferences.PEC_FWServiceReference;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.Entity.Core.Mapping;
using System.Globalization;
using System.Linq;
using System.ServiceModel.Security;
using System.Text;
using DTO = Aruba.Business.DTO;

namespace Aruba.Workflow.Operator
{
    public class OPPostReconciliation : OperationBase<DTO.PaymentReconciliation, PaymentReconciliation_Result, NullWorkflowOperationValidator<DTO.PaymentReconciliation>>
    {
        private TECHNO_OPER_ReadModelInterface _readModelInterface;
        private TECHNO_OPER_ModelInterface _modelInterface;

        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public OPPostReconciliation(DTO.PaymentReconciliation parameter) : base(parameter) { }

        public override void Run()
        {
            var res = new CheckProcess_Result();

            try
            {
                _readModelInterface = new TECHNO_OPER_ReadModelInterface(UserContext);
                _modelInterface = new TECHNO_OPER_ModelInterface(UserContext);

                res = CheckProcess();

                var jsonIds = JsonConvert.SerializeObject(res.ExplodedOrderIds);

                if (!res.Exit)
                {
                    if (res.PerformUpdatePayment)
                    {
                        //var resultUpdatePayment = pag.AggiornaPagamentoCC(paymentId, Parameter.CollectionDate, Parameter.PaymentDetails, Parameter.Amount, orderExists, advanceOrder);
                        var resultUpdatePayment = _modelInterface.UpdatePayment(Parameter.GetPaymentType(),
                                                                                res.PaymentId,
                                                                                Parameter.Amount,
                                                                                Parameter.CollectionDate,
                                                                                res.OrderExists,
                                                                                res.IsAdvancedOrder,
                                                                                Parameter.PaymentDetails,
                                                                                (int)res.IngenicoPaymentType,
                                                                                Parameter.GetPaymentReference(),
                                                                                res.IngenicoUpdateOnlyDate,
                                                                                res.CheckPaymentDataFlow,
                                                                                res.UpdateAmount,
                                                                                Parameter.GetPostOffice(),
                                                                                res.PaymentIdFromOrderId,
                                                                                Parameter.GetProgressiveFlow(),
                                                                                (res.PerformIntertLogPayment ? Parameter.GetCro() : null));
                        if (!resultUpdatePayment)
                        {
                            //throw new Exception("Errore durante impostazione DataConto per pagamento " + idPagamento + ". Impossibile continuare, riprovare in un secondo momento.");
                            throw new WorkflowOperationException(MessageCodesPaymentReconciliation.ERR_UPDATEPAYMENT_FAILED.AddPar(res.PaymentId));
                        }
                        else
                        {
                            res.Message.Add("Updated payment with ID: " + res.PaymentId);
                        }
                    }

                    if (res.PerformUpdateOrderCost)
                    {
                        var resultUpdateOrderCost = _modelInterface.UpdateOrderCost(res.ExplodedOrderIds.Single(), res.CloudFoundItemId, Parameter.Amount, res.CloudFoundTaxRatePercentage);

                        if (!resultUpdateOrderCost)
                        {
                            throw new WorkflowOperationException(MessageCodesPaymentReconciliation.ERR_UPDATEORDERCOST_FAILED.AddPar(jsonIds));
                        }
                        else
                        {
                            res.Message.Add("Updated cost order ID: " + res.ExplodedOrderIds.Single());
                        }
                    }

                    if (res.PerformInsertPayment)
                    {
                        var newPaymentId = _modelInterface.InsertPayment(Parameter.GetPaymentType(),
                                                                         Parameter.Amount,
                                                                         Parameter.CollectionDate,
                                                                         false,
                                                                         Parameter.PaymentDate,
                                                                         Parameter.PaymentDetails,
                                                                         Parameter.GetPayPalFee(),
                                                                         Parameter.GetPaypalNet(),
                                                                         (int)res.IngenicoPaymentType,
                                                                         Parameter.GetPaymentReference(),
                                                                         Parameter.GetPostOffice(),
                                                                         Parameter.GetBulletinVCC(),
                                                                         Parameter.GetBulletinRef(),
                                                                         Parameter.GetCheckBulletinRef(),
                                                                         Parameter.GetProgressiveFlow(),
                                                                         Parameter.GetCro()
                                                                         );

                        if (newPaymentId == null)
                        {
                            //Non posso continuare se non riesco a creare un pagamento.!!
                            //throw new Exception("Errore durante creazione del pagamento CodAuth:" + Parameter.PaymentDetails + ", dataCarta :" + Parameter.PaymentDate + ", importo: " + Parameter.Amount + ". Impossibile continuare, riprovare in un secondo momento.");
                            throw new WorkflowOperationException(MessageCodesPaymentReconciliation.ERR_CREATEPAYMENT_FAILED.AddPar(Parameter.PaymentDetails, Parameter.PaymentDate, Parameter.Amount));
                        }
                        else
                        {
                            res.PaymentId = newPaymentId.Value;
                            res.Message.Add("Created payment with ID: " + res.PaymentId);
                        }
                    }

                    if (res.PerformUpdateCommunication && !res.PerformSetPaid) 
                    {
                        _modelInterface.UpdateCommunication(Parameter.GetPaymentType(), res.PaymentId, res.Communication.CommunicationId.Value, res.Communication.AnomalyOrderMismatch, false, res.Communication.DescriptionAnomaly);
                    }

                    if (res.PerformSetPaid)
                    {
                        var resultSetPaidOrders = SetPaidOrders(res.PaymentId, res.ExplodedOrderIds);

                        if (res.PerformUpdateCommunication) 
                        {
                            _modelInterface.UpdateCommunication(Parameter.GetPaymentType(), res.PaymentId, res.Communication.CommunicationId.Value, false, !resultSetPaidOrders, null);

                        }

                        if (!resultSetPaidOrders)
                        {

                            throw new WorkflowOperationException(MessageCodesPaymentReconciliation.ERR_SETPAID_FAILED.AddPar(jsonIds));
                            //PagamentiUtilsUtility.ScriviLogReport("\t" + contaLinea + "\t" + Parameter.PaymentDate.Date.ToString("dd/MM/yyyy") + "\t" + listOrdersId + "\t" + Parameter.PaymentDetails + "\t Errore durante imposta pagato su ordine", reportFileName);
                            //PagamentiUtilsUtility.scriviLog("   errore durante impostazione del pagamento su ordine " + listOrdersId, logFileName, percorsoLog);
                        }
                        else
                        {
                            res.Message.Add("Set Paid Order - Payment ID: " + res.PaymentId);
                        }

                    }
                }
                else
                {
                    if (Parameter.Amount < 0 && !res.ForceExit)
                    {
                        if (res.PaymentId == default(int))
                            throw new WorkflowOperationException(MessageCodesPaymentReconciliation.ERR_REFUNDPAYMENT_NOT_FOUND.AddPar(jsonIds));
                    }
                    else
                    {
                        //TODO CHECK Sollevare eccezione con Messaggio
                        if (!res.ForceOk)
                            throw new Exception(string.Join(Environment.NewLine, res.Message));
                    }

                }

                if (CheckOrdersFlowOrRefound(ref res) || Parameter.Amount < 0)
                {
                    Result = new PaymentReconciliation_Result
                    {
                        OrderIds = Parameter.GetOrders(),
                        PaymentId = res.PaymentId,
                        Messages = res.Message
                    };
                }
                else
                {
                    if (res.PaymentId != default(int))
                        res.Message.Add($"Scrap payment id {res.PaymentId} to manage.");

                    throw new WorkflowOperationException(MessageCodesPaymentReconciliation.ERR_CHECKPROCESS_FAILED.AddPar(string.Join(Environment.NewLine, res.Message)));

                }


            }
            catch (WorkflowOperationException e)
            {
                var message = e.Message;

                // Rollback creazione pagamento con MancaOrdine=1
                if (res.PerformInsertPayment && !res.EnableScrapCreationTechnorail)
                {
                    _modelInterface.RollBackInsertPayment(res.PaymentId);
                    message += Environment.NewLine + "Scrap payment removed (config EnableScrapCreationTechnorail = false) - Payment ID: " + res.PaymentId;
                }
                
                throw new WorkflowOperationException(e.MessageCode, message);
            }
            catch (Exception e)
            {
                //procedureInterne_ModelInterface.RollbackTransaction();
                throw new WorkflowOperationException(MessageCodesPaymentReconciliation.ERR_UNEXPECTED_ERROR.AddPar(e.ToString()));
            }

        }

        private CheckProcess_Result CheckProcess()
        {
            var res = new CheckProcess_Result();

            try
            {

                if (Parameter.ReconciliationCode?.ToUpper() == "ECOM")
                {
                    res.ForceExit = true;
                    res.Message.Add("ReconciliationCode set to ECOM. Impossible to continue.");
                }

                if (Parameter.GetOrders() != null) 
                {
                    var outTryParse = 0;
                    if (!int.TryParse(Parameter.GetOrders().First().ReplaceEx("MO", "", false), out outTryParse))
                    {
                        res.ForceExit = true;
                        res.Message.Add("Invalid Order ID format. Impossible to continue.");
                    }

                    if (_readModelInterface.CheckMigratedOrdersByOrderId(Parameter.GetOrders().FirstOrDefault()))
                    {
                        res.ForceExit = true;
                        res.Message.Add("Migrated order: the collection must be managed on the Core.");
                    }
                }


                if (!res.ForceExit)
                {
                    switch (Parameter.GetPaymentType())
                    {
                        case DTO.PaymentType.BollettinoBianco:
                            res = CheckProcessBollettinoBianco();
                            break;
                        case DTO.PaymentType.BollettinoPremarcato:
                            res = CheckProcessBollettinoPremarcatoMain();
                            break;
                        case DTO.PaymentType.Postagiro:
                            res = CheckProcessPostaGiro();
                            break;
                        case DTO.PaymentType.CartaCredito:
                            res = CheckProcessCreditCard();
                            break;
                        case DTO.PaymentType.Bonifico:
                            res = CheckProcessBonifico();
                            break;
                        case DTO.PaymentType.PayPal:
                            res = CheckProcessPayPal();
                            break;
                        case DTO.PaymentType.Ingenico:
                            var checkIngenicoResult = CheckIngenico();
                            res = CheckProcessIngenico(checkIngenicoResult);
                            break;
                        default:
                            break;
                    }

                    if (Parameter.Amount < 0)
                    {
                        res.PerformInsertPayment = false;
                        res.PerformSetPaid = false;
                        res.PerformUpdateOrderCost = false;
                        res.PerformUpdatePayment = false;
                    }
                }

            }
            catch (Exception e)
            {
                throw new WorkflowOperationException(MessageCodesPaymentReconciliation.ERR_CHECKPROCESS_FAILED.AddPar(e.ToString()));
            }

            return res;
        }

        private CheckProcess_Result CheckProcessPayPal()
        {
            var res = CheckCredCardPayPal();

            res.EnableScrapCreationTechnorail = bool.Parse(ConfigurationManager.AppSettings["PaymentReconciliation.EnableScrapCreationTechnorailPaypal"]);

            return res;
        }

        private CheckProcess_Result CheckProcessCreditCard()
        {
            var res = CheckCredCardPayPal();

            res.EnableScrapCreationTechnorail = bool.Parse(ConfigurationManager.AppSettings["PaymentReconciliation.EnableScrapCreationTechnorailSella"]);

            return res;
        }

        private CheckProcess_Result CheckCredCardPayPal()
        {

            var res = new CheckProcess_Result();

            var listOrdersId = string.Join(",", Parameter.GetOrders());

            var explodedOrderIds = _readModelInterface.GetOrdersByMultiorder(Parameter.GetOrders());

            res.ExplodedOrderIds = explodedOrderIds;

            var errorMessageCode = (MessageCode)null;
            var paymentId = (int?)null;

            //var databasePayments = db.FindPagamentoFromCodAuthCC(Parameter.PaymentDetails, Parameter.PaymentDate, Parameter.Amount);
            var databasePaymentIds = _readModelInterface.GetPaymentIds(Parameter.GetPaymentType(), Parameter.PaymentDetails, Parameter.PaymentDate, Parameter.Amount, Parameter.GetPayPalFee(), Parameter.GetPaypalNet(), null, null, null, null, null, null);

            if (databasePaymentIds.Any())
            {
                //paymentId = db.FindPagamentoFromCodAuthCCAndIdOrdine(Parameter.PaymentDetails, explodedOrderIds, Parameter.PaymentDate, Parameter.Amount);
                paymentId = _readModelInterface.GetPayments(Parameter.PaymentType, Parameter.PaymentDetails, Parameter.PaymentDate, Parameter.Amount, explodedOrderIds, Parameter.GetPayPalFee(), Parameter.GetPaypalNet())
                    .Select(x => x.PaymentId).FirstOrDefault();

                if (paymentId == default(int))
                    paymentId = databasePaymentIds.First();

                res.PaymentId = paymentId.Value;

                // Ricerca di un ordine associato al pagamento ed eventuale segnalazione anomalia
                var databaseOrderId = _readModelInterface.GetOrderIdByPaymentId(paymentId.Value);

                res.OrderExists = databaseOrderId != null;

                res.PerformSetPaid = true;

                if (!res.OrderExists)
                {
                    res.Message.Add("Il Pagamento non è associato ad alcun ordine");
                }
                else
                {
                    res.IsAdvancedOrder = _readModelInterface.IsAdvanceOrder(databaseOrderId.Value);

                    res.PerformSetPaid = false;

                    if (!CheckOrdersFlowOrRefound(ref res, databaseOrderId))
                    {
                        //Il pagamento è stato assegnato ad un ordine diverso rispetto a quello del flusso
                        errorMessageCode = MessageCodesPaymentReconciliation.ERR_DIFFERENTPAYMENT_ERROR.AddPar(paymentId, databaseOrderId, listOrdersId);
                        res.Message.Add(errorMessageCode.Message);
                    }
                }

                //Step 1: Aggiorna pagamento
                res.PerformUpdatePayment = true;
            }
            else
            {
                //Step 1:  Inserimento del pagamento
                res.PerformInsertPayment = true;
                res.PerformSetPaid = true;
            }
            //contaLinea = contaLinea + 1;
            //PagamentiUtilsUtility.scriviLog("-----------------------------------------------------------", logFileName, percorsoLog);

            if (errorMessageCode != null)
                throw new WorkflowOperationException(errorMessageCode);
            return res;
        }

        private bool CheckOrdersFlowOrRefound(ref CheckProcess_Result res, int? orderId) 
        {
            if (!res.ExplodedOrderIds.Any())
                res.ExplodedOrderIds = _readModelInterface.GetOrdersByMultiorder(Parameter.GetOrders());

            if (!orderId.HasValue)
                return false;

            return (res.ExplodedOrderIds.Contains(orderId.Value) ||
                    (res.ExplodedOrderIds.Any() && _readModelInterface.IsCanceledOrder(res.ExplodedOrderIds.First()) && _readModelInterface.IsRefundOrder(orderId.Value)));
        }

        private bool CheckOrdersFlowOrRefound(ref CheckProcess_Result res)
        {
            var associatedOrderID = _readModelInterface.GetOrderIdByPaymentId(res.PaymentId);

            return CheckOrdersFlowOrRefound(ref res, associatedOrderID);
        }

        private CheckIngenico_Result CheckIngenico()
        {
            var res = new CheckIngenico_Result();
            res.IngenicoPaymentType = IngenicoPaymentType.UNKNOW;
            res.IngenicoTransactionType = IngenicoTransactionType.Payment;
            res.IngenicoOperationToDo = IngenicoOperationToDo.Unknow;

            var recordtype = Parameter.GetRecordtype();
            var recordcategory = Parameter.Amount > 0 ? "+" : "-";

            switch (recordtype)
            {
                case "IP":
                case "RF":
                    res.IngenicoPaymentType = IngenicoPaymentType.BANK_TRANSFER;
                    break;
                case "ON":
                case "CR":
                case "CB":
                    res.IngenicoPaymentType = IngenicoPaymentType.CREDIT_CARD;
                    res.IngenicoTransactionType = IngenicoTransactionType.Refund;
                    break;
                case "AP":
                default:
                    break;
            }

            string code = recordcategory + "/" + recordtype;
            switch (code)
            {
                //Information records
                case "I/FH":
                    res.Description = "File header";
                    res.StatusId = 0;
                    res.IngenicoOperationToDo = IngenicoOperationToDo.Skip;
                    break;
                case "I/TM":
                    res.Description = "Total amount due percurrency";
                    res.StatusId = 0;
                    res.IngenicoOperationToDo = IngenicoOperationToDo.Skip;
                    break;
                case "I/FT":
                    res.Description = "File trailer";
                    res.StatusId = 0;
                    res.IngenicoOperationToDo = IngenicoOperationToDo.Skip;
                    break;

                //Data records—Alternative payments and Invoices
                case "X/SI":
                    res.Description = "A physical invoice has been sent";
                    res.StatusId = 950;
                    res.IngenicoOperationToDo = IngenicoOperationToDo.Skip;
                    break;
                case "X/DI":
                    res.Description = "An invoice has been rejected, not necessarily a physical invoice";
                    res.StatusId = 1100;
                    res.IngenicoOperationToDo = IngenicoOperationToDo.Skip;
                    break;
                case "X/IP":
                    res.Description = "An online capture of a non-card payment has occurred for one of these payment groups: eWallet, Real-time bank transfer, Voucher";
                    res.StatusId = 800;
                    res.IngenicoOperationToDo = IngenicoOperationToDo.Skip;
                    break;
                case "X/IA":
                    res.Description = "The transaction is waiting for approval and cannot be processed until it is approved. For this record type, status is evaluated when the WX file is created rather than at the WebCollect cut-off time.";
                    res.StatusId = 600;
                    res.IngenicoOperationToDo = IngenicoOperationToDo.Skip;
                    break;
                case "+/IP"://----2 on prod
                    res.Description = "A bank transfer or  payment is received one of these payment groups: Bank transfer, Cash, Check, eWalletl Invoice, Prepaid card, Real - time bank transfer";
                    res.StatusId = 1000;
                    res.IngenicoOperationToDo = IngenicoOperationToDo.Process;
                    break;
                case "-/IP":
                    res.Description = "A correction of a payment previously reported in a + IP record has occurred—Made by Ingenico ePayments if the payment appears to be matched to the wrong order";
                    res.StatusId = 1020;
                    res.IngenicoOperationToDo = IngenicoOperationToDo.Warning;
                    break;
                case "X/RI"://Non dovrebbe accadere, forse solo con paypal, verificare con warning
                    res.Description = "A reversal has occurred on a payment previously reported in a + IP record";
                    res.StatusId = 0;
                    res.IngenicoOperationToDo = IngenicoOperationToDo.Warning;
                    break;
                case "-/RI": //Non dovrebbe accadere, forse solo con paypal, verificare con warning
                    res.Description = "A reversal has occurred on a payment previously reported in a + IP record";
                    res.StatusId = 0;
                    res.IngenicoOperationToDo = IngenicoOperationToDo.Warning;
                    break;
                case "+/RI": //Non dovrebbe accadere, forse solo con paypal, verificare con warning
                    res.Description = "A correction of a reversal previously reported in a - RI record has occurred";
                    res.StatusId = 1020;
                    res.IngenicoOperationToDo = IngenicoOperationToDo.Warning;
                    break;
                case "-/RF":
                    res.Description = "A refund of a payment previously reported in a + IP record";
                    res.StatusId = 1800;
                    res.IngenicoOperationToDo = IngenicoOperationToDo.Process;
                    break;
                case "+/RF":
                    res.Description = "A correction of a refund previously reported in a - RF record has occurred—Made by Ingenico ePayments if the refund appears to have been matched to the wrong payment";
                    res.StatusId = 1810;
                    res.IngenicoOperationToDo = IngenicoOperationToDo.Warning;
                    break;
                case "X/IC":
                    res.Description = "A rejected credit card payment on an invoice has occurred";
                    res.StatusId = 1120;
                    res.IngenicoOperationToDo = IngenicoOperationToDo.Skip;
                    break;
                case "X/RT"://----153 on prod
                    res.Description = "A payment was not completed by the consumer";
                    res.StatusId = 0;
                    res.IngenicoOperationToDo = IngenicoOperationToDo.Skip;
                    break;

                //Data records—Credit card payments
                case "X/ON": //----777 on prod//capita nello stesso secondo in cui poi arriva il pagamento +ON, lo salto
                    res.Description = "payment sent for settlement but the payment is not yet received";
                    res.StatusId = 975;
                    res.IngenicoOperationToDo = IngenicoOperationToDo.Skip;
                    break;
                case "+/ON"://----531 on prod
                    res.Description = "A credit card is authorized online and settled and the payment is received";
                    res.StatusId = 1000;
                    res.IngenicoOperationToDo = IngenicoOperationToDo.Process;
                    break;
                case "-/ON":
                    res.Description = "A correction of a credit card payment, status 1150";
                    res.StatusId = 0;
                    res.IngenicoOperationToDo = IngenicoOperationToDo.Warning;
                    break;
                case "X/RN":
                    res.Description = "A credit card has been rejected by the Ingenico ePayments back office after successful online authorization—The payment is not processed";
                    res.StatusId = 1100;
                    res.IngenicoOperationToDo = IngenicoOperationToDo.Skip;
                    break;
                case "X/CR"://----7 on prod//dal file di prod e' stato emesso ub solo record per esempio per un rimborso per doppio pagamento con carta, warning
                    res.Description = "A refund is created";
                    res.StatusId = 800;
                    res.IngenicoOperationToDo = IngenicoOperationToDo.Warning;
                    break;
                case "-/CR"://----3 on prod//sembra comparire a volte con XCR
                    res.Description = "A refund of a credit card payment previously reported in a + ON record has occurred";
                    res.StatusId = 1800;
                    res.IngenicoOperationToDo = IngenicoOperationToDo.Process;
                    break;
                case "+/CR":
                    res.Description = "A correction of a refund on a credit card payment previously reported in a - CR record has occurred";
                    res.StatusId = 1850;
                    res.IngenicoOperationToDo = IngenicoOperationToDo.Warning;
                    break;
                case "-/CB":
                    res.Description = "A chargeback on a credit card payment previously reported in a + ON record has occurred";
                    res.StatusId = 1500;
                    res.IngenicoOperationToDo = IngenicoOperationToDo.Process;
                    break;
                case "+/CB":
                    res.Description = "A chargeback on a collected card payment has been withdrawn";
                    res.StatusId = 1030;
                    res.IngenicoOperationToDo = IngenicoOperationToDo.Warning;
                    break;
                case "X/CB":
                    res.Description = "An information request linked to a chargeback, such as a notification of chargeback(NOC) or a request for information(RFI), has occurred";
                    res.StatusId = 0;
                    res.IngenicoOperationToDo = IngenicoOperationToDo.Skip;
                    break;
                case "X/GP":
                    res.Description = "A credit card was approved through online authorization and sent for online settlement—There is no payment received by Ingenico ePayments in this transaction";
                    res.StatusId = 900;
                    res.IngenicoOperationToDo = IngenicoOperationToDo.Warning;
                    break;
                case "X/GR":
                    res.Description = "A refund on a credit card payment sent for online settlement—No actual refund is remitted by Ingenico ePayments in this transaction";
                    res.StatusId = 900;
                    res.IngenicoOperationToDo = IngenicoOperationToDo.Warning;
                    break;
                case "X/CD"://----1291 on prod
                    res.Description = "A payment has been declined";
                    res.StatusId = 0;
                    res.IngenicoOperationToDo = IngenicoOperationToDo.Skip;
                    break;
                case "X/RS":
                    res.Description = "A online settlement for an authorized payment was refused";
                    res.StatusId = 1120;
                    res.IngenicoOperationToDo = IngenicoOperationToDo.Skip;
                    break;
                case "X/RR":
                    res.Description = "A refund was rejected";
                    res.StatusId = 1850;
                    res.IngenicoOperationToDo = IngenicoOperationToDo.Skip;
                    break;
                case "X/GC":
                    res.Description = "A credit card was approved for auto-capture through online authorization for Gateway Plus";
                    res.StatusId = 800;
                    res.IngenicoOperationToDo = IngenicoOperationToDo.Skip;
                    break;
                case "X/GA":
                    res.Description = "A credit card was approved  through online authorization for Gateway Plus";
                    res.StatusId = 800;
                    res.IngenicoOperationToDo = IngenicoOperationToDo.Skip;
                    break;

                //Data records—Direct debit payments
                case "X/AG":
                    res.Description = "A direct debit payment has been rejected by Ingenico ePayments—These orders are not sent to the bank and no payment is collected";
                    res.StatusId = 1100;
                    res.IngenicoOperationToDo = IngenicoOperationToDo.Skip;
                    break;
                case "X/AB":
                    res.Description = "A direct debit payment has been rejected by the bank of the consumer";
                    res.StatusId = 1210;
                    res.IngenicoOperationToDo = IngenicoOperationToDo.Skip;
                    break;
                case "X/AP":
                    res.Description = "A direct debit payment has been received but it is not yet settled";
                    res.StatusId = 975;
                    res.IngenicoOperationToDo = IngenicoOperationToDo.Warning;
                    break;
                case "+/AP":
                    res.Description = "A direct debit payment has been received and settled";
                    res.StatusId = 1010;
                    res.IngenicoOperationToDo = IngenicoOperationToDo.Warning;
                    break;
                case "-/AR":
                    res.Description = "A direct debit payment, previously reported in a +AP record, has been reversed for one of these reasons: Reversed by the bank of the consumer, Reversed by the consumer";
                    res.StatusId = 0;
                    res.IngenicoOperationToDo = IngenicoOperationToDo.Warning;
                    break;
                case "+/AR":
                    res.Description = "A reversal of a collected direct debit payment has been withdrawn";
                    res.StatusId = 0;
                    res.IngenicoOperationToDo = IngenicoOperationToDo.Warning;
                    break;
                case "-/AF":
                    res.Description = "A refund of a direct debit payment, previously reported in a + AP record, performed by a bank and initiated by you, has occurred";
                    res.StatusId = 1800;
                    res.IngenicoOperationToDo = IngenicoOperationToDo.Warning;
                    break;
                case "+/AF":
                    res.Description = "A correction on a refund on a collected direct debit payment has occurred";
                    res.StatusId = 1810;
                    res.IngenicoOperationToDo = IngenicoOperationToDo.Warning;
                    break;
                case "X/AC": //----37 on prod
                    res.Description = "A payment has been canceled";//un pagamento non e' andato a buon fine, dal report sembra che siano righe singole, si puo saltare
                    res.StatusId = 99999;
                    res.IngenicoOperationToDo = IngenicoOperationToDo.Skip;
                    break;

                default:
                    res.IngenicoOperationToDo = IngenicoOperationToDo.Unknow;
                    break;
            }

            return res;
        }

        private CheckProcess_Result CheckProcessBollettinoBianco() 
        {
            var res = new CheckProcess_Result();

            res.EnableScrapCreationTechnorail = bool.Parse(ConfigurationManager.AppSettings["PaymentReconciliation.EnableScrapCreationTechnorailBollettino"]);

            res.Communication = _readModelInterface.FindCommunication(Parameter.GetPaymentType(), Parameter.GetPostOffice(), Parameter.GetBulletinRef(), Parameter.PaymentDate, Parameter.Amount, Parameter.GetBulletinVCC(), null);


            //controllo se il pagamento esiste già
            //string[] idPagamentoA = db.FindPagamentoFromBollettino(bollettino.Vcy, bollettino.UfficioPostale, bollettino.DataBollettino);
            var databasePaymentIds = _readModelInterface.GetPaymentIds(Parameter.GetPaymentType(), Parameter.PaymentDetails, Parameter.PaymentDate, Parameter.Amount, null, null, Parameter.GetBulletinVCC(), Parameter.GetPostOffice(), Parameter.PaymentDate, Parameter.GetBulletinRef(), null, Parameter.CollectionDate);
            if (!databasePaymentIds.Any())
            {
                //#region PAGAMENTO NON ESISTENTE!
                //in ogni caso inserisco il pagamento sulla tabella
                //PagamentiUtilsUtility.scriviLog("Pagamento con Vcy " + bollettino.Vcy + ", UfficioPostale " + bollettino.UfficioPostale + ", DataBollettino " + bollettino.DataBollettino.ToShortDateString() + " non esiste su DB", fileLog, percorsoLog);
                //tring idPagamento = p.InserisciPagamentoBollettinoBianco(bollettino.UfficioPostale, bollettino.Vcy, bollettino.DataContabile, bollettino.Importo.ToString(), bollettino.DataBollettino, false);

                res.PerformInsertPayment = true;

                res.PerformSetPaid = res.Communication.CommunicationExists;

                res.ExplodedOrderIds = _readModelInterface.GetOrdersByMultiorder(res.Communication.OrderIds);
                
                res.PerformUpdateCommunication = res.Communication.CommunicationExists;



                //if (!string.IsNullOrEmpty(idPagamento))
                //{
                //    if (resComunicazioni.esisteComunicazione)
                //    {
                        //PagamentiUtilsUtility.scriviLog("   creato pagamento con id " + idPagamento, fileLog, percorsoLog);
                        //PagamentiUtilsUtility.scriviLog("   recuperata segnalazione con id " + resComunicazioni.idComunicazione, fileLog, percorsoLog);

                        ////imposto pagato l'ordine segnalato
                        //bool pagatoOk = PagamentiUtilsUtility.ImpostaOrdiniPagati(idPagamento, resComunicazioni.listaIDOrdine, bollettino.Importo.ToString(), PagamentiUtilsUtility.TipoPagamento.BollettinoPostale, true, nome_file);
                        //PagamentiUtilsUtility.scriviLog("   esito impostazione del pagamento " + pagatoOk, fileLog, percorsoLog);

                        //if (!pagatoOk)
                        //{
                        //    string ordlist = "";
                        //    foreach (string s in resComunicazioni.listaIDOrdine)
                        //    {
                        //        ordlist += s + ";";
                        //    }
                        //    PagamentiUtilsUtility.scriviLog("   errore durante impostazione del pagamento su ordini " + ordlist, fileLog, percorsoLog);
                        //    PagamentiUtilsUtility.ScriviLogReport("\t " + bollettino.DataBollettino + "\t \t " + bollettino.UfficioPostale + "\t " + bollettino.Vcy + "\t Creato pagamento da assegnare", this.nomeReport);
                        //}




                        ////flag su comunicazione
                        //bool comOK = comu.AggiornaComunicazioni_DatiPagamento(resComunicazioni.idComunicazione, idPagamento, false, !pagatoOk);
                        //if (!comOK)
                        //{
                        //    //invio mail di anomalia
                        //    PagamentiUtilsUtility.InviaMailAnomalia("Errore evasione segnalazione cliente", "Errore durante evasione della segnalazione " + resComunicazioni.idComunicazione +
                        //        "\r\n effettuata con bollettino bianco in data " + DateTime.Now.ToString("dd-MM-yyyy hh:mm") +
                        //        "\r\n Esito imposta pagato: " + pagatoOk.ToString());
                        //}
                        //result = pagatoOk && comOK;
                    //}
                    //else
                    //{
                        ////il pagamento resta da assegnare
                        //PagamentiUtilsUtility.scriviLog("   il pagamento non è stato assegnato: IdPagamento=" + idPagamento + ", Vcy=" + bollettino.Vcy + ", UfficioPostale=" + bollettino.UfficioPostale + ", DataBollettino=" + bollettino.DataBollettino.ToShortDateString(), fileLog, PercorsoLog);
                        //PagamentiUtilsUtility.ScriviLogReport("\t " + bollettino.DataBollettino + "\t \t " + bollettino.UfficioPostale + "\t " + bollettino.Vcy + "\t Creato pagamento da assegnare", this.nomeReport);
                    //}
                //}
                //else
                //{
                //    throw new Exception("Errore creazione pagamento bollettino tipo 123 (bianco); dati:" + bollettino.ToString() + ". Impossibile continuare, provare in un secondo momento");
                //}
                //#endregion
            }
            else
            {
                #region PAGAMENTO ESISTENTE!
                res.PaymentId = databasePaymentIds.First();
                //PagamentiUtilsUtility.scriviLog("Recuperato pagamento già presente con id: " + idpagamento, FileLog, PercorsoLog);

                //OrderManager mng = new OrderManager(dbConnectionStr);
                //controllo se il pagamento è già associato
                var databaseOrderId = _readModelInterface.GetOrderIdByPaymentId(res.PaymentId);
                
                //string IDOrdineAssociato = mng.FindOrdineFromPagamento(idpagamento);
                
                if (databaseOrderId.HasValue)
                {
                    #region Pagamento associato ad ordine
                    //PagamentiUtilsUtility.scriviLog("   pagamento assegnato ad ordine: " + IDOrdineAssociato, FileLog, PercorsoLog);
                    if (res.Communication.CommunicationExists)
                    {
                        res.ExplodedOrderIds = _readModelInterface.GetOrdersByMultiorder(res.Communication.OrderIds);
                        if (!CheckOrderCorrespondence(res.ExplodedOrderIds, databaseOrderId.Value))
                        {
                            //var ord = string.Join(";", res.ExplodedOrderIds);
                            //PagamentiUtilsUtility.scriviLog("   comunicazione relativa ad ordine: " + ord + " differisce da ordine assegnato " + IDOrdineAssociato, FileLog, PercorsoLog);
                            res.Communication.DescriptionAnomaly = "Ordine segnalato diverso da ordine a cui il pagamento è assegnato (" + databaseOrderId + ")";
                        }

                        res.PerformUpdateCommunication = true;

                        ////aggiornamento comunicazione
                        //comu.UpdateIDPagamento(int.Parse(resComunicazioni.idComunicazione), idpagamento);
                        //if (anomaliaOrdini)
                        //{
                        //    comu.UpdateAnomalia(int.Parse(resComunicazioni.idComunicazione), "Ordine segnalato diverso da ordine a cui il pagamento è assegnato (" + IDOrdineAssociato + ")");
                        //}

                        //result = !anomaliaOrdini;
                    }


                    //Mi recupero l'importo dell'idpagamento trovato
                    //decimal importoDB = PagamentiUtilsUtility.GetImportoFromIdPagamento(connDB, idpagamento);
                    var databaseAmount = _readModelInterface.GetAmountByPaymentId(res.PaymentId);

                    var diffAmount = databaseAmount - Parameter.Amount;

                    if ((diffAmount > Convert.ToDecimal(ConfigurationManager.AppSettings["PaymentReconciliation.AmountTolerance"])) || (diffAmount < Convert.ToDecimal(ConfigurationManager.AppSettings["PaymentReconciliation.AmountTolerance"])))
                    {
                        res.PerformInsertPayment = !_readModelInterface.CheckExistsPayment(Parameter.GetPaymentType(), Parameter.CollectionDate, Parameter.Amount, Parameter.GetBulletinVCC(), Parameter.GetPostOffice(), Parameter.GetCro(), Parameter.GetBulletinRef(), Parameter.GetProgressiveFlow());
                        
                        ////Prima di inserire il pagamento, verifico che non sia la rielaborazione di un file di flusso già elaborato
                        //if (!PagamentiUtilsUtility.CheckPagamentoBptBianco(connDB, bollettino.DataContabile, bollettino.Importo, bollettino.Vcy, bollettino.UfficioPostale))
                        //    aggp = !string.IsNullOrEmpty(p.InserisciPagamentoBollettinoBianco(bollettino.UfficioPostale, bollettino.Vcy, bollettino.DataContabile, bollettino.Importo.ToString(), bollettino.DataBollettino, false));
                        //else
                        //    aggp = true;
                    }
                    else
                    {
                        //aggiorno la data conto
                        res.IsAdvancedOrder = _readModelInterface.IsAdvanceOrder(databaseOrderId.Value);

                        res.CheckPaymentDataFlow = 3;
                        
                        res.UpdateAmount = 2;

                        res.OrderExists = true;
                        
                        res.PerformUpdatePayment = true;



                        //var OrdineAnticipo = mng.IsOrdineAnticipo(IDOrdineAssociato);
                        //aggp = p.AggiornaPagamentoBollettinoBianco(idpagamento, bollettino.DataContabile, bollettino.Importo.ToString(), true, OrdineAnticipo, 3, 2);


                        ////Traccio la differenza di importo all'ordine appena aggiornato
                        //if (!decimal.Equals(diffImporto, 0))
                        //{
                        //    pagamentiModificati.AppendLine();
                        //    pagamentiModificati.AppendLine();
                        //    pagamentiModificati.Append("Bollettino bianco");
                        //    pagamentiModificati.AppendLine();
                        //    pagamentiModificati.AppendFormat("IdOrdine: {0}", IDOrdineAssociato);
                        //    pagamentiModificati.AppendLine();
                        //    pagamentiModificati.AppendFormat("IdPagamento: {0}", idpagamento);
                        //    pagamentiModificati.AppendLine();
                        //    pagamentiModificati.AppendFormat("Vcc: {0}", bollettino.Vcy);
                        //    pagamentiModificati.AppendLine();
                        //    pagamentiModificati.AppendFormat("Ufficio postale: {0}", bollettino.UfficioPostale);
                        //    pagamentiModificati.AppendLine();
                        //    pagamentiModificati.AppendFormat("Data bollettino: {0}", bollettino.DataBollettino);
                        //    pagamentiModificati.AppendLine();
                        //    pagamentiModificati.AppendFormat("DataConto: {0}", bollettino.DataContabile);
                        //    pagamentiModificati.AppendLine();
                        //    pagamentiModificati.AppendFormat("Vecchio importo: {0} €", Math.Round(importoDB, 2));
                        //    pagamentiModificati.AppendLine();
                        //    pagamentiModificati.AppendFormat("Nuovo importo: {0} €", Math.Round(bollettino.Importo, 2));
                        //    pagamentiModificati.AppendLine();
                        //    pagamentiModificati.AppendFormat("Differenza: {0} €", Math.Round(diffImporto, 2));
                        //}

                        //if (!aggp)
                        //{
                        //    throw new Exception("Errore durante aggiornamento dati del pagamento per bolletino 123 (bianco); dati: " + bollettino.ToString() + ". Impossibile continuare, riprovare in un secondo momento");
                        //}
                    }
                    //result = result && aggp;

                    #endregion
                }
                else
                {
                    res.PerformSetPaid = res.Communication.CommunicationExists;

                    res.ExplodedOrderIds = _readModelInterface.GetOrdersByMultiorder(res.Communication.OrderIds);

                    res.PerformUpdateCommunication = res.Communication.CommunicationExists;

                    res.IsAdvancedOrder = false;

                    res.CheckPaymentDataFlow = 2;

                    res.UpdateAmount = 2;

                    res.OrderExists = true;

                    res.PerformUpdatePayment = true;

                    //#region Pagamento non associato ad ordine
                    //PagamentiUtilsUtility.scriviLog("   il pagamento non è assegnato: IdPagamento=" + idpagamento + ", Vcy=" + bollettino.Vcy + ", UfficioPostale=" + bollettino.UfficioPostale + ", DataBollettino=" + bollettino.DataBollettino.ToShortDateString(), fileLog, percorsoLog);
                    ////il pagamento c'è ma non è assegnato
                    //if (resComunicazioni.esisteComunicazione)
                    //{
                    //    PagamentiUtilsUtility.scriviLog("   recuperata comunicazione " + resComunicazioni.idComunicazione + " procedo con il pagamento", fileLog, percorsoLog);

                    //    ordineTrovato = true;
                    //    bool pagOK = PagamentiUtilsUtility.ImpostaOrdiniPagati(idpagamento, resComunicazioni.listaIDOrdine, bollettino.Importo.ToString(), PagamentiUtilsUtility.TipoPagamento.BollettinoPostale, true, nome_file);
                    //    if (!pagOK)
                    //    {
                    //        ordineTrovato = false;  //serve a settare il flag MancaOrdine del pagamento
                    //        string ordlist = "";
                    //        foreach (string s in resComunicazioni.listaIDOrdine)
                    //        {
                    //            ordlist += s + ";";
                    //        }
                    //        PagamentiUtilsUtility.scriviLog("   errore durante impostazione del pagamento su ordini " + ordlist, fileLog, percorsoLog);
                    //        PagamentiUtilsUtility.ScriviLogReport("\t " + bollettino.DataBollettino + "\t \t " + bollettino.UfficioPostale + "\t " + bollettino.Vcy + "\t Trovato pagamento da assegnare", this.nomeReport);
                    //    }
                    //    //aggiornamento comunicazione
                    //    bool comOK = comu.AggiornaComunicazioni_DatiPagamento(resComunicazioni.idComunicazione, idpagamento, false, !pagOK);
                    //    if (!comOK)
                    //    {
                    //        //invio mail di anomalia
                    //        PagamentiUtilsUtility.InviaMailAnomalia("Errore evasione segnalazione cliente", "Errore durante evasione della segnalazione " + resComunicazioni.idComunicazione +
                    //            "\r\n effettuata con bollettino bianco in data " + DateTime.Now.ToString("dd-MM-yyyy hh:mm") +
                    //            "\r\n Esito imposta pagato: " + pagOK.ToString());
                    //    }
                    //    result = pagOK && comOK;
                    //}

                    ////aggiorno la data conto
                    //bool aggp = p.AggiornaPagamentoBollettinoBianco(idpagamento, bollettino.DataContabile, bollettino.Importo.ToString(), ordineTrovato, false, 2, 2);
                    //if (!aggp)
                    //{
                    //    PagamentiUtilsUtility.scriviLog("   errore durante aggiornamento dati del pagamento", fileLog, percorsoLog);

                    //    ////invio mail di anomalia
                    //    //Utility.InviaMailAnomalia("Errore aggiornamento pagamento", "Errore durante aggiornamento pagamento " + idpagamento +
                    //    //    "\r\n per bollettino bianco con data contabile " + bollettino.DataContabile.ToString("dd-MM-yyyy"));
                    //    throw new Exception("Errore durante aggiornamento dati del pagamento per bolletino 123 (bianco); dati: " + bollettino.ToString() + ". Impossibile continuare, riprovare in un secondo momento");
                    //}
                    //result = result && aggp;
                    //#endregion
                }
                #endregion
            }
            //PagamentiUtilsUtility.scriviLog("--------------------------------------------------------", fileLog, percorsoLog);

            //PagamentiModificati = pagamentiModificati.ToString();
            //return result;

            return res;


        }

        private CheckProcess_Result CheckProcessBollettinoPremarcatoMain()
        {
            var res = new CheckProcess_Result();

            res.EnableScrapCreationTechnorail = bool.Parse(ConfigurationManager.AppSettings["PaymentReconciliation.EnableScrapCreationTechnorailBollettino"]);

            var databasePaymentIds = new List<int>();

            if (Parameter.GetBulletinRef().Trim('0') == string.Empty) // RifBollettino = 0000000000000000
            {
                databasePaymentIds = _readModelInterface.GetTelematicPaymentIds(Parameter.GetProgressiveFlow(), Parameter.GetBulletinRef(), Parameter.PaymentDate, Parameter.GetPostOffice(), Parameter.Amount, Parameter.CollectionDate);

                if (!databasePaymentIds.Any())
                {
                    res.PerformInsertPayment = true;
                }
                else 
                {
                    res.PaymentId = databasePaymentIds.First();

                    res.ForceOk = true;
                }

            }
            else
            {

                databasePaymentIds = _readModelInterface.GetPaymentIdsByProgressive(Parameter.GetPaymentType(), Parameter.GetProgressiveFlow(), Parameter.GetBulletinRef(), Parameter.PaymentDate, Parameter.GetPostOffice(), Parameter.Amount);

                if (!databasePaymentIds.Any())
                {
                    CheckProcessBollettinoPremarcato(ref res);
                }
                else
                {
                    res.PaymentId = databasePaymentIds.First();

                    res.ForceOk = true;

                    res.Message.Add("Pre-marked bulletin already processed: DatiPagamento present for the same ProgressiveFlusso, RifBollettino, DataBollettino, Postoffice, AmountPaid.");
                }
            }

            return res;
        }

        private void CheckProcessBollettinoPremarcato(ref CheckProcess_Result res)
        {

            res.Communication = _readModelInterface.FindCommunication(Parameter.GetPaymentType(), Parameter.GetPostOffice(), Parameter.GetBulletinRef(), Parameter.PaymentDate, Parameter.Amount, Parameter.GetBulletinVCC(), null);

            //verifico innanzitutto se la segnalazione del pagamento è presente
            //ComunicazioniPagamento comu = new ComunicazioniPagamento(dbConnectionStr);
            //ResultComunicazioni resComunicazioni = comu.GetComunicazionePagamentoFromBollettinoPremarcato(bollettino.UfficioPostale, bollettino.RifBollettino, bollettino.DataBollettino);

            //verifico se è un bollettino pagato 2 volte o un pagamento inserito dallo staff
            //string[] idPagamentoByRifBollettino = db.FindPagamentoFromBollettinoPremarcatoByRifBollettino(bollettino.RifBollettino);
            var databasePaymentIds = _readModelInterface.GetPaymentIds(Parameter.GetPaymentType(), Parameter.PaymentDetails, Parameter.PaymentDate, Parameter.Amount, null, null, Parameter.GetBulletinVCC(), Parameter.GetPostOffice(), Parameter.PaymentDate, Parameter.GetBulletinRef(), null, Parameter.CollectionDate);

            if (!databasePaymentIds.Any())
            {
                //logElaborazione.AppendLine("Rif. bollettino non presente su dati pagamento");

                //dataconto
                //#region PAGAMENTO NON ESISTENTE! (Bollettino NON Riutilizzato)
                //in ogni caso inserisco il pagamento sulla tabella
                //string idPagamento = p.InserisciPagamentoBollettinoPremarcato(bollettino.UfficioPostale, bollettino.ProgressivoCaricamento, bollettino.DataContabile, bollettino.Importo.ToString(), bollettino.DataBollettino, bollettino.RifBollettino, bollettino.CheckRifBollettino, true);
                //if (string.IsNullOrEmpty(idPagamento))
                //{
                //    throw new Exception("Errore creazione pagamento bollettino tipo 896 (premarcato); dati:" + bollettino.ToString() + ". Impossibile continuare, provare in un secondo momento");
                //}

                res.PerformInsertPayment = true;

                res.PerformSetPaid = true;

                res.ExplodedOrderIds = _readModelInterface.GetOrdersByMultiorder(Parameter.GetOrders());

                res.PerformUpdateCommunication = res.Communication.CommunicationExists;

                // Se va in errore ImpostaPagato fa delle azioni in più ************


                //    List<string> ordini = new List<string>();
                //    ordini.Add(bollettino.IDOrdine);

                //    //imposto pagato l'ordine segnalato
                //    List<string> ordiniDaPagare = PagamentiUtilsUtility.EsplodiListaOrdini(ordini);
                //    bool pagatoOk = PagamentiUtilsUtility.ImpostaOrdiniPagati(idPagamento, ordiniDaPagare, bollettino.Importo.ToString(), PagamentiUtilsUtility.TipoPagamento.BollettinoPostale, true, nome_file);

                //    if (!pagatoOk)
                //    {
                //        logElaborazione.AppendLine(string.Format("Errore su imposta pagato [IdPagamento: {0}]", idPagamento));
                //        logElaborazione.AppendLine(string.Format("Ricerca pagamento presente per ordini [{0}]", string.Join(", ", ordiniDaPagare.ToArray())));

                //        string[] idPagamentoFromIDOrdine = db.FindPagamentoFromIdOrdine(ordiniDaPagare);

                //        if (idPagamentoFromIDOrdine.Length == 1)
                //        {
                //            var checkDataConto = PagamentiUtilsUtility.CheckDataConto(connDB, idPagamentoFromIDOrdine[0]);

                //            if (!checkDataConto)
                //            {
                //                Decimal importoFlusso = Convert.ToDecimal(bollettino.Importo.ToString().Replace(",", "."), CultureInfo.InvariantCulture);
                //                if (PagamentiUtilsUtility.CheckImporti(ordiniDaPagare, importoFlusso))
                //                {
                //                    logElaborazione.AppendLine(string.Format("Trovato pagamento senza data conto, aggiorno pagamento con dati bollettino [IdPagamento: {0}]", idPagamentoFromIDOrdine[0]));

                //                    var aggiornamentoRiuscito = p.AggiornaPagamentoBollettinoPremarcato(bollettino.UfficioPostale, idPagamentoFromIDOrdine[0], bollettino.DataContabile, bollettino.Importo.ToString(), true, false, idPagamento);
                //                    if (!aggiornamentoRiuscito)
                //                    {
                //                        throw new Exception("Impossibile evadere il pagamento id:" + idPagamentoFromIDOrdine[0] + " recuperato per il bollettino premarcato progressivo " + bollettino.ProgressivoCaricamento + " codice cliente " + bollettino.IDOrdine);
                //                    }

                //                    Exception err = null;
                //                    var pagamentoCancellato = p.CancellazionePagamento(idPagamento, out err);
                //                    if (pagamentoCancellato && err == null)
                //                    {
                //                        logElaborazione.AppendLine(string.Format("Cancello il pagamento appena inserito [IdPagamento: {0}]", idPagamento));

                //                        idPagamento = idPagamentoFromIDOrdine[0];
                //                        pagatoOk = true;
                //                    }
                //                }
                //            }
                //        }
                //    }

                ////se esiste la comunicazione la evado
                //if (resComunicazioni.esisteComunicazione)
                //{
                //    //flag su comunicazione
                //    if (pagatoOk)
                //    {
                //        comu.UpdateIDPagamento(int.Parse(resComunicazioni.idComunicazione), idPagamento);
                //    }
                //    //salvataggio anomalia
                //    result = true;
                //    if (!resComunicazioni.listaIDOrdine.Contains(bollettino.IDOrdine))
                //    {
                //        result = false;
                //        comu.UpdateAnomalia(int.Parse(resComunicazioni.idComunicazione), "Ordine segnalato diverso da ordine trovato su flusso (" + bollettino.IDOrdine.ToString() + ")");
                //    }
                //}
                //else if (!pagatoOk)
                //{
                //    PagamentiUtilsUtility.InviaMailAnomalia("Errore impostazione pagamento", "Errore durante impostazione pagamento per IdPagamento " + idPagamento +
                //           "\r\n effettuata con bollettino premarcato in data " + DateTime.Now.ToString("dd-MM-yyyy hh:mm") +
                //           "\r\n segnalazione non presente." +
                //           "\r\n Elenco ordini da pagare: " + string.Join(", ", ordiniDaPagare.ToArray()));

                //    PagamentiUtilsUtility.ScriviLogReport("\t " + bollettino.DataBollettino + "\t " + bollettino.RifBollettino + bollettino.CheckRifBollettino + "\t " + bollettino.UfficioPostale + "\t " + bollettino.Vcy + "\t Creato pagamento da assegnare", this.nomeReport);

                //}
                //result = result && pagatoOk;

                //    #endregion
            }
            else
            {
                //logElaborazione.AppendLine("Rif. bollettino gia' presenti in dati pagamento");

                #region Bollettino riutilizzato o segnalato

                //OrderManager mng = new OrderManager(dbConnectionStr);
                int? paymentIdWithoutProgressiveFlow = null;

                //verifico se è un pagamento inserito da un flusso poste
                foreach (var paymentId in databasePaymentIds)
                {
                    var progressiveFlow = _readModelInterface.FindProgressiveFlowByPaymentId(paymentId);
                    if (string.IsNullOrEmpty(progressiveFlow))
                    {
                        paymentIdWithoutProgressiveFlow = paymentId;
                        break;
                    }
                }

                if (paymentIdWithoutProgressiveFlow != null)
                {
                    //logElaborazione.AppendLine("Esiste almeno un pagamento con ProgressivoCaricamento da valorizzare");

                    //probabilmente è un pagamento inserito dalla intranet

                    res.PaymentId = paymentIdWithoutProgressiveFlow.Value;

                    res.OrderExists = false;

                    var associatedOrderId = _readModelInterface.GetOrderIdByPaymentId(res.PaymentId);

                    if (!associatedOrderId.HasValue)
                    {
                        //logElaborazione.AppendLine(string.Format("Nessun ordine o item associato al pagamento senza progressivo [IdPagamento: {0}]", idPagamentoPrimoSenzaProgressivo));


                        res.PerformUpdatePayment = true;

                        res.PerformSetPaid = res.Communication.CommunicationExists;

                        res.ExplodedOrderIds = _readModelInterface.GetOrdersByMultiorder(res.Communication.OrderIds);

                        res.PerformUpdateCommunication = res.Communication.CommunicationExists;

                        res.IsAdvancedOrder = false;

                        ////Non esiste ordine associato
                        //if (resComunicazioni.esisteComunicazione)
                        //{
                        //    //imposto pagato ordine della comunicazione
                        //    bool pagatoOK = PagamentiUtilsUtility.ImpostaOrdiniPagati(idPagamentoPrimoSenzaProgressivo, resComunicazioni.listaIDOrdine, bollettino.Importo.ToString(), PagamentiUtilsUtility.TipoPagamento.BollettinoPostale, true, nome_file);

                        //    comu.AggiornaComunicazioni_DatiPagamento(resComunicazioni.idComunicazione, idPagamentoPrimoSenzaProgressivo, false, !pagatoOK);

                        //    bool aggiornamentoRiuscito = p.AggiornaPagamentoBollettinoPremarcato(idPagamentoPrimoSenzaProgressivo, bollettino.DataContabile, bollettino.Importo, pagatoOK, false, bollettino.ProgressivoCaricamento, bollettino.UfficioPostale, bollettino.DataBollettino);
                        //    if (!aggiornamentoRiuscito)
                        //    {
                        //        throw new Exception("Impossibile evadere il pagamento id:" + idPagamentoPrimoSenzaProgressivo + " recuperato per il bollettino premarcato progressivo " + bollettino.ProgressivoCaricamento + " codice cliente " + bollettino.IDOrdine);
                        //    }
                        //}
                        //else
                        //{
                        //    //ho recuperato un pagamento creato dalla intranet che devo evadere
                        //    bool aggiornamentoRiuscito = p.AggiornaPagamentoBollettinoPremarcato(idPagamentoPrimoSenzaProgressivo, bollettino.DataContabile, bollettino.Importo, pagamentoAssegnato, false, bollettino.ProgressivoCaricamento, bollettino.UfficioPostale, bollettino.DataBollettino);
                        //    if (!aggiornamentoRiuscito)
                        //    {
                        //        throw new Exception("Impossibile evadere il pagamento id:" + idPagamentoPrimoSenzaProgressivo + " recuperato per il bollettino premarcato progressivo " + bollettino.ProgressivoCaricamento + " codice cliente " + bollettino.IDOrdine);
                        //    }

                        //    //invio la mail al cliente
                        //    DatiFatturazione df = new DatiFatturazione(dbConnectionStr);
                        //    DatiCliente dati = df.GetDatiCliente(bollettino.IDOrdine);
                        //    PagamentiUtilsUtility.InviaMailCliente(dati.Mail, bollettino, db);  // TODO
                        //}
                    }
                    else
                    {
                        // Esiste un ordine associato
                        res.OrderExists = true;

                        res.PerformUpdateCommunication = res.Communication.CommunicationExists;


                        //if (resComunicazioni.esisteComunicazione)
                        //{
                        //    //verifico se ho una anomalia dell'ordine
                        //    if (!resComunicazioni.listaIDOrdine.Contains(bollettino.IDOrdine))
                        //    {
                        //        anomaliaOrdine = true;
                        //    }
                        //    comu.AggiornaComunicazioni_DatiPagamento(resComunicazioni.idComunicazione, idPagamentoPrimoSenzaProgressivo, anomaliaOrdine, false);
                        //}

                        #region Progetto [PAG] - 15/05/2012
                        //logElaborazione.AppendLine(string.Format("Recuperato pagamento da evadere con idordine associato {0}", idOrdineAssociato));

                        //decimal importoDB = PagamentiUtilsUtility.GetImportoFromIdPagamento(connDB, idPagamentoPrimoSenzaProgressivo);
                        //decimal diffImporto = importoDB - bollettino.Importo;

                        var databaseAmount = _readModelInterface.GetAmountByPaymentId(res.PaymentId);

                        var diffAmount = databaseAmount - Parameter.Amount;

                        if ((diffAmount > Convert.ToDecimal(ConfigurationManager.AppSettings["PaymentReconciliation.AmountTolerance"])) || (diffAmount < Convert.ToDecimal(ConfigurationManager.AppSettings["PaymentReconciliation.AmountTolerance"])))
                        {
                            res.PerformInsertPayment = true;

                            //var idPagamento = p.InserisciPagamentoBollettinoPremarcato(bollettino.UfficioPostale, bollettino.ProgressivoCaricamento, bollettino.DataContabile, bollettino.Importo.ToString(), bollettino.DataBollettino, bollettino.RifBollettino, bollettino.CheckRifBollettino, true);
                            //if (string.IsNullOrEmpty(idPagamento))
                            //{
                            //    throw new Exception("Errore creazione pagamento bollettino tipo 896 (premarcato); dati:" + bollettino.ToString() + ". Impossibile continuare, provare in un secondo momento");
                            //}
                        }
                        else
                        {
                            res.IsAdvancedOrder = _readModelInterface.IsAdvanceOrder(associatedOrderId.Value);

                            res.PerformUpdatePayment = true;

                            //var ordineAnticipo = mng.IsOrdineAnticipo(idOrdineAssociato);
                            //var aggiornamentoRiuscito = p.AggiornaPagamentoBollettinoPremarcato(res.PaymentId, bollettino.DataContabile, bollettino.Importo, pagamentoAssegnato, ordineAnticipo, bollettino.ProgressivoCaricamento, bollettino.UfficioPostale, bollettino.DataBollettino);
                            //if (!aggiornamentoRiuscito)
                            //{
                            //    throw new Exception("Errore creazione pagamento bollettino tipo 896 (premarcato); dati:" + bollettino.ToString() + ". Impossibile continuare, provare in un secondo momento");
                            //}

                            ////Traccio la differenza di importo all'ordine appena aggiornato
                            //if (!decimal.Equals(diffImporto, 0))
                            //{
                            //    pagamentiModificati.AppendLine();
                            //    pagamentiModificati.AppendLine();
                            //    pagamentiModificati.Append("Bollettino premarcato");
                            //    pagamentiModificati.AppendLine();
                            //    pagamentiModificati.AppendFormat("IdOrdine: {0}", idOrdineAssociato);
                            //    pagamentiModificati.AppendLine();
                            //    pagamentiModificati.AppendFormat("IdPagamento: {0}", idPagamentoPrimoSenzaProgressivo);
                            //    pagamentiModificati.AppendLine();
                            //    pagamentiModificati.AppendFormat("DataConto: {0}", bollettino.DataContabile);
                            //    pagamentiModificati.AppendLine();
                            //    pagamentiModificati.AppendFormat("Vecchio importo: {0} €", Math.Round(importoDB, 2));
                            //    pagamentiModificati.AppendLine();
                            //    pagamentiModificati.AppendFormat("Nuovo importo: {0} €", Math.Round(bollettino.Importo, 2));
                            //    pagamentiModificati.AppendLine();
                            //    pagamentiModificati.AppendFormat("Differenza: {0} €", Math.Round(diffImporto, 2));
                            //}
                        }

                        #endregion
                    }
                }
                else
                {
                    //#region Bollettino pagato più volte da un cliente

                    //logElaborazione.AppendLine("Bollettino pagato più volte da un cliente");

                    res.PerformInsertPayment = true;

                    res.Message.Add("Creato pagamento da assegnare. Bollettino pagato più volte da un cliente.");

                    ////registro e mando mail al cliente
                    ////in ogni caso inserisco il pagamento sulla tabella
                    //string idPagamento = p.InserisciPagamentoBollettinoPremarcato(bollettino.UfficioPostale, bollettino.ProgressivoCaricamento, bollettino.DataContabile, bollettino.Importo.ToString(), bollettino.DataBollettino, bollettino.RifBollettino, bollettino.CheckRifBollettino, true);
                    //if (string.IsNullOrEmpty(idPagamento))
                    //{
                    //    throw new Exception("Errore creazione pagamento bollettino tipo 896 (premarcato); dati:" + bollettino.ToString() + ". Impossibile continuare, provare in un secondo momento");
                    //}

                    ////invio la mail al cliente
                    //DatiFatturazione df = new DatiFatturazione(dbConnectionStr);
                    //DatiCliente dati = df.GetDatiCliente(bollettino.IDOrdine);
                    //PagamentiUtilsUtility.InviaMailCliente(dati.Mail, bollettino, db);

                    //PagamentiUtilsUtility.ScriviLogReport("\t " + bollettino.DataBollettino + "\t " + bollettino.RifBollettino + bollettino.CheckRifBollettino + "\t " + bollettino.UfficioPostale + "\t " + bollettino.Vcy + "\t Creato pagamento da assegnare", this.nomeReport);

                    //#endregion
                }
                #endregion
            }

        }

        private CheckProcess_Result CheckProcessPostaGiro()
        {

            var res = new CheckProcess_Result();

            res.EnableScrapCreationTechnorail = bool.Parse(ConfigurationManager.AppSettings["PaymentReconciliation.EnableScrapCreationTechnorailPostaGiro"]);

            // TODO - Implementare la logica salta duplicati (SkipFlow)
            if (!_readModelInterface.CheckExistOrderForDuplicate(Parameter.GetOrders().FirstOrDefault(), Parameter.PaymentDate)) //  
            {
                res.Communication = _readModelInterface.FindCommunication(Parameter.GetPaymentType(), Parameter.GetPostOffice(), Parameter.GetBulletinRef(), Parameter.PaymentDate, Parameter.Amount, Parameter.GetBulletinVCC(), null);
                var paymentIdByProgressive = _readModelInterface.GetPaymentIdsByProgressive(Parameter.GetPaymentType(), Parameter.GetProgressiveFlow(), Parameter.GetBulletinRef(), Parameter.PaymentDate, Parameter.GetPostOffice(), Parameter.Amount);

                if (!paymentIdByProgressive.Any())
                {
                    var paymentIdsByClientCode = _readModelInterface.GetPaymentIds(Parameter.GetPaymentType(), Parameter.PaymentDetails, Parameter.PaymentDate, Parameter.Amount, null, null, null, null, Parameter.PaymentDate, Parameter.GetBulletinRef(), null, null);

                    if (!paymentIdsByClientCode.Any())
                    {
                        res.PerformInsertPayment = true;
                        res.PerformUpdateCommunication = res.Communication.CommunicationExists;
                        res.ExplodedOrderIds = _readModelInterface.GetOrdersByMultiorder(Parameter.GetOrders());
                        res.PerformSetPaid = true;
                    }
                    else
                    {
                        res.PaymentId = paymentIdsByClientCode.First();

                        string progressive = null;

                        foreach (var paymentCycleID in paymentIdsByClientCode)
                        {
                            progressive = _readModelInterface.FindProgressiveFlowByPaymentId(paymentCycleID);

                            if (string.IsNullOrEmpty(progressive)) 
                            {
                                res.PaymentId = paymentCycleID;
                                break;
                            }

                        }

                        if (!string.IsNullOrEmpty(progressive))
                        {
                            res.PerformInsertPayment = true;
                            res.Message.Add("Bill paid several times. Generate scrap records if required by configuration.");
                        }
                        else 
                        {
                            var associatedOrderID = _readModelInterface.GetOrderIdByPaymentId(res.PaymentId);

                            if (associatedOrderID.HasValue)
                            {
                                res.OrderExists = true;
                                res.IsAdvancedOrder = _readModelInterface.IsAdvanceOrder(associatedOrderID.Value);

                                if (res.Communication.CommunicationExists)
                                {
                                    res.Communication.AnomalyOrderMismatch = !res.Communication.OrderIds.Contains(Parameter.GetOrders().First());
                                    res.PerformUpdateCommunication = true;
                                }

                                var dbAmount = _readModelInterface.GetAmountByPaymentId(res.PaymentId);
                                var amountDifference = dbAmount - Parameter.Amount;

                                if ((amountDifference > Convert.ToDecimal(ConfigurationManager.AppSettings["PaymentReconciliation.AmountTolerance"])) || (amountDifference < Convert.ToDecimal(ConfigurationManager.AppSettings["PaymentReconciliation.AmountTolerance"])))
                                {
                                    //if (!PaymentUtilsUtility.CheckPreprintedBptPayment(connDB, bill.OrderID, bill.AccountingDate, bill.Amount, bill.LoadingProgressive, bill.PostOffice))
                                    if (_readModelInterface.CheckExistsPayment(Parameter.GetPaymentType(), Parameter.CollectionDate, Parameter.Amount, Parameter.GetBulletinVCC(), Parameter.GetPostOffice(), null, Parameter.GetBulletinRef(), Parameter.GetProgressiveFlow()))
                                    {
                                        //res.OrderExists = false;
                                        res.PerformInsertPayment = true;
                                    }
                                }
                                else
                                {
                                    res.PerformUpdatePayment = true;
                                    //ok = payments.UpdatePreprintedBillPayment(paymentCycleID, bill.AccountingDate, bill.Amount.ToString(), true, false, bill.LoadingProgressive);
                                }



                            }
                            else
                            {

                                res.PerformSetPaid = res.Communication.CommunicationExists;

                                res.ExplodedOrderIds = _readModelInterface.GetOrdersByMultiorder(res.Communication.OrderIds);

                                res.PerformUpdateCommunication = res.Communication.CommunicationExists;

                                res.PerformUpdatePayment = true;

                                res.IsAdvancedOrder = false;

                            }
                        }
                    }
                }
                else
                {
                    //Pagamento già registrato
                    //sono sicuro che il pagamento è ok poiché ha ProgressivoCaricamento valorizzato. Solo i flussi lo impostano.
                    //sto semplicemente rielaborando lo stesso pagamento.

                    res.PaymentId = paymentIdByProgressive.First();

                    res.Message.Add($"Item already processed, there is already a waste payment with Id {res.PaymentId}");

                }
            }
            else
            {
                var paymentsArray = new List<int>();

                if (!Parameter.GetProgressiveFlow().Equals("00000000"))
                    paymentsArray = _readModelInterface.GetPaymentIdsByProgressive(Parameter.GetPaymentType(), Parameter.GetProgressiveFlow(), Parameter.GetBulletinRef(), Parameter.PaymentDate, Parameter.GetPostOffice(), Parameter.Amount); //db.FindPaymentFromPostaGiroAndProgressive(bill.LoadingProgressive, bill.BillDate);

                if (!paymentsArray.Any())
                {
                    res.PerformInsertPayment = true;
                }
                else
                {
                    res.PaymentId = paymentsArray.First();

                    res.ForceOk = true;
                }
            }

            return res;
        }

        private CheckProcess_Result CheckProcessBonifico() 
        {
            var res = new CheckProcess_Result();

            res.EnableScrapCreationTechnorail = bool.Parse(ConfigurationManager.AppSettings["PaymentReconciliation.EnableScrapCreationTechnorailBonifico"]);

            var orderIdOnFlow = Parameter.GetOrders().FirstOrDefault();

            res.Communication = _readModelInterface.FindCommunication(Parameter.GetPaymentType(), Parameter.GetPostOffice(), Parameter.GetBulletinRef(), Parameter.PaymentDate, Parameter.Amount, Parameter.GetBulletinVCC(), Parameter.GetCro());

            var isOrderFlowValid = _readModelInterface.IsValidOrder(orderIdOnFlow);

            // Search for payment by CRO
            var paymentIds = _readModelInterface.GetPaymentIds(Parameter.GetPaymentType(), Parameter.PaymentDetails, Parameter.PaymentDate, Parameter.Amount, null, null, null, null, null, null, Parameter.GetCro(), Parameter.CollectionDate);

            res.PerformIntertLogPayment = false;
            var croDB = "";

            if (!paymentIds.Any() && !string.IsNullOrEmpty(orderIdOnFlow))
            {
                var paymentId = _readModelInterface.GetPaymentIdByOrderId(Parameter.GetPaymentType(), orderIdOnFlow);

                if (paymentId.HasValue)
                {
                    res.PaymentId = paymentId.Value;

                    var dbAmount = _readModelInterface.GetAmountByPaymentId(paymentId.Value);

                    var amountDifference = dbAmount - Parameter.Amount;

                    if ((amountDifference > Convert.ToDecimal(ConfigurationManager.AppSettings["PaymentReconciliation.AmountTolerance"])) || (amountDifference < Convert.ToDecimal(ConfigurationManager.AppSettings["PaymentReconciliation.AmountTolerance"])))
                    {
                        croDB = _readModelInterface.GetCroByPaymentId(res.PaymentId);
                        res.PerformIntertLogPayment = true;
                    }
                    else
                    {
                        res.PaymentId = default(int);
                    }
                }
            }

            // If the payment was found (by CRO and Accounting Date)
            if (paymentIds.Any())
            {
                res.PaymentId = paymentIds.First();

                var orderId = _readModelInterface.GetOrderIdByPaymentId(res.PaymentId);

                if (orderId.HasValue)
                {
                    res.IsAdvancedOrder = _readModelInterface.IsAdvanceOrder(orderId.Value);

                    var dbAmount = _readModelInterface.GetAmountByPaymentId(res.PaymentId);

                    var amountDifference = dbAmount - Parameter.Amount;

                    if ((amountDifference > Convert.ToDecimal(ConfigurationManager.AppSettings["PaymentReconciliation.AmountTolerance"])) || (amountDifference < Convert.ToDecimal(ConfigurationManager.AppSettings["PaymentReconciliation.AmountTolerance"])))
                    {
                        bool isPaymentExist = _readModelInterface.CheckExistsPayment(Parameter.GetPaymentType(), Parameter.CollectionDate, Parameter.Amount, Parameter.GetBulletinVCC(), Parameter.GetPostOffice(), Parameter.GetCro(), Parameter.GetBulletinRef(), Parameter.GetProgressiveFlow());

                        res.PerformInsertPayment = !isPaymentExist;

                        res.ForceOk = isPaymentExist;

                        //bool ok = isPaymentExist ? true : pag.InsertTransferPayment(cro, accountingDate, movementAmount, false);

                    }
                    else
                    {

                        res.PerformUpdatePayment = true;

                        //bool isHistoricalUpdate = croToUpdate ? pag.HistoricalizePaymentId(paymentId, "AutomaticTransferFiles") : false;
                        //bool ok = pag.UpdateTransferPayment(paymentId, accountingDate, movementAmount, true, isAdvanceOrder, cro);

                        //if (ok && !decimal.Equals(amountDifference, 0))
                        //{
                        //    LogAmountDifferences(orderId, paymentId, cro, accountingDate, amountDB, amountTrace, amountDifference);
                        //    UpdateTraceDB(orderId, paymentId, cro, accountingDate, movementAmount);
                        //}
                        //else if (!ok)
                        //{
                        //    throw new Exception($"Error while setting AccountingDate for payment {paymentId}. Unable to continue, try again later.");
                        //}
                    }
                }
                else
                {
                    //HandleClientCommunications(paymentId, orderIdOnFlow, cro, accountingDate, movementAmount);

                    if (res.Communication.CommunicationExists)
                    {
                        //HandleClientCommunications(paymentId, orderIdOnFlow, cro, accountingDate, movementAmount);
                    }
                    else
                    {
                        if (!string.IsNullOrEmpty(orderIdOnFlow))
                        {

                            if (isOrderFlowValid)
                            {
                                res.PerformUpdatePayment = true;

                                res.PerformSetPaid = true;

                                res.ExplodedOrderIds = _readModelInterface.GetOrdersByMultiorder(Parameter.GetOrders());
                            }
                            else
                            {
                                res.PerformUpdatePayment = true;

                                res.Message.Add("Order on invalid flow; payment updated as assigned");
                            }

                        }
                        else 
                        {
                            res.PerformUpdatePayment = true;

                            res.Message.Add("Order on flow not recovered; payment updated as assigned");
                        }
                    }
                }
            }
            else
            {
                if (res.Communication.CommunicationExists)
                {
                    //HandleClientCommunications(paymentId, orderIdOnFlow, cro, accountingDate, movementAmount);
                }
                else
                {
                    if (string.IsNullOrEmpty(orderIdOnFlow))
                    {

                        res.PerformInsertPayment = true;

                        //string insertedPaymentId = pag.InsertTransferPayment(cro, accountingDate, movementAmount, false);
                        //if (string.IsNullOrEmpty(insertedPaymentId))
                        //{
                        //    throw new Exception($"Error while creating payment for cro {cro}. Unable to continue, try again later.");
                        //}

                        //writeLog($"Order on flow not found. Created payment to be assigned with id: {insertedPaymentId}");
                        //Utility.LogReport($"{string.Format(log, orderIdOnFlow, cro, "Order on flow not found. Created payment to be assigned with id: {insertedPaymentId}")}", errorFileName);
                        //UpdateTraceDB(null, insertedPaymentId, cro, accountingDate, movementAmount);
                    }
                    else
                    {

                        if (isOrderFlowValid)
                        {
                            res.PerformInsertPayment = true;

                            res.PerformSetPaid = true;

                            res.ExplodedOrderIds = _readModelInterface.GetOrdersByMultiorder(Parameter.GetOrders());

                            //List<string> orderList = new List<string> { orderIdOnFlow };
                            //orderList = Utility.CheckBundleInOrderList(orderList);

                            //bool paid = Utility.SetPaidOrders(insertedPaymentId, orderList, movementAmount, Utility.PaymentType.BankTransfer, true, fileNameToProcess, true, ref logMessage);

                            //if (!paid)
                            //{
                            //    writeLog($"Failed SetPaid() method on order {orderIdOnFlow} - {logMessage}");
                            //    Utility.LogReport($"{string.Format(log, orderIdOnFlow, cro, "Failed SetPaid method on order flow")}\t{logMessage}", errorFileName);
                            //}
                            //else
                            //{
                            //    writeLog("Set paid order on flow");
                            //}
                        }
                        else
                        {

                            res.PerformInsertPayment = true;

                            res.Message.Add($"Order on flow not valid. Created payment to be assigned");

                        }
                    }
                }
            }

            return res;


        }






        private bool CheckOrderCorrespondence(List<int> ordersReported, int orderOnFlow)
        {

            var internalList = new List<string> {
                orderOnFlow.ToString()
            };
            var internalExploded = _readModelInterface.GetOrdersByMultiorder(internalList);

            foreach (int s in internalExploded)
            {
                bool iFound = false;
                foreach (int x in ordersReported)
                {
                    if (x.Equals(s))
                        iFound = true;
                }
                if (!iFound)
                    return false;
            }

            return true;

        }

        private CheckProcess_Result CheckProcessIngenico(DTO.CheckIngenico_Result checkIngenicoResult)
        {
            var res = new CheckProcess_Result();

            try
            {
                res.EnableScrapCreationTechnorail = bool.Parse(ConfigurationManager.AppSettings["PaymentReconciliation.EnableScrapCreationTechnorailIngenico"]);

                if (Parameter.GetOrders().Count > 1)
                    throw new Exception("Orders count > 1 not expected for Ingenico");

                var order = Parameter.GetOrders().First();
                var ingenicoPaymentId = Parameter.PaymentDetails;
                var merchantOrderId = Parameter.ProviderTransactionReference ?? string.Empty;
                var additionalReference = Parameter.GetAdditionalReference() ?? string.Empty;
                //var paymentReference = Parameter.GetPaymentReference();
                var customerId = Parameter.GerCustomerId();

                var effortId = string.Empty;
                if (ingenicoPaymentId.Length >= 6) 
                {
                    effortId = ingenicoPaymentId.Substring(ingenicoPaymentId.Length - 6, 1);

                    if (effortId == "1" && !customerId.HasValue)
                        throw new Exception($"CustomerId not present");
                }

                if (Parameter.Amount <= 0)
                {
                    if (checkIngenicoResult.IngenicoTransactionType == IngenicoTransactionType.Refund)
                    {
                        //Parameter.Amount = Math.Abs(Parameter.Amount);
                        res.PaymentId = _readModelInterface.GetPaymentIds(Parameter.GetPaymentType(), Parameter.PaymentDetails, Parameter.PaymentDate, Parameter.Amount, null, null, null, null, null, null, null, null).FirstOrDefault();
                        return res;
                    }
                    else
                        throw new Exception($"Amount less than zero: {Parameter.Amount}");
                }

                //res.CollectionDate = Parameter.CollectionDate;
                //res.Amount = Parameter.Amount;
                res.IngenicoPaymentType = checkIngenicoResult.IngenicoPaymentType;
                //res.IngenicoPaymentId = ingenicoPaymentId;
                //res.PaymentReference = Parameter.GetPaymentReference();

                //if (order.StartsWith("mo", StringComparison.OrdinalIgnoreCase))
                //    throw new Exception($"Multiorder not managed for ingenico payments, no account dates will be updated");

                if (merchantOrderId.StartsWith("mo", StringComparison.OrdinalIgnoreCase) || additionalReference.StartsWith("mo", StringComparison.OrdinalIgnoreCase))
                {
                    if (!string.IsNullOrWhiteSpace(merchantOrderId))
                        res.Message.Add($"Multiorder not managed for ingenico payments. MerchantOrderId is valued within a multiorder, no account dates will be inserted");

                    string multiOrderId = additionalReference.Substring(0, additionalReference.IndexOf('-'));
                    if (!multiOrderId.StartsWith("mo", StringComparison.OrdinalIgnoreCase))
                        res.Message.Add($"Multiorder not managed for ingenico payments. The multiorder in additionalReference does not contain 'MO', no account dates will be inserted");

                    var explodedOrderIds = _readModelInterface.GetOrdersByMultiorder(new List<string> { multiOrderId });

                    var updateErrors = new StringBuilder();
                    foreach (var _orderId in explodedOrderIds)
                    {
                        try
                        {
                            var paymentId = _readModelInterface.GetPayments(Parameter.PaymentType, string.Empty, Parameter.PaymentDate, 0, new List<int> { _orderId }, null, null).FirstOrDefault();
                            if (paymentId != null)
                            {
                                //res.PerformUpdatePayment = true;
                                var resUpdate = _modelInterface.UpdatePayment(Parameter.GetPaymentType(), paymentId.PaymentId, 0, Parameter.CollectionDate, false, false, null, null, null, true, res.CheckPaymentDataFlow, res.UpdateAmount, null, res.PaymentIdFromOrderId, null, null);
                                if (!resUpdate)
                                    throw new Exception($"UpdatePayment failed. PaimentId: {paymentId.PaymentId} - CollectionDate: {Parameter.CollectionDate}");
                                else 
                                {
                                    res.Message.Add($"Payment Account Date changed. Payment ID {paymentId.PaymentId} - CollectionDate: {Parameter.CollectionDate}");
                                    res.PaymentId = paymentId.PaymentId;
                                    res.ForceOk = true;
                                }
                            }
                            else
                            {
                                throw new Exception($"PaimentId not found for OrderId: {_orderId}");
                            }
                        }
                        catch (Exception ex)
                        {
                            updateErrors.AppendLine(ex.Message);
                        }
                    }

                    if (!string.IsNullOrWhiteSpace(updateErrors.ToString()))
                        throw new Exception(updateErrors.ToString());

                    //throw new Exception($"Multiorder not managed for ingenico payments, only the account dates are updated");
                }

                int orderId = 0;
                if (!int.TryParse(order, out orderId))
                    throw new Exception($"Invalid OrderId: {order}");

                ////Se l'ordine è un refund, lo aggiungo semplicemente come orfano. L'IngenicoPaymentId è lo stesso dell'ordine da cui è derivato il refund
                //if (checkIngenicoResult.IngenicoTransactionType == IngenicoTransactionType.Refund)
                //{
                //    //Verifico che non siano presenti più di un record in DatiPagamento con lo stesso IngenicoPaymentId
                //    //1 record è il pagamento(non il refund). 2 indica che probabilmente è già presente un refund
                //    if (_readModelInterface.IsExistingIngenicoPaymentRefund(ingenicoPaymentId))
                //        throw new Exception($"An orphan payment for a refunded order already exists. IngenicoPaymentId: {ingenicoPaymentId}, OrderId: {orderId}");
                //    else
                //    {
                //        res.PerformInsertPayment = true;
                //        throw new Exception($"Inserted an orphan payment on refunded order. PaymentId: {{0}}, OrderId: {orderId}, IngenicoPaymentId: {ingenicoPaymentId}, VerifyPayment: 0, VerifyPaymentTrace: 5.");
                //    }
                //}

                //verifico che l'ordine non sia stati riformulato, in tal caso aggiungo un log e sostituisco gli id
                var reformulated = _readModelInterface.GetReformulatedOrder(orderId);
                if (reformulated != null)
                {
                    res.Message.Add($"The orderId '{orderId}' has been reformulated with '{reformulated.ReformulatedOrderId} by {reformulated.InsertionOperator} on {reformulated.InsertDate:dd/MM/yyyy}'.");
                    orderId = reformulated.ReformulatedOrderId; //overwrite!
                    //res.Parameter.ExtraInfo["Orders"] = order.ToString();
                }

                res.ExplodedOrderIds = new List<int> { orderId };

                //Check idOrdineAruba esiste
                if (!_readModelInterface.IsExistingOrder(orderId))
                    throw new Exception($"OrderId '{orderId}' does not exist.");

                //Check CustomerId per verificare l'idanagrafica
                if (effortId == "1" && !_readModelInterface.ExistsOrderFromOrderAndAnagraphicId(orderId, customerId.Value))
                    throw new Exception($"CustomerId '{customerId}' is not matched with orders id provided.");


                //////////////////////////////////////////////
                // Ordine valido
                //////////////////////////////////////////////

                //Cerco il pagamento collegato all'ordine
                var paymentsFound = _readModelInterface.GetPayments(Parameter.PaymentType, string.Empty, Parameter.PaymentDate, 0, new List<int> { orderId }, null, null).ToList();
                if (paymentsFound.Count == 1)
                {
                    var payment = paymentsFound.First();

                    //verifico che il paymentId sia lo stesso e con lo stesso importo, altrimenti dovrò inserire un pagamento doppio orfano
                    var _DataPaymentId = payment.DataPaymentId;
                    var _PaymentId = payment.PaymentId;
                    var _OrderId = payment.OrderId;
                    var _IngenicoPaymentId = payment.IngenicoPaymentId;
                    var _IngenicoPaymentTypeId = payment.IngenicoPaymentTypeId;
                    var _PaymentType = payment.PaymentType;
                    var _AmountPaid = payment.AmountPaid;
                    var _CollectionDate = payment.CollectionDate; // ??

                    //decido l'operazione da fare impostando tipoRecordPagamento 
                    if (_readModelInterface.IsCanceledOrder(orderId))
                    {
                        var associatedOrderID = _readModelInterface.GetOrderIdByPaymentId(_PaymentId);

                        if (!associatedOrderID.HasValue || !_readModelInterface.IsRefundOrder(associatedOrderID.Value)) 
                        {
                            //Pagamento su ordine annullato, lo aggiungo orfano
                            //Step 1:  Inserimento del pagamento
                            res.PerformInsertPayment = true;
                            throw new Exception($"Inserted an orphan payment on deleted order. PaymentId: {_PaymentId}, OrderId: {orderId}, IngenicoPaymentId: {ingenicoPaymentId}, VerifyPayment: 0, VerifyPaymentTrace: 5.");
                        }
                        else
                        {
                            res.ForceExit = true;
                            res.ForceOk = true;
                        }
                    }

                    //check dati generici
                    if (!_DataPaymentId.HasValue || _PaymentId <= 0 || !_OrderId.HasValue || string.IsNullOrEmpty(_PaymentType))
                        throw new Exception($"Inconsistent data detected between DataPaymentId, PaymentId, OrderId, PaymentType, one of them is null. Correct them before process this record.");

                    //check idOrdineAruba_old
                    if (_OrderId.Value != orderId)
                        throw new Exception($"Inconsistent data detected Aruba OrderId: {orderId} is already present and differs from the one on the db: {_OrderId.Value}.");

                    //verifico se il pagamento preesistente e' stato fatto con ingenico e se ha lo stesso paymentid
                    int _PaymentTypeId = 0;
                    int.TryParse(_PaymentType, out _PaymentTypeId);
                    if (_PaymentTypeId == (int)DTO.PaymentType.Ingenico)
                    {
                        //check IngenicoPaymentId vuoto
                        if (string.IsNullOrEmpty(_IngenicoPaymentId))
                        {
                            throw new Exception($@"Inconsistent data detected, the IngenicoPaymentId present on the db is null even if the record is paid with ingenico, IngenicoPaymentId: {_IngenicoPaymentId}. 
Inserted an orphan payment. PaymentId: {{0}}, OrderId: {orderId}, IngenicoPaymentId: {ingenicoPaymentId}, VerificaPagamento: 0, VerificaPagamentoTracciato: 5.");
                        }

                        if (_IngenicoPaymentId == ingenicoPaymentId)
                        {
                            //Pagamento gia' presente con lo stesso paymentid,
                            //vado in aggiornamento del record pagamenti e faccio alcuni check

                            //check ImportoPagato_old
                            if (_AmountPaid.HasValue && _AmountPaid.Value != Parameter.Amount)
                            {
                                res.PerformInsertPayment = true;
                                throw new Exception($@"The amount '{Parameter.Amount}' for IngenicoPaymentId '{ingenicoPaymentId}' is already present and differs from the one on the db: {_AmountPaid}.
Inserted an orphan payment. PaymentId: {{0}}, OrderId: {orderId}, IngenicoPaymentId: {ingenicoPaymentId}, VerificaPagamento: 0, VerificaPagamentoTracciato: 5.");
                            }

                            //check non bloccante IDTipoPagamentoIngenico_old presente su db, deve essere lo stesso del paymentid o
                            var msgIngenicoPaymentType = "TipoPagamentoIngenico unchanged.";
                            if (_IngenicoPaymentTypeId.HasValue && _IngenicoPaymentTypeId.Value != (int)checkIngenicoResult.IngenicoPaymentType)
                            {
                                msgIngenicoPaymentType = $"The detail of the ingenic Payment Type present '{_IngenicoPaymentTypeId}' with the same IngenicoPaymentId is different from the ingenic payment type used: {checkIngenicoResult.IngenicoPaymentType}, it will be updated.";
                            }

                            if (!_CollectionDate.HasValue)
                            {
                                //Se è null allora aggiorno il pagamento con la nuova dataconto e lo segnalo
                                res.PerformUpdatePayment = true;
                                res.PaymentId = _PaymentId;
                                res.OrderExists = true;
                                //aggiorna la dataconto, importo (solo se nullo, c'è contollo prima) e imposto VerificaPagamento=1 e VerificaPagamentoTracciato=1
                                throw new Exception($"Updated payment already present with the same paymentid. Collection Date from NULL to {Parameter.CollectionDate:dd/MM/yyyy}, PaymentId: {_PaymentId}, OrderId: {orderId}, IngenicoPaymentId: {ingenicoPaymentId}, VerificaPagamento: 1, VerificaPagamentoTracciato: 1. {msgIngenicoPaymentType}");
                            }
                            else
                            {
                                ////Altrimenti non aggiorno, ma comunico nel log che c'è il problema ed aggiungo un pagamento orfano
                                //res.PerformInsertPayment = true;

                                res.PaymentId = _PaymentId;
                                res.ForceOk = true;
                                throw new Exception($@"CollectionDate already present! Collection Date: {_CollectionDate:dd/MM/yyyy}, new Collection Date: {Parameter.CollectionDate:dd/MM/yyyy}, PaymentId: {{0}}, OrderId: {orderId}, IngenicoPaymentId: {ingenicoPaymentId}, VerificaPagamento: 0, VerificaPagamentoTracciato: 5.");
                            }
                        }
                        else
                        {
                            //Pagamento ingenico duplicato, gia pagato con ingenico, lo aggiungo orfano
                            res.PerformInsertPayment = true;
                            throw new Exception($@"The IngenicoPaymentId '{Parameter.Amount}' for IngenicoPaymentId '{ingenicoPaymentId}' is already present and differs from the one on the db: '{_IngenicoPaymentId}'.
Inserted an orphan payment on an already ingenico paid order. PaymentId: {{0}}, OrderId: {orderId}, IngenicoPaymentId: {ingenicoPaymentId}, VerificaPagamento: 0, VerificaPagamentoTracciato: 5.");
                        }
                    }
                    else
                    {
                        //Pagamento ingenico duplicato, gia pagato con altro, lo aggiungo orfano
                        res.PerformInsertPayment = true;
                        throw new Exception($@"Inserted an orphan payment on an already paid order with another payment method. PaymentId: {{0}}, OrderId: {orderId}, IngenicoPaymentId: {ingenicoPaymentId}, VerificaPagamento: 0, VerificaPagamentoTracciato: 5.");
                    }
                }
                else if (paymentsFound.Count == 0)
                {

                    if (_readModelInterface.IsCanceledOrder(orderId))
                    {
                        res.PaymentId = _readModelInterface.GetPaymentIds(Parameter.GetPaymentType(), Parameter.PaymentDetails, Parameter.PaymentDate, Parameter.Amount, null, null, null, null, null, null, null, null).FirstOrDefault();

                        var associatedOrderID = _readModelInterface.GetOrderIdByPaymentId(res.PaymentId);

                        if (!associatedOrderID.HasValue || !_readModelInterface.IsRefundOrder(associatedOrderID.Value))
                        {
                            //Pagamento su ordine annullato, lo aggiungo orfano
                            //Step 1:  Inserimento del pagamento
                            res.PerformInsertPayment = true;
                            throw new Exception($"Inserted an orphan payment on deleted order. PaymentId: {res.PaymentId}, OrderId: {orderId}, IngenicoPaymentId: {ingenicoPaymentId}, VerifyPayment: 0, VerifyPaymentTrace: 5.");
                        }
                        else
                        {
                            res.ForceExit = true;
                            res.ForceOk = true;
                        }
                    }

                    const int idArticoloOrdineCloud = 1643;
                    const int cloudArticolItemId = 1644;

                    //non c'e' il pagamento, da inserire
                    var msg = "The order does not have an associated payment to insert.";
                    res.Message.Add(msg);

                    //Controllo importo  pagato e quello dell'ordine
                    var rc = _readModelInterface.GetCloudOrderData(orderId);
                    int cloudFoundItemId = rc.ItemsId;
                    bool cloudFoundClosingInvoiceFlag = rc.ClosingInvoiceFlag;
                    int cloudFoundArticleId = rc.OrderArticleId.Value;
                    int cloudFoundArticolItemId = rc.ArticleId.Value;
                    decimal cloudFoundTaxRatePercentage = rc.TaxRatePercentage;
                    decimal cloudFoundCost = rc.Cost.Value;

                    decimal includingVatAmount = cloudFoundCost * (100 + cloudFoundTaxRatePercentage) / 100;

                    if (includingVatAmount != Parameter.Amount)
                    {
                        if (Math.Abs(includingVatAmount - Parameter.Amount) < 1 && !cloudFoundClosingInvoiceFlag && cloudFoundArticleId == idArticoloOrdineCloud && cloudFoundArticolItemId == cloudArticolItemId)
                        {
                            //AggiornaCostoOrdine(orderId, cloudFoundItemId, importo, AliquotaIva);
                            res.PerformUpdateOrderCost = true;
                            res.CloudFoundTaxRatePercentage = cloudFoundTaxRatePercentage;
                            res.CloudFoundItemId = cloudFoundItemId;

                            res.Message.Add($@"The paid amount '{Parameter.Amount}' for cloud charging differs less than 1 eur '{includingVatAmount}' from the one of the order, also the order results not passed to accounting FlagFatturaChiusura: {cloudFoundClosingInvoiceFlag}. Cost of the order in items updated.");
                        }
                        else
                        {
                            //Pagamento ingenico con importo differente e maggiore di 1 euro
                            res.PerformInsertPayment = true;
                            throw new Exception($@"Inserted an orphan payment on an unpaid order, the amount '{Parameter.Amount}' differs more than 1 eur '{includingVatAmount}' from the one of the order or the order is passed to accounting FlagFatturaChiusura: {cloudFoundClosingInvoiceFlag}. PaymentId: {{0}}, OrderId: {orderId}, IngenicoPaymentId: {ingenicoPaymentId}, VerificaPagamento: 0, VerificaPagamentoTracciato: 5.");
                        }
                    }

                    // Pagamento non trovato
                    //Step 1:  Inserimento del pagamento
                    res.PerformInsertPayment = true;

                    //Step 2:  Imposta pagato
                    res.PerformSetPaid = true;
                    //if (!pagatoOK) // todo outside
                    //{
                    //    var msg = "Attenzione! Errore durante imposta pagato sull'ordine.";
                    //    PagamentiUtilsUtility.scriviLog("Errore durante impostazione del pagamento su ordine " + orderId, FilePathLog);
                    //    notificaRiga(Operazione.KO, logReportPrefix + msg);
                    //    continue;
                    //}
                    //else
                    //{
                    //    var msg = "OK! Impostato nuovo pagamento su ordine " + orderId + ". IdPagamento: " + idNuovoPagamentoInserito + ", DataConto: " + DataConto.Date.ToString("dd/MM/yyyy") + ", importo: " + importo + ", tipoPagamentoIngenico: " + tipoPagamentoIngenico.ToString() + ";  VerificaPagamento=0; VerificaPagamentoTracciato=5.";
                    //    PagamentiUtilsUtility.scriviLog(msg, FilePathLog);
                    //    notificaRiga(Operazione.ADD, logReportPrefix + msg);
                    //    ordiniNuoviPagati.Add(orderId);
                    //    continue;
                    //}
                }
                else
                {
                    //rowsPagamenti.Count > 1
                    //KO, e' impossibile avere due pagamenti associati ad un ordine, a meno che non ci sia un ordine e un item con idpagamenti differenti, 
                    //lascio il check per controllo nche se improbabile
                    var paymentsFoundJson = JsonConvert.SerializeObject(paymentsFound);
                    throw new Exception($@"Inconsistent data detected, the order is linked to two payments. [{paymentsFoundJson}]. Please correct before processing this record");
                }
            }
            catch (Exception ex)
            {
                // Rollback creazione pagamento con MancaOrdine=1
                if (res.PerformInsertPayment && !res.EnableScrapCreationTechnorail)
                {
                    res.PerformInsertPayment = false;
                    res.Message.Add("Pagamento di scarto non creato (config EnableScrapCreationTechnorailIngenico = false)");
                }

                res.Message.Add(ex.Message);
            }

            return res;
        }

        private decimal GetTotalAmountOrders(List<int> orderIds)
        {
            var totalAmount = 0m;
            var isCanceledOrder = false;
            var paymentId = (int?)null;
            decimal result;

            foreach (var orderId in orderIds)
            {
                isCanceledOrder = _readModelInterface.IsCanceledOrder(orderId);

                if (isCanceledOrder)
                {
                    var mainOrderId = _readModelInterface.GetMainOrderBySecondary(orderId);
                    if (mainOrderId.Equals(orderId))
                    {
                        throw new Exception("Main orderId is the same of input orderId");
                    }
                }
                else
                {
                    paymentId = _readModelInterface.GetPaymentIdByOrderId(Parameter.GetPaymentType(), orderId.ToString());

                    if (paymentId.HasValue)
                    {
                        throw new Exception("Payment Info found - Unexpected");
                    }
                    var partialAmount = this.EstimatingAmountService(orderId);
                    totalAmount += this.SubtractVAT(partialAmount, orderId);
                }
            }
            result = this.AddVAT(totalAmount, orderIds.First());
            return result;
        }

        private decimal EstimatingAmountService(int orderId)
        {
            var infoPayments = _readModelInterface.GetItemPaymentInfosByOrderid(orderId);
            var cost = default(decimal);

            foreach (var infoPayment in infoPayments)
            {
                cost += _readModelInterface.GetAmountService(infoPayment);
                cost = Math.Round(cost, 2);

                var articleCategory = _readModelInterface.GetArtcleCategoryIdByOrderId((int)infoPayment.OrderId);
                if (articleCategory == 20)
                {
                    break;
                }
            }

            return cost;
        }

        private decimal AddVAT(decimal noVatAmount, int orderId)
        {
            decimal iva = this.TryGetOrderVAT(orderId);
            return Math.Round(noVatAmount * iva, 2, MidpointRounding.AwayFromZero);
        }

        private decimal SubtractVAT(decimal noVatAmount, int orderId)
        {
            decimal iva = this.TryGetOrderVAT(orderId);
            return Math.Round(noVatAmount / iva, 2, MidpointRounding.AwayFromZero);
        }

        private decimal TryGetOrderVAT(int orderId)
        {
            //TODO CONFIGURATION Aggiungere La chiave in configurazione
            return _readModelInterface.GetVATRate(orderId) ?? Convert.ToDecimal(ConfigurationManager.AppSettings["PaymentReconciliation.VATPercentage_IT"]);
        }

        private decimal GetAmountOrder(ref List<int> explodedOrderIds, bool getAllBundleOrders)
        {
            var orderIds = _readModelInterface.GetBundleOrderIdsByOrderIds(ref explodedOrderIds, getAllBundleOrders);
            return GetTotalAmountOrders(orderIds);
        }

        //public static bool ImpostaOrdiniPagatiBundle(string idPagamento, List<string> listaOrdini, string importoDaFlusso, TipoPagamento tipoPagamento, bool sendAnomalia, string nome_file, bool flussoPostel)

        private bool SetPaidOrders(int paymentId, List<int> explodedOrderIds)
        {
            var success = false;
            var getAllBundleOrders = (Parameter.GetPaymentType() == DTO.PaymentType.CartaCredito || Parameter.GetPaymentType() == DTO.PaymentType.Bonifico);
            //var orderAmountCalculated = RecuperaImportoOrdiniBundle(listaOrdini, out OrdiniEsplosi);

            var orderAmountCalculated = GetAmountOrder(ref explodedOrderIds, getAllBundleOrders);

            //TODO CONFIGURATION Aggiungere La chiave in configurazione - amount tolerance
            //var amountApproximation = Convert.ToInt32(ConfigurationManager.AppSettings["scartoImporti"]);
            var amountApproximation = Convert.ToInt32(ConfigurationManager.AppSettings["PaymentReconciliation.AmountTolerance"]);
            if (Parameter.GetPaymentType() == DTO.PaymentType.BollettinoPostale) //**** verificare se corrisponde a flussoPostel
                //amountApproximation = Convert.ToInt32(ConfigurationManager.AppSettings["scartoImportiPostel"]);
                amountApproximation = Convert.ToInt32(ConfigurationManager.AppSettings["PaymentReconciliation.AmountTolerancePostel"]);

            if ((Parameter.Amount >= orderAmountCalculated - amountApproximation) && (Parameter.Amount <= orderAmountCalculated + amountApproximation))
            {
                //TODO CONFIGURATION Aggiungere La chiave in configurazione
                bool sendEmail = bool.Parse(ConfigurationManager.AppSettings["PaymentReconciliation.SendEmailPayment"]);

                success = _modelInterface.SetPaidOrders(Parameter.GetPaymentType(), paymentId, explodedOrderIds, sendEmail);

                //if ((amount <= orderAmountCalculated - scarto) && paymentType == "flussoPostel")
                //    InviaMailAnomaliaImporti(nome_file, listaOrdini, orderAmountCalculated.ToString(), importoDaFlusso, idPagamento, flussoPostel);
            }
            else
            {
                throw new WorkflowOperationException(MessageCodesPaymentReconciliation.ERR_SETPAID_FAILED.AddPar($"The amounts do not match. orderAmountCalculated: {orderAmountCalculated}, Parameter.Amount: {Parameter.Amount}, amountApproximation: {amountApproximation}"));
                //InviaMailAnomaliaImporti(nome_file, listaOrdini, orderAmountCalculated.ToString(), importoDaFlusso, idPagamento);
            }

            return success;
        }

        public override void Reverse()
        {
            //if (Result != null)
            //{
            // Dal.DeleteDummy(Result.DummyID)
            //}
        }
    }
}
