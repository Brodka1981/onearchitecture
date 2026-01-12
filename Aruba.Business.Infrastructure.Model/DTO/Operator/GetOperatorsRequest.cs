namespace Aruba.Business.Infrastructure.Model.DTO.Operator
{
    public class GetOperatorsRequest
    {
        public int? UserId { get; set; }
        public int? StatusId { get; set; }
        public int PageNum { get; set; }
        public int PageSize { get; set; }
        public string Contains { get; set; }
        public string SortBy { get; set; }
        public string SortMode { get; set; }
    }
}