namespace Aruba.WebApi.Infrastructure.Controllers.MessageBroker.Models
{
    public class GetSchedulersRequest
    {
        public int? SchedulerID { get; set; }
        public string Name { get; set; }
        public bool? Enabled { get; set; }
        public int PageNum { get; set; }
        public int PageSize { get; set; }
        public string SortBy { get; set; }
        public string SortMode { get; set; }
    }
}