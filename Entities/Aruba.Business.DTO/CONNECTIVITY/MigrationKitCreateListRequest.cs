namespace Aruba.Business.DTO
{
    public class MigrationKitCreateListRequest
    {
        public string Name { get; set; }
        public int ProviderId { get; set; }
        public string Description { get; set; }
        public string SourceFileName { get; set; }
        public string SourceContent { get; set; }
        public string OperatorName { get; set; }
    }
}
