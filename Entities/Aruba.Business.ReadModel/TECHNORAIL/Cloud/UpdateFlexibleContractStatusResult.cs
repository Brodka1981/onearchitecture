namespace Aruba.Business.ReadModel
{
    public class UpdateFlexibleContractStatusResult
    {
        public bool Success { get; set; }
        public int? FlexibleContractId { get; set; }
        public int? NewStatusId { get; set; }
    }
}
