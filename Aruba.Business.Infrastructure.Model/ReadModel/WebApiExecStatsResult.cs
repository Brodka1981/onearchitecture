using System.Collections.Generic;

namespace Aruba.Business.Infrastructure.Model.ReadModel
{
    public class WebApiExecStatsResult
    {
        public IEnumerable<WebApiExecStat> Items { get; set; }
        public int PageNum { get; set; }
        public int TotalItems { get; set; }
    }
}
