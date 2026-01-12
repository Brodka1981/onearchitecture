namespace Aruba.Business.Infrastructure.Model.DTO.Permission
{
    public class GetRolesRequest
    {
        public int? RoleId { get; set; }
        public int PageNum { get; set; }
        public int PageSize { get; set; }
        public string Contains { get; set; }
        public string SortBy { get; set; }
        public string SortMode { get; set; }
    }
}