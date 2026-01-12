using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO
{
    public class PostContactParameters
    {
        public PostContactParameters()
        {
            Parameters = new Dictionary<string, string>();
        }

        public int RequestTypeId { get; set; }
        public Dictionary<string, string> Parameters { get; set; }
    }
}
