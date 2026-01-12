using Aruba.Business.DTO;
using Aruba.MessageBrokerSystem.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;
using NTF = Aruba.WebApi.Client.Notifications;
using Aruba.Technorail.DAL;
using System.Configuration;
using Aruba.Business.DTO.Enums;
using Aruba.Business.ReadModel;
using System.IO;

namespace Aruba.Workflow.ArubaWF.DcServices.MyDatacenter
{
    public class OPMyDatacenterSendOrderEmail : OperationBase<DTO.MyDatacenterSendOrderEmailParameters, ReadModel.PostOrderMyDatacenterResult, NullWorkflowOperationValidator<DTO.MyDatacenterSendOrderEmailParameters>>
    {
        private decimal VatValuePrice(decimal price)
        {
            decimal vatValue = Parameter.OrderVatValue;

            decimal vatValuePrice = price * (1 + (vatValue) / 100);

            return Math.Round(vatValuePrice, 2);
        }

        private int GetActivationPriceArticle()
        {
            return Convert.ToInt32(ConfigurationManager.AppSettings["activation.price.article"]);
        }

        private string FormatPrice(decimal price)
        {
            return Math.Round(price, 2, MidpointRounding.AwayFromZero).ToString("F2");
        }

        private ReadModel.Anagrafica GetAnagraficaDetails(int customerId)
        {
            Interfaces.ReadModel.CUST_ReadModelInterface custReadModel = new Interfaces.ReadModel.CUST_ReadModelInterface(null);
            var customerData = custReadModel.GetAnagraficaByIDAnagrafica(customerId);

            return customerData;
        }
        private bool GenarateMail(string orderId, int customerId)
        {
            bool isMailOk = false;
            bool isRenewal = false;

            string login = "";
            string nomeCognomeOragioneSociale = "";
            try
            {

                //Get Customer Data           
                var customerData = GetAnagraficaDetails(customerId);

                if (!string.IsNullOrEmpty(ContextUserName))
                {
                    login = ContextUserName;
                }
                else
                {
                    throw new WorkflowOperationException(MessageCodesDcsOrder.ERR_DCSORDER_SAVEORDER_GET_LOGIN);
                }

                //Calculate articles costs
                decimal totalMonthlyPrice = 0;
                decimal totalActivationCost = 0;
                decimal costoMensile = 0;
                int duration = 1;
                decimal totalVoucherDiscount = 0;
                decimal totalOrderDiscount = 0;
                decimal totalConguaglio = 0;

                var ordersRenewed = new List<MyDatacenterStepResult>();

                bool hasAIFrameworkOS = false;

                foreach (var ordini in Parameter.Orders)
                {
                    if (ordini.IsRenewal == true)
                    {
                        isRenewal = ordini.IsRenewal; ordersRenewed.Add(ordini);
                    }

                    if (ordini.Duration.HasValue) { duration = (int)ordini.Duration; }
                    ;

                    if (ordini.TotalAmount.HasValue)
                    {
                        totalMonthlyPrice += (decimal)ordini.TotalAmount * duration;
                        costoMensile += (decimal)ordini.TotalAmount;
                    }

                    if (ordini.ConguaglioAmount.HasValue)
                    {
                        totalConguaglio += (decimal)ordini.ConguaglioAmount;
                    }

                    if (ordini.ActivationAmount.HasValue)
                    {
                        totalActivationCost += (decimal)ordini.ActivationAmount;
                    }

                    if (ordini.VoucherAmount.HasValue) { totalVoucherDiscount += (decimal)ordini.VoucherAmount; }
                    else if (ordini.VoucherDetails != null) { totalVoucherDiscount += ordini.VoucherDetails.TotalDiscountAmount; }


                    if (ordini.DiscountAmount.HasValue)
                    {
                        totalOrderDiscount += (decimal)ordini.DiscountAmount;
                    }

                    if (ordini.hasAIFrameworkOS)
                    {
                        hasAIFrameworkOS = true;
                    }
                }


                decimal totalWithoutVatPrice = totalMonthlyPrice + totalActivationCost - totalVoucherDiscount - totalOrderDiscount + totalConguaglio;
                decimal totalVatPrice = VatValuePrice(totalWithoutVatPrice);

                var recipients = new List<NTF.Recipient>
                {
                    new NTF.Recipient(customerData.Email, NTF.AddressTypes.Mail)
                };

                nomeCognomeOragioneSociale = customerData.CognomeRs;
                if (customerData.Nome != null)
                {
                    nomeCognomeOragioneSociale = customerData.Nome + " " + customerData.CognomeRs;
                }
                ;

                var parameters = new List<NTF.Parameter>{
                        //Master Template variables:
                        new NTF.Parameter("P:LOGIN", login),

                        new NTF.Parameter("LOGIN", login),
                        new NTF.Parameter("NOMECOGNOMEORAGIONESOCIALE", nomeCognomeOragioneSociale),
                        new NTF.Parameter("MULTIORDERID", orderId),
                        new NTF.Parameter("TOTALDISCOUNT_SECTION", totalOrderDiscount > 0 ? "TRUE" : "FALSE"),
                        new NTF.Parameter("TOTALDISCOUNT", FormatPrice(totalOrderDiscount)),
                        new NTF.Parameter("VOUCHERDISCOUNT_SECTION", totalVoucherDiscount > 0 ? "TRUE" : "FALSE"),
                        new NTF.Parameter("VOUCHERDISCOUNT", FormatPrice(totalVoucherDiscount)),
                        new NTF.Parameter("TOTALWITHOUTVAT", FormatPrice(totalWithoutVatPrice)),
                        new NTF.Parameter("TOTALWITHVAT", FormatPrice(totalVatPrice)),
                        new NTF.Parameter("PARTIALTOT", FormatPrice(totalMonthlyPrice)),
                };


                if (isRenewal)
                {

                    var isUpgradeOnly = Parameter.Orders.Count == 1 && Parameter.Orders.First().Duration == 0;

                    if (isUpgradeOnly)
                    {
                        var order = Parameter.Orders.FirstOrDefault();
                        var hlp = new MyDatacenterOrderHelper(null, null, null, null);
                        var adjstmentMonths = hlp.GetMissingMonthsToExpirationDate(order.ExpiringDate.Value);
                        var upgParameters = new List<NTF.Parameter>
                        {
                            //Master Template variables:
                            new NTF.Parameter("P:LOGIN", login),

                            new NTF.Parameter("LOGIN", login),
                            new NTF.Parameter("NOMECOGNOMEORAGIONESOCIALE", nomeCognomeOragioneSociale),
                            new NTF.Parameter("ORDERID", orderId),
                            new NTF.Parameter("SERVICENAME", order.ServiceName),
                            new NTF.Parameter("EXPIRATIONDATE", order.ExpiringDate.Value.ToString("dd/MM/yyyy")),
                            new NTF.Parameter("ADJUSTUPGDURATION", adjstmentMonths.ToString()),
                            new NTF.Parameter("ACTIVATIONUPGACC", FormatPrice(totalConguaglio+totalActivationCost)),
                            new NTF.Parameter("VOUCHERDISCOUNT_SECTION", totalVoucherDiscount > 0 ? "TRUE" : "FALSE"),
                            new NTF.Parameter("VOUCHERDISCOUNT", FormatPrice(totalVoucherDiscount)),
                            new NTF.Parameter("TOTALWITHOUTVAT", FormatPrice(totalWithoutVatPrice)),
                            new NTF.Parameter("TOTALWITHVAT", FormatPrice(totalVatPrice)),
                            new NTF.Parameter("CONGUAGLIO_SECTION", totalConguaglio > 0 ? "TRUE" : "FALSE"),

                        };

                        NTF.NotificationsCaller.SendNotification(
                            serviceType: NTF.ServiceTypes.DCSERVICE,
                            notificationType: NTF.NotificationTypes.ConfUpgradeOrdineMYDC,
                            recipients: recipients,
                            parameters: upgParameters,
                            languageIsoCode: customerData.CommLanguage
                        );
                    }
                    else
                    {
                        if (!string.IsNullOrEmpty(Parameter.BundleCode))
                        {
                            parameters.Add(new NTF.Parameter("BUNDLE_CODE", string.IsNullOrEmpty(Parameter.BundleCode) ? "" : Parameter.BundleCode.ToUpper()));
                            parameters.Add(new NTF.Parameter("BUNDLE_CUSTOMERNAME", string.IsNullOrEmpty(Parameter.BundleCustomerName) ? "" : Parameter.BundleCustomerName));
                        }
                        else
                        {
                            parameters.Add(new NTF.Parameter("PROGETTO_SECTION", Parameter.RenewProjectId.HasValue ? "TRUE" : "FALSE"));
                            parameters.Add(new NTF.Parameter("NOMEPROGETTO", Parameter.RenewProjectName));
                        }
                        parameters.Add(new NTF.Parameter("SERVIZINONRINNOVATIEXIST", Parameter.NotRenewedModules.Count > 0 ? 1 : 0));
                        parameters.Add(new NTF.Parameter("CONGUAGLIO_SECTION", totalConguaglio > 0 ? "TRUE" : "FALSE"));
                        parameters.Add(new NTF.Parameter("CONGUAGLIO", FormatPrice(totalConguaglio)));

                        if (Parameter.NotRenewedModules.Count > 0)
                        {

                            parameters.Add(
                             new NTF.Parameter("SERVIZINONRINNOVATI", Parameter.NotRenewedModules.Select(x => new
                             {
                                 SCADENZASERVIZIOINSCADENZA = x.ExpiringDate.Value.ToString("dd/MM/yyyy"),
                                 SERVIZIOINSCADENZA = x.ServiceArticleName
                             }).ToList()));
                        }
                        else
                        {
                            var emptyOrders = new List<MyDatacenterStepResult>();
                            emptyOrders.Add(new MyDatacenterStepResult()
                            {
                                ExpiringDate = null,
                                ModuleType = MyDatacenterModuleType.Server,

                            });

                            parameters.Add(
                             new NTF.Parameter("SERVIZINONRINNOVATI", emptyOrders.Select(x => new
                             {
                                 SCADENZASERVIZIOINSCADENZA = x.ExpiringDate,
                                 SERVIZIOINSCADENZA = Enum.GetName(typeof(MyDatacenterModuleType), x.ModuleType)
                             }).ToList()));
                        }

                        if (ordersRenewed.Count > 0)
                        {

                            parameters.Add(
                             new NTF.Parameter("SERVIZI", ordersRenewed.Select(x => new
                             {
                                 SERVIZIOACTIVATION = FormatPrice((decimal)x.ActivationAmount),
                                 SERVIZIOMONTHS = x.Duration,
                                 SERVIZIONAME = x.ServiceArticleName,
                                 SERVIZIOPARTIALTOT = FormatPrice((decimal)(x.TotalAmount * x.Duration))
                             }).ToList()));
                        }
                        else
                        {
                            var emptyOrders = new List<MyDatacenterStepResult>();
                            emptyOrders.Add(new MyDatacenterStepResult()
                            {
                                ActivationAmount = 0,
                                Duration = 0,
                                TotalAmount = 0,
                                ModuleType = MyDatacenterModuleType.Server,

                            });

                            parameters.Add(
                            new NTF.Parameter("SERVIZI", emptyOrders.Select(x => new
                            {
                                SERVIZIOACTIVATION = x.ActivationAmount,
                                SERVIZIOMONTHS = x.Duration,
                                SERVIZIONAME = Enum.GetName(typeof(MyDatacenterModuleType), x.ModuleType),
                                SERVIZIOPARTIALTOT = x.TotalAmount * x.Duration
                            }).ToList()));
                        }

                        NTF.NotificationsCaller.SendNotification(
                            serviceType: NTF.ServiceTypes.DCSERVICE,
                            notificationType: NTF.NotificationTypes.ConfRinnovoOrdineMYDC,
                            recipients: recipients,
                            parameters: parameters,
                            languageIsoCode: customerData.CommLanguage
                        );
                    }
                }
                else
                {

                    parameters.Add(new NTF.Parameter("ACTIVATION", FormatPrice(totalActivationCost)));
                    parameters.Add(new NTF.Parameter("TOTAL", FormatPrice(totalMonthlyPrice + totalActivationCost - totalOrderDiscount)));

                    //NEW FIELDS MCI - 2025-10-06
                    parameters.Add(new NTF.Parameter("BUNDLE_CODE", string.IsNullOrEmpty(Parameter.BundleCode) ? "" : Parameter.BundleCode.ToUpper()));
                    parameters.Add(new NTF.Parameter("BUNDLE_CUSTOMERNAME", string.IsNullOrEmpty(Parameter.BundleCustomerName) ? "" : Parameter.BundleCustomerName));

                    //GETTING Contract file:
                    string contractFilePath = ConfigurationManager.AppSettings["MYDC.EmailAttachments.SupplyContract"];
                    string contractLanguage = customerData.CommLanguage.ToLower();

                    //replacing language
                    string contractFilePathWithLanguage = contractFilePath.Replace("{lang}", contractLanguage);
                    bool attachmentFound = false;

                    if (!File.Exists(contractFilePathWithLanguage))
                    {
                        //rollback to italian default version:
                        contractLanguage = "it";
                        contractFilePathWithLanguage = contractFilePath.Replace("{lang}", contractLanguage);

                        //if still not existing, problem with files on network shared folder!
                        if (File.Exists(contractFilePathWithLanguage))
                        {
                            attachmentFound = true;
                        }
                    }
                    else
                    {
                        attachmentFound = true;
                    }

                    parameters.Add(new NTF.Parameter("AIFRAMEWORK_SECTION", hasAIFrameworkOS ? "TRUE" : "FALSE"));

                    //If attachment is found I send email with attachment, otherwise I send email without it:
                    if (attachmentFound)
                    {
                        byte[] contractFile = File.ReadAllBytes(contractFilePathWithLanguage);

                        NTF.NotificationsCaller.SendNotification(
                            serviceType: NTF.ServiceTypes.DCSERVICE,
                            notificationType: NTF.NotificationTypes.ConfPrimoOrdineMYDC,
                            recipients: recipients,
                            parameters: parameters,
                            languageIsoCode: customerData.CommLanguage,
                            attachments: new List<Guid>()
                            {
                            NTF.NotificationsCaller.UploadTempAttachment(contractFile, $"{contractLanguage}_Condizioni_FornituraDatacenterOnline.pdf")
                            }
                        );
                    }
                    else
                    {
                        //sending email anyway but without attachment, then throwing error because I need to inform attachments folder cannot be reached!
                        NTF.NotificationsCaller.SendNotification(
                            serviceType: NTF.ServiceTypes.DCSERVICE,
                            notificationType: NTF.NotificationTypes.ConfPrimoOrdineMYDC,
                            recipients: recipients,
                            parameters: parameters,
                            languageIsoCode: customerData.CommLanguage
                        );
                    }
                }

            }
            catch (WorkflowOperationException wex)
            {
                throw wex;
            }
            catch (Exception e)
            {
                throw new WorkflowOperationException(MessageCodesDcsOrder.ERR_DCSORDER_SEND_MAIL_FAILED, e);
            }

            return isMailOk;
        }
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public OPMyDatacenterSendOrderEmail(DTO.MyDatacenterSendOrderEmailParameters parameter) : base(parameter)
        {
        }

        public override void Run()
        {
            try
            {
                if (Parameter != null) 
                {
                    GenarateMail(Parameter.MultiOrderID, Parameter.CustomerID); 
                }
                
                
            }
            catch (WorkflowOperationException wex)
            {
                throw wex;
            }
            catch (Exception e)
            {
                throw new WorkflowOperationException(MessageCodesDcsOrder.ERR_DCSORDER_SEND_MAIL_FAILED, e);
            }
        }

        public override void Reverse()
        {
        }
    }
}
