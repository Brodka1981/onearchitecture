using Aruba.Business.DTO;
using Aruba.Business.DTO.Enums;
using Aruba.Business.ReadModel;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace Aruba.Workflow.Office365.Schedulers
{
    public class OPSendUnpaidOrderReminder : OperationBase<SendUnpaidOrderReminderRequest, SendUnpaidOrderReminderResult, NullWorkflowOperationValidator<SendUnpaidOrderReminderRequest>>
    {
        private readonly DELIVERY_ReadModelInterface _deliveryReadModelInterface;
        private readonly TECHNO_SERV_ReadModelInterface _technoServReadModelInterface;
        private readonly TECHNO_CUST_ReadModelInterface _technoCustReadModelInterface;
        private readonly COMM_ReadModelInterface _commReadModelInterface;

        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return false; } }

        public OPSendUnpaidOrderReminder(SendUnpaidOrderReminderRequest parameter) : base(parameter)
        {
            _deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);
            _commReadModelInterface = new COMM_ReadModelInterface(UserContext);
            _technoServReadModelInterface = new TECHNO_SERV_ReadModelInterface(UserContext);
            _technoCustReadModelInterface = new TECHNO_CUST_ReadModelInterface(UserContext);
        }

        public override void Run()
        {
            this.Result = new SendUnpaidOrderReminderResult();

            try
            {
                var catalogProducts = _commReadModelInterface.GetCatalogProductInfos("MSO365", UserContext.CompanyCode);

                var unpaidorders = _technoServReadModelInterface.Office365GetUnpaidOrdersReminder(this.Parameter.SendFrequencyDays, this.Parameter.StartDaysFromOrder, this.Parameter.EndDaysFromOrder);
                if (unpaidorders != null)
                {
                    this.Result.TotalCount = unpaidorders.Count;
                    foreach (var unpaidServiceOrder in unpaidorders)
                    {
                        try
                        {
                            var service = _deliveryReadModelInterface.GetOffice365ServiceByServiceID(unpaidServiceOrder.ServiceID);
                            if (service == null)
                                throw new ApplicationException("Service not found, ID:" + unpaidServiceOrder.ServiceID);

                            if (!service.LoginID.HasValue)
                                throw new ApplicationException("Service LoginID is null, ServiceID:" + unpaidServiceOrder.ServiceID);

                            var customer = _technoCustReadModelInterface.GetAnagraficaByLoginId(service.LoginID.Value);
                            if (customer == null)
                                throw new ApplicationException("Customer not found for LoginID:" + service.LoginID.Value);

                            var deliveryData = new List<PostDeliveryData>()
                            {
                                new PostDeliveryData
                                {
                                    ChannelID = 1,
                                    Recipient = customer.Email,
                                    ID = Guid.NewGuid()
                                }
                            };

                            var notificationEvent = new PostNotificationEvent();
                            notificationEvent.DeliveryData = deliveryData;
                            notificationEvent.CompanyCode = UserContext.CompanyCode;
                            notificationEvent.BrandCode = UserContext.CompanyCode;
                            notificationEvent.NotificationTypeID = (int)NotificationType.Unpaid_Order;

                            var itemsId = _technoServReadModelInterface.GetItemsIdByOrderId(unpaidServiceOrder.OrderID);
                            var orderAmount = 0.0M;
                            foreach (var itemId in itemsId)
                            {
                                if (itemId.HasValue)
                                    orderAmount += ServiceHelper.CalculateOrderTotalPrice(unpaidServiceOrder.OrderID, itemId.Value);
                            }

                            var orderSummary = GetOrderSummary(catalogProducts, service);

                            //Built Notification DTO
                            notificationEvent.NotificationEventParameters = new List<PostNotificationEventParameter>()
                            {
                                new PostNotificationEventParameter() {Name = "DATAORDINE", Value = unpaidServiceOrder.OrderDate.ToString("dd/MM/yyyy") },
                                new PostNotificationEventParameter() {Name = "IDMULTIORDINEORIDORDINE", Value = unpaidServiceOrder.OrderID.ToString() },
                                new PostNotificationEventParameter() {Name = "IMPORTO_TOTALE_CON_IVA", Value = orderAmount.ToString("F2") },
                                new PostNotificationEventParameter() {Name = "IT_RIEPILOGOSERVIZIACQUISTATI", Value = orderSummary },
                            };

                            notificationEvent.LanguageID = 1;
                            notificationEvent.Username = UserContext.UserName;
                            notificationEvent.UserID = customer.IDAnagrafica;
                            notificationEvent.ServiceID = service.ServiceID;

                            //execute workflow async to send email notification
                            ExecuteWorkflowAsync("Aruba.Workflow.ArubaWF", "Aruba.Workflow.ArubaWF.WFNotification.WFSendNotificationEvent", notificationEvent);
                            this.Result.SuccessCount++;
                        }
                        catch (Exception exx)
                        {
                            this.Result.Errors.Add(exx.ToString());
                        }
                    }

                    if (this.Result.Errors.Count > 0)
                    {
                        throw new ApplicationException(string.Format("{0} errors occurred out of {1} total services processed.", this.Result.Errors.Count, this.Result.TotalCount));
                    }
                }
            }
            catch (WorkflowOperationException)
            {
                throw;
            }
            catch (Exception e)
            {
                throw new WorkflowOperationException(MessageCodesOffice365.ERR_OFFICE365_REMIND_UNPAIDORDER, e);
            }
        }

        private static string GetOrderSummary(List<CatalogProductInfo> catalogProducts, GetOffice365ServiceByServiceIDResult service)
        {
            var description = catalogProducts.Where(c => string.Equals(c.ProductCode, service.ProductCode, StringComparison.OrdinalIgnoreCase)).FirstOrDefault();
            if (description == null)
                throw new ApplicationException("Unable to fine Catalog Product for ProductCode:" + service.ProductCode);

            var quantity = service.NumberOfSeats;
            var duration = service.Duration;

            string result;
            if (quantity > 1)
                result = string.Format("- {0} licenze {1}", quantity, description.ProductDisplayName);
            else
                result = string.Format("- {0} licenza {1}", quantity, description.ProductDisplayName);

            if (duration > 1)
                result += string.Format(" per {0} mesi", duration);
            else
                result += string.Format(" per {0} mese", duration);
            return result;
        }

        private decimal? GetOrderAmount(int orderId, int?[] itemsId)
        {
            decimal result;

            var serviceManager = new ServiceReferences.ServiceManager();
            using (var service = serviceManager.GetGestionePagamentiService())
            {
                var itemsString = string.Join(",", itemsId.Where(i => i.HasValue));
                var serviceResult = service.CalcalaImportoServizio(orderId.ToString(NumberFormatInfo.InvariantInfo), itemsString, string.Empty);
                if (!string.IsNullOrWhiteSpace(serviceResult.ErrorDescription))
                {
                    throw new ApplicationException(string.Format("Error in CalcalaImportoServizio{2}Description:{0}{2}Code{1}", serviceResult.ErrorDescription, serviceResult.ErrorNumber, Environment.NewLine));
                }

                var serviceValue = serviceResult.returnValue;
                if (!string.IsNullOrEmpty(serviceValue) && decimal.TryParse(serviceValue.Replace(',', '.'), NumberStyles.Currency, NumberFormatInfo.InvariantInfo, out result))
                {
                    return result;
                }
            }

            return null;
        }

        public override void Reverse()
        {
        }
    }
}
