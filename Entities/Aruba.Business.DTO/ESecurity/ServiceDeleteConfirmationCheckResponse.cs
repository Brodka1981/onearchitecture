using System;

namespace Aruba.Business.DTO.ESecurity
{
    public class ServiceDeleteConfirmationCheckResponse : IEquatable<ServiceDeleteConfirmationCheckResponse>
    {
        public string Id { get; set; }
        public string Channel { get; set; }
        public DateTime ExpirationDate { get; set; }
        public string ServiceStatus { get; set; }
        public string UserType { get; set; }

        public bool Equals(ServiceDeleteConfirmationCheckResponse other)
        {
            return other != null && other.Id == Id && other.Channel == Channel && other.ExpirationDate == ExpirationDate && other.ServiceStatus == ServiceStatus && other.UserType == UserType;
        }

        public override string ToString()
        {
            return $"Id: {Id}; Channel: {Channel}; ExpirationDate: {ExpirationDate}; ServiceStatus: {ServiceStatus}; UserType: {UserType}";
        }
    }
}
