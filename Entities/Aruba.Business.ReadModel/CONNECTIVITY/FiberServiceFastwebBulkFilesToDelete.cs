using Aruba.Business.ReadModel.Enums;

namespace Aruba.Business.ReadModel
{
    public class FiberServiceFastwebBulkFilesToDelete
    {
        public int FileId { get; set; }
        public FiberServiceFastwebBulkFileKinds FileKind { get; set; }
        public string FileName { get; set; }
    }
}
