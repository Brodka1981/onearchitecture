using Aruba.Business.Notifications.Model.Enums;
using Newtonsoft.Json;
using System;

namespace Aruba.Interfaces.Notifications.Model.TemplateParser.Visitors.Rendering
{
    public sealed class DefaultParameterConverter : IParameterConverter
    {
        public object ConvertTo(ParameterTypes parameterType, string parameterValue)
        {
            if (parameterValue == null)
                return null;

            try
            {
                switch (parameterType)
                {
                    case ParameterTypes.DateTime:
                        return JsonConvert.DeserializeObject<DateTime>($"\"{parameterValue}\"");
                    case ParameterTypes.Int:
                        return JsonConvert.DeserializeObject<long>(parameterValue);
                    case ParameterTypes.Decimal:
                        return JsonConvert.DeserializeObject<decimal>(parameterValue);
                    default:
                        return parameterValue;
                }
            }
            catch (Exception)
            {
                throw new InvalidCastException($"Cannot cast {parameterValue} to {parameterType.ToString()}");
            }

        }
    }
}
