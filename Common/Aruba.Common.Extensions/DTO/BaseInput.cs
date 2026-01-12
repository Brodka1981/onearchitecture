using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Common.Extensions.DTO
{
    public abstract class BaseInput
    {
        public List<Product> OrderedProducts { get; set; }
    }
}
