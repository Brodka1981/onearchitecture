using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;
using Aruba.Workflow.ArubaWF.WFNotification;
using Aruba.Business.DTO.Enums;
using System.Configuration;
using System.Globalization;

namespace Aruba.Workflow.ArubaWF.WFOrder
{
    public class OPOrderPaymentRemind : OperationBase<DTO.OrderPaymentRemind, List<ReadModel.OrderPaymentRemindResult>, NullWorkflowOperationValidator<DTO.OrderPaymentRemind>>
    {
        private COMM_ModelInterface _modelInterface;
        private COMM_ReadModelInterface _readModelInterface;

        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public OPOrderPaymentRemind(DTO.OrderPaymentRemind parameter) : base(parameter) { }

        public override void Run()
        {
            try
            {
                Result = new List<ReadModel.OrderPaymentRemindResult>();
                _readModelInterface = new COMM_ReadModelInterface(UserContext);
                _modelInterface = new COMM_ModelInterface(UserContext);



                var payments = _readModelInterface.GetOrderPaymentReminds(Parameter.BrandCode, Parameter.DayPeriod).GroupBy(o => o.CustomerCode);

                foreach (var item in payments)
                {
                    try
                    {
                        string orderSummary = String.Join(Environment.NewLine, item.Select(g => g.OrderID + " " + g.ProductCategoryCode + " " + g.Description));

                        if (item == null || item.Count() == 0)
                        {
                            throw new WorkflowOperationException(MessageCodesOrder.ERR_ORDER_PAYMENT_REMINDER_FAILED_NO_ITEMS);
                        }
                        
                        var mailResult = new ReadModel.OrderPaymentRemindResult
                        {
                            Success = false,
                            CustomerCode = item.First().CustomerCode
                        };

                        var notificationEvent = new DTO.PostNotificationEvent
                        {
                            DeliveryData = new[]
                            {
                                new DTO.PostDeliveryData
                                {
                                    ChannelID = (int) DeliveryChannel.Mail,
                                    Recipient = item.First().CustomerEmail,
                                    ID = Guid.NewGuid()
                                }
                            },

                            Username = ContextUserName,
                            CompanyCode = Parameter.CompanyCode,
                            BrandCode = Parameter.BrandCode,
                            LanguageID = new CUST_ReadModelInterface(UserContext).GetCustomerLanguageId(item.First().CustomerCode),
                            NotificationEventParameters = new List<DTO.PostNotificationEventParameter>()
                            {
                                new DTO.PostNotificationEventParameter() {Name = "OrderSummary", Value = orderSummary },
                                new DTO.PostNotificationEventParameter() {Name = "OrderDate", Value =  item.First().CreatedOnUtc.ToString()},
                                new DTO.PostNotificationEventParameter() {Name = "TotalPriceWithVAT", Value = Convert.ToString( item.Sum(i => i.TotalPriceWithVat), CultureInfo.InvariantCulture)},
                            },
                            NotificationTypeID = 17,// need to add appropriate record to DB
                        };



                        var mailSender = new OPSendNotificationEvent(notificationEvent);
                        try
                        {
                            mailSender.Run();
                        }
                        catch (WorkflowOperationException wex)
                        {
                            mailResult.ErrorMessage = wex.GetDescription();
                        }
                        catch (Exception e)
                        {
                            mailResult.ErrorMessage = e.ToString();
                        }

                        if (mailSender.Result != null && mailSender.Result.DeliveryData != null)
                        {
                            var mailSenderResults = mailSender.Result.DeliveryData.ToArray();
                            // we are sending one message at a time so it's ok to check only first element for success
                            mailResult.Success = mailSenderResults.Length > 0 && mailSenderResults[0].Success;
                        }

                        if (!mailResult.Success && String.IsNullOrWhiteSpace(mailResult.ErrorMessage))
                        {
                            mailResult.ErrorMessage = mailSender.GetErrorDescription();
                        }

                        Result.Add(mailResult);
                    }
                    catch (WorkflowOperationException e)
                    {
                        throw e;
                    }
                    catch (Exception e)
                    {
                        throw new WorkflowOperationException(MessageCodesOrder.ERR_ORDER_PAYMENT_REMINDER_FAILED)
                        {
                            SystemException = e
                        };
                    }
                }
            }
            catch (WorkflowOperationException wex)
            {
                throw wex;
            }
            catch (Exception e)
            {
                throw new WorkflowOperationException(MessageCodesOrder.ERR_ORDER_PAYMENT_REMINDER_FAILED)
                {
                    SystemException = e
                };
            }
        }

        public override void Reverse()
        {

        }
    }
}
