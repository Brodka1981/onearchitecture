namespace Aruba.Business.DTO
{
    public class ResolveOutgoingFiberMigrationSessionCodeCheckRequest
    {
        public int MigrationId { get; set; }
        public bool Result { get; set; }
        public string ResultReasonCode { get; set; }
        public string Note { get; set; }
        public string Operator { get; set; }
    }
}