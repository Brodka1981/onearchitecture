using Aruba.Business.DTO;
using Aruba.Business.DTO.Enums;
using Aruba.Business.ReadModel;
using Aruba.Business.ReadModel.Enums;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using System;
using System.Collections.Generic;

namespace Aruba.Workflow.Office365.Schedulers
{
    public class OPSendExpiredReminder : OperationBase<SendExpiredReminderRequest, SendExpiredReminderResult, NullWorkflowOperationValidator<SendExpiredReminderRequest>>
    {
        private readonly DELIVERY_ReadModelInterface _deliveryReadModelInterface;
        private readonly TECHNO_SERV_ReadModelInterface _technoServReadModelInterface;
        private readonly TECHNO_CUST_ReadModelInterface _technoCustReadModelInterface;

        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return false; } }

        public OPSendExpiredReminder(SendExpiredReminderRequest parameter) : base(parameter)
        {
            _deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);
            _technoServReadModelInterface = new TECHNO_SERV_ReadModelInterface(UserContext);
            _technoCustReadModelInterface = new TECHNO_CUST_ReadModelInterface(UserContext);
        }

        public override void Run()
        {
            this.Result = new SendExpiredReminderResult();

            try
            {
                //retrive all suspended expired services
                var serviceStatusIds = new int[] { (int)ServiceStatuses.Suspended };
                var serviceStatusIdsString = string.Join(",", serviceStatusIds);

                foreach (var daysToExpiration in this.Parameter.DaysToExpiration)
                {
                    var startDate = DateTime.UtcNow.AddDays(daysToExpiration).Date;
                    var endDate = DateTime.UtcNow.AddDays(daysToExpiration + 1).Date.AddMilliseconds(-3);
                    var expiringServices = _deliveryReadModelInterface.GetOffice365ServiceByServiceStatusIDsByExpiresOnUtc(serviceStatusIdsString, startDate, endDate);
                    if (expiringServices != null)
                    {
                        this.Result.TotalCount += expiringServices.Count;
                        foreach (var service in expiringServices)
                        {
                            try
                            {
                                if (!service.LoginID.HasValue)
                                    throw new ApplicationException("Service LoginID is null, ID:" + service.ServiceID);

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
                                notificationEvent.NotificationTypeID = (int)NotificationType.Office365_Expired;

                                var offerDescription = Office365MailDataUtility.GetOfferDescription(service.ClassOfServiceId);

                                //Build Notification DTO
                                notificationEvent.NotificationEventParameters = new List<PostNotificationEventParameter>()
                                {
                                    new PostNotificationEventParameter() {Name = "DATASCADENZA", Value = service.ExpiresOnUtc.Value.Date.ToString("dd/MM/yyyy") },
                                    new PostNotificationEventParameter() {Name = "LINKRINNOVO", Value = string.Format("https://customerarea.aruba.it/#/office365/details/{0}", service.ServiceID) },
                                    new PostNotificationEventParameter() {Name = "NOMESERVIZIO", Value =  offerDescription }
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


                    }
                }
                if (this.Result.Errors.Count > 0)
                {
                    throw new ApplicationException(string.Format("{0} errors occurred out of {1} total services processed.", this.Result.Errors.Count, this.Result.TotalCount));
                }
            }
            catch (WorkflowOperationException)
            {
                throw;
            }
            catch (Exception e)
            {
                throw new WorkflowOperationException(MessageCodesOffice365.ERR_OFFICE365_REMIND_SUSPENSION, e);
            }
        }

        public override void Reverse()
        {
        }
    }
}
