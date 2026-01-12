using Aruba.Business.DTO;
using Aruba.Business.DTO.Voucher;
using Aruba.Business.ReadModel;
using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text.RegularExpressions;
using DTO = Aruba.Business.DTO;

namespace Aruba.Workflow.Office365.Order
{
    public class OPSaveOrder : OperationBase<Office365Order, OrderResult, NullWorkflowOperationValidator<Office365Order>>
    {
        private static readonly Regex formatLikeRegex = new Regex(@"((?<=(?<!\{))(\{))([^{}]*)(\})", RegexOptions.Compiled);

        private const int FirstOrderSaleTypeId = 2;
        private const int RenewSaleTypeId = 4;
        private const int UpgradeSaleTypeId = 8;

        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public OPSaveOrder(Office365Order parameter) : base(parameter) { }

        public override void Run()
        {
            
            var isOrderRenew = Parameter.Office365Id.HasValue;
            var voucherDiscountUseId = new Nullable<Guid>();
            var voucherNamespace = "Aruba.Workflow.ArubaWF.Voucher";

            var custReadModelInterface = new CUST_ReadModelInterface(UserContext);
            var deliveryModelInterface = new DELIVERY_ModelInterface(UserContext);
            var deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);
            var voucherReadModelInterface = new VOUCHER_ReadModelInterface(UserContext);
            var voucherModelInterface = new VOUCHER_ModelInterface(UserContext);
            var technoCommModelInterface = new TECHNO_COMM_ModelInterface(UserContext);
            var technorailReadModel = new TECHNO_COMM_ReadModelInterface(UserContext);
            var technorailCustReadModel = new TECHNO_CUST_ReadModelInterface(UserContext);
            var comm_ReadModelInterface = new COMM_ReadModelInterface(UserContext);

            try
            {
                //Get DatiAnagrafici
                var customerPersonalData = custReadModelInterface.GetAnagraficaExtendedByIDAnagrafica(Parameter.CustomerId.Value);

                //Find sales area
                var salesAreaName = ConfigurationManager.AppSettings["Office365SalesAreaName"];
                var salesAreaId = technorailReadModel.GetSalesAreaIdByName(salesAreaName);

                //ProductFamilyCode
                var office365ProductFamilyCode = ConfigurationManager.AppSettings["Office365ProductFamily"].ToInt(5);

                //Office365 TableNameLink
                var office365tableNameLink = ConfigurationManager.AppSettings["Office365TableNameLink"];

                //Voucher TableNameLink & ProductID (technorail ArticleID)
                var vouchertableNameLink = "ArubaVoucher.Voucher";
                var voucherProductId = 3258;

                //VatRate
                var vatRate = Parameter.OrderVatRate / 100;

                //Start technorail transaction
                technoCommModelInterface.BeginTransaction();
                
                //Insert Order
                var orderInsertedResult = technoCommModelInterface.InsertOrder(new DTO.ArubaOrder()
                {
                    ArticleID = Parameter.OrderProductID,
                    CustomerID = Parameter.CustomerId.Value,
                    IpAddress = ClientIP,
                    OrderDate = DateTime.Now,
                    RivAna = 230
                });

                if (orderInsertedResult.ReturnValue <= 0)
                {
                    throw new WorkflowOperationException(MessageCodesOffice365.ERR_OFFICE365ORDER_INSERT_ORDER.AddPar(orderInsertedResult.DescErrore));
                }

                //Set the result
                Result = new OrderResult()
                {
                    OrderID = orderInsertedResult.ReturnValue,
                    Email = customerPersonalData.Anagrafica.Email,
                    CompleteName = GetCompleteName(customerPersonalData.Anagrafica)
                };

                var idCollegamento = new Nullable<int>();
                var totalAmount = 0.0m;
                var insertedItem = new List<int>();

                //Insert items and relative Office365 details
                if (Result.OrderID != 0)
                {
                    foreach (var article in Parameter.Articles)
                    {
                        //Find IdTipoVendita
                        var saleTypeId = GetSaleTypeId(isOrderRenew, article);

                        //Insert Detail for Office365
                        if (!isOrderRenew)
                        {
                            //Get loginId for detail table
                            int IDLogin;
                            Result.Login = ContextUserName;
                            if (!string.IsNullOrEmpty(ContextUserName))
                            {
                                var idLoginResult = technorailReadModel.GetIDLoginFromAnagrafica(ContextUserName);
                                if (idLoginResult.HasValue)
                                {
                                    IDLogin = idLoginResult.Value;
                                }
                                else
                                {
                                    throw new WorkflowOperationException(MessageCodesOffice365.ERR_OFFICE365ORDER_GET_LOGIN.AddPar(ContextUserName));
                                }
                            }
                            else
                            {
                                throw new WorkflowOperationException(MessageCodesOffice365.ERR_OFFICE365ORDER_GET_LOGIN.AddPar(ContextUserName));
                            }

                            Result.IdLogin = IDLogin;

                            deliveryModelInterface.BeginTransaction();

                            string userNameMicrosoft = CreateOrGetUsernameMicrosoft(IDLogin, ContextUserName);
                            string office365Username = null;
                            int? correlationServiceID = null;

                            var usernameAttribute = article.Attributes.FirstOrDefault(a => string.Equals(a.Key, "Office365Username", StringComparison.InvariantCultureIgnoreCase));
                            if (usernameAttribute != null)
                            {
                                office365Username = usernameAttribute.Value.Nullify();
                            }

                            var actionAttribute = article.Attributes.FirstOrDefault(a => string.Equals(a.Key, "Action", StringComparison.InvariantCultureIgnoreCase));
                            if (actionAttribute != null)
                            {
                                //ORDER-DOMAIN-LICENSE
                                var actionValue = actionAttribute.Value;
                                if (string.Equals(actionValue, "ORDER-DOMAIN-LICENSE", StringComparison.InvariantCultureIgnoreCase))
                                {
                                    var correlationServiceIDAttribute = article.Attributes.FirstOrDefault(a => string.Equals(a.Key, "ServiceID", StringComparison.InvariantCultureIgnoreCase));
                                    if (correlationServiceIDAttribute != null)
                                    {
                                        int correlationServiceIdInt;
                                        if (int.TryParse(correlationServiceIDAttribute.Value, out correlationServiceIdInt))
                                            correlationServiceID = correlationServiceIdInt;
                                    }
                                }
                            }

                            var office365Service = deliveryModelInterface.CreateOffice365Service(new CreateOffice365Service()
                            {
                                CompanyCode = UserContext.CompanyCode,
                                CustomerID = customerPersonalData.Anagrafica.IDAnagrafica,
                                ArticleID = article.ProductID,
                                PrimaryDomainName = null,
                                EmailAddress = customerPersonalData.Anagrafica.Email,
                                OrderID = Result.OrderID,
                                UserID = IDLogin,
                                Username = ContextUserName,
                                UserNameMicrosoft = userNameMicrosoft,
                                Quantity = article.Quantity,
                                Duration = article.Duration,
                                CustomerAdminUserName = office365Username,
                                CorrelationServiceID = correlationServiceID
                            });

                            if (office365Service != null && office365Service.ServiceID > 0)
                            {
                                idCollegamento = office365Service.ServiceID;
                                Result.ServiceID = office365Service.ServiceID;
                            }
                            else
                            {
                                throw new WorkflowOperationException(MessageCodesOffice365.ERR_OFFICE365ORDER_INSERT_OFFICE365_DETAIL);
                            }
                        }
                        else
                        {
                            idCollegamento = Parameter.Office365Id.Value;
                            Result.ServiceID = Parameter.Office365Id.Value;

                            //Get login
                            var service = deliveryReadModelInterface.GetOffice365ServiceByServiceID(Parameter.Office365Id.Value);
                            if (service != null && service.LoginID.HasValue)
                            {
                                var idLogin = service.LoginID;
                                var loginInfo = technorailCustReadModel.GetLoginByLoginId(idLogin.Value);
                                if(loginInfo != null)
                                {
                                    Result.Login = loginInfo.Login;
                                    Result.IdLogin = idLogin.Value;
                                }                                
                            }
                            
                        }

                        //Insert Item 
                        decimal totalPriceItem = OrderHelpers.GetItemPrice(article);
                        totalAmount += totalPriceItem;

                        if (totalPriceItem >= 0)
                        {
                            var itemId = InsertItem(technoCommModelInterface, customerPersonalData, salesAreaId, office365tableNameLink, idCollegamento, article, saleTypeId, totalPriceItem);
                            insertedItem.Add(itemId);
                            article.Attributes.Add(new AttributeInfo() { Key = "IDITEM", Value = itemId.ToString() });
                        }
                    }

                    // Voucher
                    if (!string.IsNullOrWhiteSpace(Parameter.VoucherCode))
                    {                        
                        var voucher_ReadModelInterface = new VOUCHER_ReadModelInterface(this.UserContext);
                        var voucherRequest = new DTO.Voucher.Order()
                        {
                            Code = Result.OrderID.ToString(),
                            CompanyCode = UserContext.CompanyCode,
                            SalesAreaCode = salesAreaId.ToString(),
                            Username = ContextUserName,
                            VoucherCode = Parameter.VoucherCode,
                            Items = new List<DTO.Voucher.Order.OrderItem>()
                        };

                        foreach (var article in Parameter.Articles)
                        {
                            voucherRequest.Items.Add(new DTO.Voucher.Order.OrderItem()
                            {
                                Amount = OrderHelpers.GetItemPrice(article),
                                Code = "I" + article.Attributes.Where(x => x.Key == "IDITEM").First().Value,
                                ArticleCode = article.ProductID.ToString(),
                                IsPromotionalArticle = false,
                                MetadataItems = null,
                                ProductFamilyCode = office365ProductFamilyCode.ToString(),
                                PurchaseTypeCode = GetSaleTypeId(isOrderRenew, article).ToString(),
                                VAT = vatRate
                            });
                        }
                        var voucherDiscount = voucher_ReadModelInterface.GetVoucherDiscount(voucherRequest);
                        var voucherUseId = GetVoucherUseId();
                        var postVoucherDiscountUsedRequest = new VoucherDiscountUsed()
                        {
                            Order = voucherRequest,
                            UseID = voucherUseId,
                            VoucherID = voucherDiscount.VoucherID,
                            VoucherVersion = voucherDiscount.VoucherVersion
                        };

                        var voucherArticle = new ArticleInfo()
                        {
                            ProductID = voucherProductId,
                            Duration = 0,
                            Quantity = 1,
                            IsRenew = false,
                        };
                        var itemId = InsertItem(technoCommModelInterface, customerPersonalData, salesAreaId, vouchertableNameLink, voucherDiscount.VoucherID, voucherArticle, FirstOrderSaleTypeId, -voucherDiscount.DiscountAmount);
                        insertedItem.Add(itemId);

                        var wfResult = ExecuteWorkflow(voucherNamespace, voucherNamespace + ".WFVoucher.WFCreateVoucherDiscountUsed", postVoucherDiscountUsedRequest, false);
                        voucherDiscountUseId = voucherUseId;

                        //Set Voucher details into the WF result
                        this.Result.VoucherDetails = new Business.ReadModel.VoucherUsedDetails()
                        {
                            TotalDiscountAmount = -voucherDiscount.DiscountAmount,
                            VoucherCode = Parameter.VoucherCode
                        };
                    }
                }

                if (insertedItem.Count == 0)
                {
                    throw new WorkflowOperationException(MessageCodesOffice365.ERR_OFFICE365ORDER_NO_ITEM_INSERTED);
                }

                Result.TotalAmount = totalAmount;

                // Add ServiceOrderToProcess
                var orderToProcess = new DTO.ServiceOrderToProcess();
                orderToProcess.OrderId = Result.OrderID;
                orderToProcess.ServiceId = Result.ServiceID.GetValueOrDefault();
                deliveryModelInterface.AddServiceOrdersToProcess(orderToProcess);

                technoCommModelInterface.CommitTransaction();
                deliveryModelInterface.CommitTransaction();
            }
            catch (Exception)
            {
                if (voucherDiscountUseId.HasValue)
                {
                    var deleteVoucherDiscountUsedRequest = new VoucherDiscountUsedDeletion { UseID = voucherDiscountUseId.Value };
                    ExecuteWorkflowAsync(voucherNamespace, voucherNamespace + ".WFVoucher.WFDeleteVoucherDiscountUsed", deleteVoucherDiscountUsedRequest);
                }

                technoCommModelInterface.RollbackTransaction();
                deliveryModelInterface.RollbackTransaction();
                throw;
            }
        }

        private static int GetSaleTypeId(bool isOrderRenew, ArticleInfo article)
        {
            int saleTypeId;
            if (article.IsRenew)
            {
                //Renew
                saleTypeId = RenewSaleTypeId;
            }
            else if (!article.IsRenew && isOrderRenew)
            {
                //Upgrade
                saleTypeId = UpgradeSaleTypeId;
            }
            else
            {
                //First order
                saleTypeId = FirstOrderSaleTypeId;
            }

            return saleTypeId;
        }

        private Guid GetVoucherUseId()
        {
            var result = new Guid();
            if (ParentWorkflow != null && ParentWorkflow.Message != null && !string.IsNullOrWhiteSpace(ParentWorkflow.Message.RequestID))
                Guid.TryParse(ParentWorkflow.Message.RequestID, out result);
            return result;
        }        

        private int InsertItem(TECHNO_COMM_ModelInterface technoCommModelInterface, AnagraficaExtended customerPersonalData, int salesAreaId, string office365tableNameLink, int? idCollegamento, ArticleInfo article, int saleTypeId, decimal totalPriceItem)
        {
            var itemToInsert = new ArubaOrderItem()
            {
                OrderID = Result.OrderID,
                AnagFatID = Parameter.CustomerId,
                AnagraphicCode = customerPersonalData.Anagrafica.CodiceAnagrafico,
                ArticleID = article.ProductID,
                Duration = article.Duration,
                Quantity = article.Quantity,
                Renew = article.IsRenew ? 1 : 0,
                ArticleRenewFlag = null,                
                LinkID = idCollegamento,
                Price = totalPriceItem,                
                SaleAreaID = salesAreaId,
                TableNameLink = office365tableNameLink,
                DismissFlag = false,
                EvadedFlag = false,
                InvoiceClosedFlag = false,
                ModifyType = 0,
                SaleTypeID = saleTypeId,
                LooseCreditFlag = false
            };

            var itemInsertedresult = technoCommModelInterface.InsertItem(itemToInsert);
            var itemId = Convert.ToInt32(itemInsertedresult.ReturnValue);
            if (itemId <= 0)
            {
                throw new WorkflowOperationException(MessageCodesOffice365.ERR_OFFICE365ORDER_INSERT_ITEM);
            }

            return itemId;
        }

        private void GetSplittedDomain(dynamic provisioningParameters, ref string selectedUsername, ref string selectedSubdomain)
        {
            var Office365Username = provisioningParameters.Office365Username as string;
            if (Office365Username == null || !Office365Username.Contains("@"))
                throw new WorkflowOperationException(MessageCodesOffice365.ERR_OFFICE365ORDER_WRONG_OFFICE365_USERNAME.AddPar("Char @ not found"));

            selectedUsername = Office365Username.Split('@')[0].Trim();
            selectedSubdomain = Office365Username.Split('@')[1].Trim();

            if (string.IsNullOrEmpty(selectedUsername))
                throw new WorkflowOperationException(MessageCodesOffice365.VLD_OFFICE365ORDER_WRONG_OFFICE365_USERNAME.AddPar("selectedUsername is empty"));

            if (string.IsNullOrEmpty(selectedSubdomain))
                throw new WorkflowOperationException(MessageCodesOffice365.VLD_OFFICE365ORDER_WRONG_OFFICE365_USERNAME.AddPar("selectedSubdomain is empty"));
        }

        private string CreateMicrosoftPrimaryDomainName(int userid, string username, int sequenceNumber)
        {
            if (string.IsNullOrWhiteSpace(username))
            {
                throw new ArgumentNullException("username");
            }

            Regex rgx = new Regex("[^A-Za-z0-9]");
            var sanitizedUsername = rgx.Replace(username, "");
            var now = DateTime.Now;

            var office365DomainNameTemplate = ConfigurationManager.AppSettings["Office365DomainNameTemplate"];
            var customerDomain = TemplateExpression(office365DomainNameTemplate,
                new Dictionary<string, string>
                {
                    { "testtimestamp", "test" + now.ToString("yyMMddHHmm") },
                    { "timestamp", now.ToString("yyMMddHHmm") },
                    { "arubaloginid", userid.ToString() },
                    { "sanitizedUsername", sanitizedUsername },
                    { "sequenceNumber", sequenceNumber.ToString("000") },
                });

            return customerDomain;
        }

        private string CreateOrGetUsernameMicrosoft(int userID, string username)
        {
            var userNameMicrosoft = string.Empty;
            var deliveryModelInterface = new DELIVERY_ReadModelInterface(UserContext);
            var lastUserNameMicrosoft = string.Empty;
            var i = 0;

            while (true)
            {
                userNameMicrosoft = CreateMicrosoftPrimaryDomainName(userID, username, i++);

                var exist = deliveryModelInterface.GetOffice365ServicesByUsernameMicrosoft(userNameMicrosoft);
                if (!exist.Any()) break;

                if (i > 999) throw new ApplicationException("Can't assign reliable UsernameMicrosoft, sequenceNumber terminated");
                if (lastUserNameMicrosoft == userNameMicrosoft) throw new ApplicationException("Can't assign reliable UsernameMicrosoft, Office365DomainNameTemplate doesn't add differences on two consecutive usernames");

                lastUserNameMicrosoft = userNameMicrosoft;
            }

            return userNameMicrosoft;
        }

        private string TemplateExpression(string expr, IDictionary<string, string> formatArgs)
        {
            MatchEvaluator eval = delegate(Match m)
            {
                var key = m.Value.Replace("{", "").Replace("}", "");
                string value;
                return formatArgs.TryGetValue(key, out value) ? value : m.Value;
            };
            var result = formatLikeRegex.Replace(expr, eval).Replace("{{", "{").Replace("}}", "}");

            return result;
        }

        private string GetCompleteName(Business.ReadModel.Anagrafica anagrafica)
        {
            if (anagrafica.IDTipoUtenteAnagrafica == (int)Aruba.Business.DTO.Enums.SubjectLegalType.Company_Business ||
               anagrafica.IDTipoUtenteAnagrafica == (int)Aruba.Business.DTO.Enums.SubjectLegalType.IndividualBusiness)
            {
                return anagrafica.CognomeRs;
            }
            else
            {
                return string.Format("{0} {1}", anagrafica.Nome, anagrafica.CognomeRs);
            }
        }
        public override void Reverse()
        {

        }
    }
}