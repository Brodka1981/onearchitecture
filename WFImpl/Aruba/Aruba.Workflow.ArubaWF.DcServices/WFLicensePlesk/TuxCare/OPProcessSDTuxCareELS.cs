using Aruba.Business.DTO;
using Aruba.Business.DTO.Enums;
using Aruba.Business.ReadModel;
using Aruba.Business.ReadModel.Enums;
using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Technorail.DAL;
using Aruba.Workflow.ArubaWF.DcServices.MyDatacenter;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;


namespace Aruba.Workflow.ArubaWF.DcServices
{
    public class OPProcessSDTuxCareELS : OperationBase<DTO.ProcessSDTuxCareELSParameter, ReadModel.ProcessSDTuxCareELSResponse, NullWorkflowOperationValidator<DTO.ProcessSDTuxCareELSParameter>>
    {
        private readonly COMM_ReadModelInterface _commReadModelInterface;
        private readonly TECHNO_COMM_ModelInterface _technoCommModelInterface;
        private readonly TECHNO_COMM_ReadModelInterface _technoCommReadModelInterface;
        private readonly TECHNO_SERV_ReadModelInterface _technoServReadModelInterface;

        private ArubaTechnorailDAL dalTechnorail = new ArubaTechnorailDAL();

        private readonly int ServerArticleId = 35;

        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public OPProcessSDTuxCareELS(DTO.ProcessSDTuxCareELSParameter parameter, COMM_ReadModelInterface commReadModelInterface, 
                                                                                 TECHNO_COMM_ModelInterface technoCommModelInterface,
                                                                                 TECHNO_COMM_ReadModelInterface technoCommReadModelInterface, 
                                                                                 TECHNO_SERV_ReadModelInterface technoServReadModelInterface) : base(parameter)
        {
            _commReadModelInterface = commReadModelInterface;
            _technoCommModelInterface = technoCommModelInterface;
            _technoCommReadModelInterface = technoCommReadModelInterface;
            _technoServReadModelInterface = technoServReadModelInterface;
        }

        public override void Reverse()
        {
            //throw new NotImplementedException();
        }

        public override void Run()
        {
            ProcessSDTuxCareELSResponse executionResult = new ProcessSDTuxCareELSResponse();

            var operations = dalTechnorail.ArubaTechnorailContext.USP_ServerDedicati_GetTuxCareOperations().ToList();

            foreach (var operation in operations)
            {
                string error = null;
                TuxCareOperationStatus statusCoda = TuxCareOperationStatus.Done;
                bool updateRow = true;

                try
                {
                    MyDatacenterOrderHelper orderHelper = new MyDatacenterOrderHelper(null, null, null, null);

                    if(operation.ServerSpianato || (!operation.ServerAttivo))
                    {
                        error = MessageCodesTuxCare.MSG_SERVER_INACTIVE.AddPar(operation.idServizio).Message;
                        continue;
                    }

                    switch ((TuxCareOperationType)operation.TipoOperazione)
                    {
                        case TuxCareOperationType.ADD:

                            if(operation.DataScadenza == null)
                            {
                                throw new WorkflowOperationException(MessageCodesTuxCare.MSG_SERVER_INACTIVE.AddPar(operation.idServizio));
                            }
                            
                            int durationLeft = orderHelper.GetMissingMonthsToExpirationDate(operation.DataScadenza ?? DateTime.Now);

                            decimal totalELSPrice = (operation.Prezzo ?? 0) * durationLeft;

                            if (totalELSPrice < 0) totalELSPrice = 0;

                            if (totalELSPrice > Parameter.ELSCostTreshold)
                            {
                                executionResult.Details.Add(new ProcessSDTuxCareELSDetail()
                                {
                                    idCoda = operation.IdCoda,
                                    ArticleID = operation.idArticolo,
                                    ServiceID = operation.idServizio,
                                    Error = MessageCodesTuxCare.MSG_COST_TOO_HIGH.Message
                                });
                                updateRow = false;
                                continue;
                            }

                            var orderStatus = _technoServReadModelInterface.GetTuxCareOrderStatus(operation.idServizio, operation.idArticolo, operation.DataInserimento);

                            int addedOrder = orderStatus.IdOrdine;
                            int payedOrder = orderStatus.pagato;
                            bool evadedOrder = orderStatus.evaso;

                            if (addedOrder == 0)
                            {
                                addedOrder = addOrder(operation.idArticolo, operation.Prezzo, operation.idServizio, durationLeft, operation.IDAnagrafica ?? 0, operation.CodiceAnagrafico);
                            }

                            if(payedOrder == 0)
                            {
                                payedOrder = payOrder(addedOrder);
                            }

                            if(!evadedOrder)
                            {
                                evadedOrder = evadeOrder(addedOrder, operation.idServizio, operation.DataScadenza ?? DateTime.Now);
                            }
                        break;
                        case TuxCareOperationType.DEL:
                            //temporaneamente rimossa operazione di rimozione licenza TuxCare
                            //deleteLicense(operation.idServizio, operation.idArticolo);
                        break;
                    }
                }
                catch (WorkflowOperationException wex)
                {
                    _technoCommModelInterface.RollbackTransaction();
                    error = wex.Message;
                    statusCoda = TuxCareOperationStatus.Error;
                }
                catch (Exception ex)
                {
                    _technoCommModelInterface.RollbackTransaction();
                    error = ex.ToString();
                    statusCoda = TuxCareOperationStatus.Error;
                }
                finally
                {
                    if(updateRow)
                    {
                        updateQueue(operation.IdCoda, error, statusCoda);
                        executionResult.Details.Add(new ProcessSDTuxCareELSDetail()
                        {
                            idCoda = operation.IdCoda,
                            ArticleID = operation.idArticolo,
                            ServiceID = operation.idServizio,
                            Error = error
                        });
                    }
                }
            }

            Result = executionResult;
        }

        private bool deleteLicense(int idServizio, int idArticolo)
        {
            int affectedRows = _technoServReadModelInterface.DeleteTuxCareLicense(idServizio, idArticolo);

            return affectedRows > 0;
        }

        private bool evadeOrder(int addedOrder, int idServizio, DateTime dataScadenza)
        {
            int affectedRows = dalTechnorail.ArubaTechnorailContext.USP_ServerDedicati_EvadiOrdineTuxCare(addedOrder, idServizio, dataScadenza);

            return affectedRows > 0;
        }

        private int payOrder(int addedOrder)
        {
            Payment_ModelInterface paymentModel = new Payment_ModelInterface(UserContext);

            ArubaPayment payment = new ArubaPayment()
            {
                OrderIds = addedOrder.ToListString(),
                PaymentType = ArubaPaymentTypes.Omaggio,
                SendMail = false,
                SetInvoicingClosedFlagForFreeDiscountArticles = false
            };

        var paymentResult = paymentModel.SetArubaPayment(payment, false);

            if (!string.IsNullOrWhiteSpace(paymentResult.DescErrore))
            {
                throw new WorkflowOperationException(MessageCodesTuxCare.ERR_OPERATION_PAYMENT_ERROR.AddPar(paymentResult.DescErrore));
            }

            return paymentResult.ReturnValue;
        }

        private bool updateQueue(int idCoda, string error, TuxCareOperationStatus statusCoda)
        {
            int affectedRows = _technoServReadModelInterface.UpdateTuxCareQueue(idCoda, error, (int)statusCoda);

            return affectedRows > 0;
        }

        private int addOrder(int idArticolo, decimal? prezzo, int idServizio, int duration, int idAnagrafica, int? CodiceAnagrafico)
        {
            _technoCommModelInterface.BeginTransaction();

            VatRateMOSSInternal vatRate;
            if (!string.IsNullOrEmpty(ConfigurationManager.AppSettings["UseVatMOSS"]) && ConfigurationManager.AppSettings["UseVatMOSS"] == "true")
            {
                vatRate = _commReadModelInterface.GetVatRateForCustomer(idAnagrafica.ToString());
            }
            else
            {
                vatRate = _commReadModelInterface.GetMOSSVatRateDefault();
            }

            var newOrder = new DTO.ArubaOrder()
            {
                ArticleID = ServerArticleId,
                CustomerID = idAnagrafica,
                PaymentType = ((int)ArubaPaymentTypes.Omaggio).ToString(),
                CurrencyID = null,
                IpAddress = (!string.IsNullOrEmpty(ClientIP)) ? ClientIP : "0.0.0.0",
                OrderDate = DateTime.Now,
                RivAna = 230,
                VatRateCode = vatRate.VatRateCode
            };

            var orderResult = _technoCommModelInterface.InsertOrder(newOrder);

            if (!string.IsNullOrWhiteSpace(orderResult.DescErrore) || orderResult.ReturnValue == 0)
            {
                throw new WorkflowOperationException(MessageCodesTuxCare.ERR_OPERATION_ORDER_ERROR.AddPar(orderResult.DescErrore ?? "InsertOrder returned ID 0 "));
            }

            var orderItem = new DTO.ArubaOrderItem()
            {
                OrderID = orderResult.ReturnValue,
                AnagFatID = idAnagrafica,
                ArticleID = idArticolo,
                Price = prezzo ?? (decimal)0,
                Duration = duration,
                LinkID = idServizio,
                TableNameLink = null,
                SaleAreaID = 6,
                Quantity = 1,
                Renew = 0,
                SaleTypeID = 1,
                EvadedFlag = false,
                DismissFlag = false,
                InvoiceClosedFlag = false,
                LooseCreditFlag = false,
                AnagraphicCode = CodiceAnagrafico,
                ConversionTypeId = 0,
                ModifyType = 0,
            };

            var itemResult = _technoCommModelInterface.InsertItem(orderItem);

            if (!string.IsNullOrWhiteSpace(itemResult.DescErrore) || itemResult.ReturnValue == 0)
            {
                throw new WorkflowOperationException(MessageCodesTuxCare.ERR_OPERATION_ORDER_ERROR.AddPar(orderResult.DescErrore ?? "InsertItem returned ID 0"));
            }

            var multiorderResult = _technoCommModelInterface.InsertMultiorder(orderResult.ReturnValue.ToListInt(), _technoCommReadModelInterface.GetNewIdMultiOrdine());

            if (string.IsNullOrWhiteSpace(multiorderResult))
            {
                throw new WorkflowOperationException(MessageCodesTuxCare.ERR_OPERATION_MULTIORDER_ERROR);
            }

            _technoCommModelInterface.CommitTransaction();

            return orderResult.ReturnValue;
        }
    }
}
