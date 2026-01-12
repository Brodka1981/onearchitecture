using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Aruba.Business.Billing.DTO;
using Aruba.Business.ReadModel;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;

namespace Aruba.Interfaces.ImportPaymentProvider.PayPal
{
    public class PayPalImportPaymentProvider : IImportPaymentProvider
    {

        public DecodedPaymentFile ReadFile(int PaymentFileID, byte[] content)
        {
            /*
             * Note:
             * - check row header exists: file starts with a date
             * - this provider can have only one PaymentOrder in PaymentOrders list
             * - OrderCode match transactionID on "OrderCode-Company_ID"
             * - all rows are treated as "completed"
             */

            COMM_ReadModelInterface readModel = new COMM_ReadModelInterface(null);
            var paymentFile = readModel.GetPaymentFiles(null, null, null, null, null, PaymentFileID).PaymentFileInfoList.FirstOrDefault();

            if (paymentFile == null)
            {
                throw new WorkflowOperationException(
                    MessageCodesImportPayment.ERR_IMPORTPAYMENT_FILEREQUIRED_ERROR);
            }
            if (content.Length == 0)
            {
                throw new WorkflowOperationException(
                    MessageCodesImportPayment.ERR_IMPORTPAYMENT_CONTENTEMPTY_ERROR);
            }

            string companyCode = paymentFile.CompanyCode;

            var companyPaymentType = readModel.GetCompanyPaymentType(companyCode, true, Consts.PaymentTypeCodes.PayPal).FirstOrDefault();
            if (companyPaymentType == null)
            {
                throw new WorkflowOperationException(
                    MessageCodesImportPayment.ERR_IMPORTPAYMENT_COMPANYPAYMENTTYPE_NOT_EXIST);
            }   

            var res = new DecodedPaymentFile();
            res.Success = false;
            res.PaymentInfo = new List<PaymentInfo>();
            res.PaymentStatistics = new List<PaymentStatistics>();

            using (var sr = new StreamReader(new MemoryStream(content)))
            {
                int row = 0;

                while (sr.Peek() >= 0)
                {
                    string line = sr.ReadLine();
                    row++;
                    
                    string[] pars = line.Split('\t');

                    //check file format
                    if (pars.Count() != Enum.GetNames(typeof(PayPalColumns)).Length)
                    {
                        throw new WorkflowOperationException(
                            MessageCodesImportPayment.ERR_IMPORTPAYMENT_INVALIDFORMAT_ERROR);
                    }
                    //detect line header
                    if (row == 1)
                    {
                        DateTime dtTest;
                        bool hasHeader = !DateTime.TryParse(GetField(pars, (int)PayPalColumns.Data), out dtTest);

                        if (hasHeader)
                        {
                            //skip first line
                            continue;
                        }
                    }

                    try
                    {
                        //TODO: add a consistency check on status code
                        //string state = GetField(pars, (int)PayPalColumns.Stato);
                        //if (!state.Equals("completato", StringComparison.InvariantCultureIgnoreCase))
                        //{
                        //    continue;
                        //}

                        var cultureAmount = System.Globalization.CultureInfo.CreateSpecificCulture("");
                        var nfi = new NumberFormatInfo();
                        nfi.NumberDecimalSeparator = ",";
                        nfi.NumberGroupSeparator = ".";
                        cultureAmount.NumberFormat = nfi;

                        DateTime paymentDate = DateTime.ParseExact(GetField(pars, (int)PayPalColumns.Data), "dd/MM/yyyy", CultureInfo.InvariantCulture);
                        TimeSpan paymentTime = TimeSpan.ParseExact(GetField(pars, (int)PayPalColumns.Ora), "hh\\:mm\\:ss", CultureInfo.InvariantCulture);
                        DateTime paymentDateTime = paymentDate + paymentTime;

                        //transactionID -> "orderCode-CompanyID"
                        string transactionID = GetField(pars, (int)PayPalColumns.Codice_transazione);
                        string paymentOrderCode = transactionID.Split('-').FirstOrDefault();
                        string currencyCode = GetField(pars, (int) PayPalColumns.Valuta);
                        decimal currencyAmount = decimal.Parse(GetField(pars, (int)PayPalColumns.Lordo), System.Globalization.NumberStyles.AllowDecimalPoint, cultureAmount);

                        string bankTransactionCode = GetField(pars, (int)PayPalColumns.Numero_fattura_commerciale);//TODO: vedere

                        PaymentInfo paymentInfo = new PaymentInfo();
                        paymentInfo.PaymentOrders = new List<PaymentOrder>();
                        paymentInfo.CompanyCode = paymentFile.CompanyCode;
                        paymentInfo.PaymentTypeCode = companyPaymentType.PaymentTypeCode;
                        paymentInfo.PaymentTypeSubCode = companyPaymentType.PaymentTypeSubCode;
                        paymentInfo.PaymentDate = paymentDateTime;
                        paymentInfo.CreditDate = paymentDateTime;
                        //paymentInfo.PaymentTypeID = (int)Aruba.Business.ReadModel.Enums.PaymentType.PayPal;
                        paymentInfo.TransactionID = transactionID;
                        //paymentInfo.AuthorizationCode = "";
                        paymentInfo.BankTransactionCode = bankTransactionCode;

                        paymentInfo.CurrencyCode = currencyCode;
                        paymentInfo.Amount = currencyAmount;

                        var orderList = readModel.GetOrders(null, null, null, null, paymentOrderCode, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null).OrderInfoList;
                        if (orderList != null)
                        {
                            if (orderList.Count() == 1)
                            {
                                var order = orderList.FirstOrDefault();
                                string orderCode = order.OrderCode;
                                string orderCurrencyCode = order.CurrencyCode;
                                paymentInfo.CustomerCode = order.CustomerCode;

                                if (!currencyCode.Equals(orderCurrencyCode, StringComparison.InvariantCultureIgnoreCase))
                                {
                                    throw new WorkflowOperationException(
                                        MessageCodesImportPayment.VLD_IMPORTPAYMENT_INVALID_DATA.AddPar(row));
                                }
                                if (!order.CompanyCode.Equals(paymentInfo.CompanyCode))
                                {
                                    throw new WorkflowOperationException(
                                        MessageCodesImportPayment.VLD_IMPORTPAYMENT_INVALID_DATA.AddPar(row));
                                }

                                //PaymentOrder
                                paymentInfo.PaymentOrders.Add(new PaymentOrder
                                {
                                    OrderCode = orderCode,
                                    Amount = currencyAmount,
                                    ActiveRebate = 0,
                                    PassiveRebate = 0
                                });
                            }
                            else if (orderList.Count() > 1)
                            {
                                throw new WorkflowOperationException(
                                    MessageCodesImportPayment.ERR_IMPORTPAYMENT_ORDERNOTUNIQUE_ERROR);
                            }
                        }
                        
                        res.PaymentInfo.Add(paymentInfo);

                        //update global statistics
                        PaymentStatistics paymentStatistics =
                            res.PaymentStatistics.SingleOrDefault(x => x.CurrencyCode == currencyCode);

                        if (paymentStatistics == null)
                        {
                            res.PaymentStatistics.Add(new PaymentStatistics
                            {
                                CurrencyCode = currencyCode,
                                TotalAmount = currencyAmount
                            });
                        }
                        else
                        {
                            paymentStatistics.TotalAmount += currencyAmount;
                        }
                    }
                    catch
                    {
                        throw new WorkflowOperationException(MessageCodesImportPayment.VLD_IMPORTPAYMENT_INVALID_DATA.AddPar(row));
                    }
                }
            }

            res.Success = true;
            return res;
        }

        private string GetField(string[] fields, int index)
        {
            return fields[index].Trim('"');
        }
    }
}