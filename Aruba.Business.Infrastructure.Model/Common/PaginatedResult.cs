using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Aruba.Business.Infrastructure.Model.Common
{
    /// <summary>
    /// Represents a paginated result set.
    /// </summary>
    /// <typeparam name="T">Type of the results. Must be a reference type.</typeparam>
    public class PaginatedResult<T> where T : class
    {
        public List<T> Items { get; set; }
        public int PageNum { get; set; }
        public int TotalItems { get; set; }
    }
}
