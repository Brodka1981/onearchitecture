using System;

namespace Aruba.Business.ReadModel.Common
{
    public static class StringExtensions
    {
        /// <summary>
        /// Retrieves, if exists, the corresponding enumerative value for a given string and a given Enum, otherwise returns null 
        /// </summary>
        /// <typeparam name="TEnum"></typeparam>
        /// <param name="value"></param>
        /// <param name="ignoreCase"></param>
        /// <returns></returns>
        public static TEnum? ToEnum<TEnum>(this string value, bool ignoreCase = true)
        where TEnum : struct
        {
            // Verifica a runtime che TEnum sia effettivamente un enum
            if (!typeof(TEnum).IsEnum)
            {
                throw new ArgumentException("TEnum must be an enumerated type");
            }

            // In caso la stringa sia null
            if (value == null)
            {
                return null;
            }

            // Sostituisce i trattini con underscore
            var normalized = value.Replace("-", "_");

            TEnum result;
            if (Enum.TryParse<TEnum>(normalized, ignoreCase, out result))
            {
                return result;
            }

            return null;
        }
    }
}
