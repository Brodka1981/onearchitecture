using Aruba.Business.ReadModel.Enums;
using System;

namespace Aruba.Business.ReadModel
{
    public class FiberServiceNoticeProcessingData
    {
        public int ServiceId { get; set; }
        public DateTime ActivationAppointmentDate { get; set; }
        public FiberServiceType FiberServiceType { get; set; }
        public bool IsMise { get; set; }
        public FiberServiceActivationType ActivationType { get; set; }
        public int? ActivatingMigrationId { get; set; }
        public FiberServiceVoiceActivationType? VoiceServiceActivationType { get; set; }
    }
}