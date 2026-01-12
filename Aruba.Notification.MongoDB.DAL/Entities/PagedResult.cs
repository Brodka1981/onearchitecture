using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Notification.MongoDB.DAL.Entities
{
    public class PagedResult<T> where T : class
    {
        public List<T> Items { get; set; }
        public int PageNum { get; set; }
        public int PageSize { get; set; }
        public int TotalItems { get; set; }
    }
}
