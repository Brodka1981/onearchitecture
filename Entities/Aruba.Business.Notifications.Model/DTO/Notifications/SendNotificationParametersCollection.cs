using System.Collections.Generic;
using System.Linq;

namespace Aruba.Business.Notifications.Model.DTO
{
    public class SendNotificationParametersCollection : List<SendNotificationParameter>
    {
        /// <summary>
        /// Returns true if there are parameters with the same name.
        /// </summary>
        public bool HasDuplicates()
        {
            return this.GroupBy(p => p.ParameterName).Any(g => g.Count() > 1);
        }

        /// <summary>
        /// Returns true if there is at least one parameter with an invalid name (null or length > 50 chars).
        /// </summary>
        public bool HasInvalidParametersNames()
        {
            return this.Any(p => string.IsNullOrEmpty(p.ParameterName) || p.ParameterName.Length > 50 || p.ParameterName.Contains("."));
        }

        public void CryptParameterValue(string parameterName)
        {
            var p = this.FirstOrDefault(par => par.ParameterName == parameterName);
            if (p == null)
                return;

            var cryptedValue = new SecureString(p.ParameterValue);
            p.ParameterValue = cryptedValue.SecureData;
        }
    }
}
