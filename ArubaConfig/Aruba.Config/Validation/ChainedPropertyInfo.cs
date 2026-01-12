using System;
using System.Reflection;

namespace Aruba.Config.Validation
{
    internal class ChainedPropertyInfo
    {
        internal ChainedPropertyInfo(string chainedName, PropertyInfo propertyInfo, object value)
        {
            if (String.IsNullOrWhiteSpace(chainedName))
            {
                throw new ArgumentNullException("chainedName");
            }
            if (propertyInfo == null)
            {
                throw new ArgumentNullException("propertyInfo");
            }
            this.ChainedName = chainedName;
            this.PropertyInfo = propertyInfo;
            this.Value = value;
        }

        internal string ChainedName { get; private set; }
        internal PropertyInfo PropertyInfo { get; private set; }
        internal object Value { get; private set; }
    }
}