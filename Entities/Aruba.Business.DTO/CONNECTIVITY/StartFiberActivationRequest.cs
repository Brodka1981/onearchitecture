using System;

namespace Aruba.Business.DTO
{
    public class StartFiberActivationRequest
    {
        public int ServiceId { get; set; }
        public int? MigrationId { get; set; }
        public string Operator { get; set; }
        public bool IsAutomaticRequest { get; set; }

        public StartFiberActivationRequestActivationData NewActivationData { get; set; }
        public StartFiberActivationRequestContactData NewContactData { get; set; }
    }

    public class StartFiberActivationRequestActivationData
    {
        public DateTime ActivationAppointmentDay { get; set; }
        public string ActivationBuildingId { get; set; }
        public string ActivationAddress { get; set; }
        public string ActivationAddressNumber { get; set; }


    }

    public class StartFiberActivationRequestContactData
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string PhoneNumber { get; set; }
        public string PhoneCountryCode { get; set; }
    }
}