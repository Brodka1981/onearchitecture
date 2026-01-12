using System;

namespace Aruba.Business.DTO
{
    public class ResumeFiberActivationRequest
    {
        public int ServiceId { get; set; }
        public string Operator { get; set; }
        public bool IsCustomerRequest { get; set; }

        public DateTime? NewActivationAppointmentDate { get; set; }
        public ResumeFiberActivationRequestContactData NewContactData { get; set; }
        public string Note { get; set; }
    }

    public class ResumeFiberActivationRequestContactData
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string PhoneNumber { get; set; }
        public string PhoneCountryCode { get; set; }
    }
}