using Aruba.Business.DTO.Enums;
using System.Collections.Generic;

namespace Aruba.Business.DTO
{
    public class ConnectivityActivationInfo
    {
        public long? ActivationEgonAddressNumberId { get; set; }
        public string ActivationBuildingId { get; set; }
        public string ActivationAddressNumber { get; set; }
        public string ActivationAddress { get; set; }
        public string ActivationCity { get; set; }
        public string ActivationProvinceCode { get; set; }
        public string ActivationZipCode { get; set; }
        public string ActivationIstatCode { get; set; }
        public FiberServiceActivationType ActivationType { get; set; }
        public string MigrationCode { get; set; }
        public string MigrationCodeCow { get; set; }
        public string MigrationCodeCor { get; set; }
        public string MigrationCodeCos { get; set; }
        public string MigrationCodeChecksum { get; set; }
        public List<string> MigrationLinePhoneNumbers { get; set; }

        public FiberServiceVoiceActivationType? VoiceActivationType { get; set; }
        public string VoiceMigrationPhoneNumber { get; set; }
        public string VoiceMigrationCode { get; set; }
        public FiberServiceVoucherType? FiberServiceVoucherType { get; set; }
    }
}