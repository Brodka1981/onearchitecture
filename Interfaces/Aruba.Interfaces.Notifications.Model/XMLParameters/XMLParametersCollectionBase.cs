using Aruba.Interfaces.Notifications.Model.Extensions;
using System.Collections.Generic;

namespace Aruba.Interfaces.Notifications.Model.XMLParameters
{
    public abstract class XMLParametersCollectionBase<T> //where T : class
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
