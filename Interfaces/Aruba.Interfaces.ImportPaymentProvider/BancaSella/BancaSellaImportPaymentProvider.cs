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
using System.Data;
using System.Configuration;


namespace Aruba.Interfaces.ImportPaymentProvider.BancaSella
{
    public class BancaSellaImportPaymentProvider : IImportPaymentProvider
    {

        public DecodedPaymentFile ReadFile(int PaymentFileID, byte[] content)
        {
            /*
             * Note:
             * - check row header exists: file starts with 'GESPAY'
             * - this provider can have only one PaymentOrder in PaymentOrders list
             * - OrderCode match transactionID on "OrderCode-Company_ID"
             * - accept only MOV + OK lines
             */

            var res = new DecodedPaymentFile();
            res.Success = false;

            try
            {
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

                string filename = paymentFile.Filename; 
                string companyCode = paymentFile.CompanyCode;

                var companyPaymentType = readModel.GetCompanyPaymentType(companyCode, true, Consts.PaymentTypeCodes.CreditCard).FirstOrDefault();
                if (companyPaymentType == null)
                {
                    throw new WorkflowOperationException(
                        MessageCodesImportPayment.ERR_IMPORTPAYMENT_COMPANYPAYMENTTYPE_NOT_EXIST);
                } 
                
                List<PaymentInfo> lstPaymentInfo = new List<PaymentInfo>();
                PaymentInfo objPayInfo;

                List<PaymentStatistics> lstPaymentStatistics = new List<PaymentStatistics>();
                PaymentStatistics objPaymentStatistics = null;

                DataTable dtCurrency = new DataTable();
                dtCurrency.Columns.Add("Currency",typeof(string));
                dtCurrency.Columns.Add("Amount",typeof(decimal));               
                DataRow dr = dtCurrency.NewRow();


                var file = filename; 
                var reader = ReadAsLines(content);
                var records = reader;
                string strStartsWith = ConfigurationManager.AppSettings["BancaSellaFileRowStartsWith"];

                if (!reader.First().StartsWith(strStartsWith))
                {
                    //with header --ignore first line
                    records = reader.Skip(1);
                }

                //loop through the records for validation  
                //only prelimnary validations have been done here
                //TBD further ones.

                foreach (var record in records)
                {

                    string[] str = record.Split('\t');

                    objPayInfo = new PaymentInfo();
                    objPayInfo.PaymentOrders = new List<PaymentOrder>();
                    objPayInfo.CompanyCode = companyCode;

                    // considering only those payments with esito OK and stato - MOV
                    if (str[(int)Enum_ColumnNames_BancaSella.Esito] == "OK" &&
                            str[(int)Enum_ColumnNames_BancaSella.Stato].Trim() == "MOV")
                    {
                         //objPayInfo.PaymentTypeID = 1; //credit card
                         objPayInfo.PaymentTypeCode = companyPaymentType.PaymentTypeCode;
                         objPayInfo.PaymentTypeSubCode = companyPaymentType.PaymentTypeSubCode;
                         objPayInfo.BankTransactionCode = str[(int)Enum_ColumnNames_BancaSella.IDBanca];
                         dr = dtCurrency.NewRow();
                        

                        object value = str[(int)Enum_ColumnNames_BancaSella.Divisa];
                        if (value == DBNull.Value)
                        {
                            throw new WorkflowOperationException(
                                        MessageCodesImportPayment.VLD_IMPORTPAYMENT_INVALID_DATA.AddPar("Currency", "Not available"));
                        }
                        else
                        {
                            objPayInfo.CurrencyCode = value.ToString();
                           
                            dr[0] = value.ToString();
                        }

                        value = str[(int)Enum_ColumnNames_BancaSella.ImpAut];
                        if (value == DBNull.Value)
                        {
                            throw new WorkflowOperationException(
                                       MessageCodesImportPayment.VLD_IMPORTPAYMENT_INVALID_DATA.AddPar("ImpAmt", "Not available"));
                        }
                        else
                        {
                            var cultureAmount = System.Globalization.CultureInfo.CreateSpecificCulture("");
                            var nfi = new NumberFormatInfo();
                            nfi.NumberDecimalSeparator = ",";
                            nfi.NumberGroupSeparator = ".";
                            cultureAmount.NumberFormat = nfi;

                            objPayInfo.Amount = decimal.Parse(value.ToString(), System.Globalization.NumberStyles.AllowDecimalPoint, cultureAmount);

                            objPayInfo.Amount = Convert.ToDecimal(value);
                            dr[1] = objPayInfo.Amount;
                        }

                        value = str[(int)Enum_ColumnNames_BancaSella.Data];
                        if (value == DBNull.Value)
                        {
                            throw new WorkflowOperationException(
                                        MessageCodesImportPayment.VLD_IMPORTPAYMENT_INVALID_DATA.AddPar("Data", "Not available"));
                        }
                        else
                        {
                            objPayInfo.PaymentDate = DateTime.ParseExact(value.ToString(), "yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture);//Convert.ToDateTime(value);
                            objPayInfo.CreditDate = objPayInfo.PaymentDate;
                        }


                        value = str[(int)Enum_ColumnNames_BancaSella.CodAut];
                        if (value == DBNull.Value)
                        {
                            throw new WorkflowOperationException(
                                        MessageCodesImportPayment.VLD_IMPORTPAYMENT_INVALID_DATA.AddPar("CodAut", "Not available"));
                        }
                        else
                        {
                            objPayInfo.AuthorizationCode = value.ToString();
                        }

                        value = str[(int)Enum_ColumnNames_BancaSella.ShopTRXId];
                        if (value == DBNull.Value)
                        {
                            throw new WorkflowOperationException(
                                       MessageCodesImportPayment.VLD_IMPORTPAYMENT_INVALID_DATA.AddPar("ShopTRXId", "Not available"));
                        }
                        else
                        {
                            objPayInfo.TransactionID = value.ToString();
                            PaymentOrder objPaymentOrder = new PaymentOrder();
                            if (value.ToString().IndexOf('-') > 0)
                            {
                                objPaymentOrder.OrderCode = value.ToString().Substring(0, value.ToString().IndexOf('-'));
                                objPaymentOrder.Amount = objPayInfo.Amount;
                                objPaymentOrder.ActiveRebate = 0;
                                objPaymentOrder.PassiveRebate = 0;
                                objPayInfo.PaymentOrders.Add(objPaymentOrder);
                            }                           
                        }
                        //If there are no errors then we populate the class PaymentInfo                    
                        lstPaymentInfo.Add(objPayInfo);
                        dtCurrency.Rows.Add(dr);
                      
                    }                   
                   
                }           
               
                //Done for unique currencies
                //If there are multiple currencies then this will capture all of them,
                //and sum them accordingly

                var groupedData = from b in dtCurrency.AsEnumerable()
                                  group b by b.Field<string>("Currency") into g
                                  select new
                                  {
                                      currency = g.Key,                                      
                                      totAmount   = g.Sum(x => x.Field<decimal>("Amount"))
                                  };
                
                foreach(var Curr in groupedData)
                {
                    objPaymentStatistics = new PaymentStatistics();
                    objPaymentStatistics.CurrencyCode = Curr.currency; 
                    objPaymentStatistics.TotalAmount = Curr.totAmount; 
                    lstPaymentStatistics.Add(objPaymentStatistics);                   

                }

                res.Success = true;
                res.PaymentInfo = lstPaymentInfo;
                res.PaymentStatistics = lstPaymentStatistics;
            }
            catch(Exception ex)
            {
                string s = ex.Message;
                throw new WorkflowOperationException(
                        MessageCodesImportPayment.ERR_IMPORTPAYMENT_GENERIC_ERROR);
            }

            return res;
        }



        static IEnumerable<string> ReadAsLines(byte[] content)
        {
            using (var reader = new StreamReader(new MemoryStream(content)))
                while (!reader.EndOfStream)
                    yield return reader.ReadLine();
        }
    }
}