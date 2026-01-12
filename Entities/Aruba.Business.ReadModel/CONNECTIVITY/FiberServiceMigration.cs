using Aruba.Business.ReadModel.Enums;
using System;
using System.Collections.Generic;

namespace Aruba.Business.ReadModel
{
    public class FiberServiceMigrationResult
    {
        public int? CurrentPage { get; set; }
        public int TotalRecord { get; set; }
        public List<FiberServiceMigration> Migrations { get; set; }
    }

    public class FiberServiceMigration
    {
        public int MigrationId { get; set; }
        public FiberServiceMigrationType MigrationType { get; set; }
        public DateTime CreatedOnUtc { get; set; }
        public DateTime ModifiedOnUtc { get; set; }
        public int? ServiceId { get; set; }
        public int? OrderId { get; set; }
        public string CowCode { get; set; }
        public string CorCode { get; set; }
        public string CosCode { get; set; }
        public string MigrationCodeChecksum { get; set; }
        public List<string> DirectoryNumbers { get; set; }
        public string RequestOrderCode { get; set; }
        public string SessionCode { get; set; }
        public string OppositeOperatorCode { get; set; }
        public string OppositeOperatorName { get; set; }
        public DateTime? RequestedOnUtc { get; set; }
        public DateTime? VerificationDeadlineOnUtc { get; set; }
        public string StateReasonCode { get; set; }
        public string StateReasonMessage { get; set; }
        public int? WorkOrderId { get; set; }
        public FiberServiceWorkOrderStatus? WorkOrderStatus { get; set; }
        public int? RetriedMigrationId { get; set; }
        public DateTime? MigrationAppointmentDate { get; set; }
        public FiberServiceVoiceActivationType? VoiceServiceActivationType { get; set; }
        public bool? IsVoiceServiceReadyForPhase3 { get; set; }
        public ConnectivityServiceStatus? ConnectivityServiceStatus { get; set; }
        public ServiceStatuses? InternalServiceStatus { get; set; }
        public FiberServiceWorkOrderStatus? ActivationWorkOrderStatus { get; set; }
        public FiberServiceOrderCustomerType? OrderCustomerType { get; set; }
    }
}