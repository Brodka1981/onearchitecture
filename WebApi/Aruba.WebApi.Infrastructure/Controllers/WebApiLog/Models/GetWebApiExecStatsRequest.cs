namespace Aruba.WebApi.Infrastructure.Controllers.WebApiLog.Models
{
    public class GetWebApiExecStatsRequest
    {
        public double? minuteDeltaTime { get; set; }
        public int PageNum { get; set; }
        public int PageSize { get; set; }
        public string SortBy { get; set; }
        public string SortMode { get; set; }
    }
}