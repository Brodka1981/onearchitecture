namespace Aruba.Business.Infrastructure.Model.DTO.Operator
{
    public class PutOperatorStatusInternal
    {
        public int UserId { get; set; }
        public int StatusId { get; set; }

        public PutOperatorStatusInternal()
        { }

        public PutOperatorStatusInternal(PutOperatorStatus entity)
        {
            UserId = entity.UserId;
            StatusId = entity.StatusId;
        }
    }
}
