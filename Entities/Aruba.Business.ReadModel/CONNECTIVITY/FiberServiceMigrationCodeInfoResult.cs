using Aruba.Business.ReadModel.Enums;

namespace Aruba.Business.ReadModel
{
    public class FiberServiceMigrationCodeInfoResult
    {
        public string CowCode { get; set; }
        public string CorCode { get; set; }
        public string CosCode { get; set; }
        public string Checksum { get; set; }

        public FiberServiceProvider Provider { get; set; }

        public bool IsValid { get; set; }
        public string ValidationDetails { get; set; }
    }
}