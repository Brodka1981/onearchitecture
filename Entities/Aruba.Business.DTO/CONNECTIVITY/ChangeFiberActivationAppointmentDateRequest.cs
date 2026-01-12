using System;

namespace Aruba.Business.DTO
{
    public class ChangeFiberActivationAppointmentDateRequest
    {
        public int ServiceId { get; set; }
        public DateTime? NewActivationAppointmentDate { get; set; }
        public string Operator { get; set; }
        public bool IsCustomerRequest { get; set; }

        public ChangeFiberActivationAppointmentDateRequestContactData NewContactData { get; set; }
    }

    public class ChangeFiberActivationAppointmentDateRequestContactData
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string PhoneNumber { get; set; }
        public string PhoneCountryCode { get; set; }
    }
}