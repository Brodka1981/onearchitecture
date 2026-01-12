namespace Aruba.WebApi.Infrastructure.Controllers.MessageBroker.Models
{
    public class GetQueuesRequest
    {
        public string Name { get; set; }
        public bool? IsEnabled { get; set; }
        public int PageNum { get; set; }
        public int PageSize { get; set; }
        public string SortBy { get; set; }
        public string SortMode { get; set; }
    }
}