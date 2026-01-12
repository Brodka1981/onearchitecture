using System;
using System.Collections.Generic;

namespace Aruba.Business.DTO
{
    public class FiberServiceMigration
    {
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
        public DateTime? MigrationAppointmentDate { get; set; }
    }
}