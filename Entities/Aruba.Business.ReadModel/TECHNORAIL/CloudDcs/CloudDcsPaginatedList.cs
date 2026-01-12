using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class CloudDcsPaginatedList<T>
    {
        public int TotalItems { get; set; }
        public int Offset { get; set; }
        public List<T> Items { get; set; }

        public CloudDcsPaginatedList()
        {
            Items = new List<T>();
        }
    }
}
