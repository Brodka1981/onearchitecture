using Aruba.Business.ReadModel.Enums;
using System;
using System.Collections.Generic;

namespace Aruba.Business.ReadModel
{
    public class ProcessOffice365OrdersResult
    {
        public ProcessOffice365OrdersResult()
        {
            this.Results = new List<ProcessOffice365OrderResult>();
        }

        public List<ProcessOffice365OrderResult> Results { get; set; }
        public int TotalAlreadyProcessed { get; set; }
        public int TotalRecordsProcessed { get; set; }
        public int TotalSkipped { get; set; }
        public int TotalActivating { get; set; }
        public int TotalSucceeded { get; set; }
    }

    public class ProcessOffice365OrderResult
    {
        public ProcessOffice365OrderResult()
        {
            this.NotificationsToBeSent = new List<Office365Notification>();
        }

        // Keep key fields to top (for log purposes)
        public int ServiceId { get; set; }
        public int OrderId { get; set; }

        public Office365OrderProcessingStatus Status { get; set; }
        public string StatusName
        {
            get
            {
                return Status.ToString();
            }
        }

        public string ErrorMessage { get; set; }
        public int? ErrorCode { get; set; }
        public DateTime ServiceExpiresOnUtc { get; set; }
        public int RegistryCustomerId { get; set; }
        public int InitialServiceStatusId { get; set; }
        public string InitialServiceStatusName
        {
            get
            {
                return Enum.GetName(typeof(ServiceStatuses), InitialServiceStatusId);
            }
        }

        public int ResultingServiceStatusId { get; set; }
        public string ResultingServiceStatusName
        {
            get
            {
                return Enum.GetName(typeof(ServiceStatuses), ResultingServiceStatusId);
            }
        }

        public List<Office365Notification> NotificationsToBeSent { get; set; }
        public string Trace { get; set; }

        public override string ToString()
        {
            return string.Concat("ServiceId:",
                ServiceId,
                ", OrderId:",
                OrderId,
                ", Status:",
                Status,
                ", ErrorCode:",
                ErrorCode,
                ", ServiceExpiresOnUtc:",
                ServiceExpiresOnUtc,
                ", RegistryCustomerId:",
                RegistryCustomerId,
                ", InitialServiceStatusId:",
                InitialServiceStatusId,
                ", ResultingServiceStatusId:",
                ResultingServiceStatusId,
                ", Trace:",
                Trace);
        }
    }

    public class Office365Notification
    {
        public string Username { get; set; }
        public SecureString Password { get; set; }
        public NotificationType Type { get; set; }

        public enum NotificationType
        { 
            SERVICE_SUSPENDED,
            SERVICE_ACTIVATED,
            SERVICE_REACTIVATED,
            SERVICE_UPGRADED,
            SERVICE_DNS_CONFIGURATION,
            SERVICE_ACTIVATING_ERROR,
            ADMIN_ALERT,
            SERVICE_PASSWORD_AND_PERMISSIONS
        }

        public override string ToString()
        {
            return string.Concat("Username:", this.Username, ", Type:", this.Type);
        }
    }
}
