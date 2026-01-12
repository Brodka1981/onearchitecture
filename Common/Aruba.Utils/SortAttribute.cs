using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba
{
    public class SortAttribute : Attribute
    {
        public string Name { get; set; }

        public SortAttribute(string name)
        {
            Name = name;
        }
    }
}
