using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Interfaces.Common.XMLUtils
{
    public class XMLParametersCollectionBase<T>
    {
        public List<T> Items { get; set; }

        public string ToXml()
        {
            if (Items == null)
                Items = new List<T>();

            return XMLHelper.ToXml(this);
        }
    }
}
