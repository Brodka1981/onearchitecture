namespace Aruba.Business.DTO
{
    public class UpdateFiberRevertedSddStatusRequest
    {
        public int OrderId { get; set; }
        public bool IsProcessed { get; set; }
    }
}