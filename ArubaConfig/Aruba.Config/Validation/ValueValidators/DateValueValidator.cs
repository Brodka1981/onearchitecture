using Aruba.Config.Entities;
using System;
using System.Globalization;

namespace Aruba.Config.Validation.ValueValidators
{
    internal class DateValueValidator : ValueValidator
    {
        protected override bool PerformValidation(object value, Type valueType, ValidationRule rule)
        {
            if (value == null)
            {
                return true;
            }
            var valueToValidate = ((DateTime)value).ToUniversalTime();
            if (rule.MinValue.HasValue)
            {
                var minValue = DecimalToUTCDateTime(rule.MinValue.Value);
                if (minValue.HasValue && valueToValidate < minValue)
                {
                    return false;
                }
            }
            if (rule.MaxValue.HasValue)
            {
                var maxValue = DecimalToUTCDateTime(rule.MaxValue.Value);
                if (maxValue.HasValue && valueToValidate > maxValue)
                {
                    return false;
                }
            }
            return true;
        }

        static DateTime? DecimalToUTCDateTime(decimal date)
        {
            DateTime result;
            if (DateTime.TryParseExact(date.ToString(), "yyyyMMddHHmmss", CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal, out result))
            {
                return result.ToUniversalTime();
            }
            return null;
        }
    }
}