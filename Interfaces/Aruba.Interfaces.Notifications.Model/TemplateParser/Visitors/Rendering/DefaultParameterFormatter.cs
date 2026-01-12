using Aruba.Business.Notifications.Model.Enums;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Globalization;
using System.Web;

namespace Aruba.Interfaces.Notifications.Model.TemplateParser.Visitors.Rendering
{
    public sealed class DefaultParameterFormatter : IParameterFormatter
    {
        const string DefaultIsoCode = "IT";

        static readonly Dictionary<ParameterTypes, string> DefaultFormats =
            new Dictionary<ParameterTypes, string>
            {
                [ParameterTypes.Decimal] = "N",
                [ParameterTypes.DateTime] = "d"
            };

        readonly EscapeKind _escapeKind;
        readonly CultureInfo _culture;

        public DefaultParameterFormatter(RenderingContext renderingContext)
        {
            _escapeKind = renderingContext.EscapeKind;

            var isoCode = string.IsNullOrEmpty(renderingContext.PreferredCultureIsoCode) ?
                            DefaultIsoCode : 
                            renderingContext.PreferredCultureIsoCode;
            try
            {                
                _culture = new CultureInfo(isoCode); 
            }
            catch
            {
                _culture = new CultureInfo(DefaultIsoCode);
            }
        }

        private string EscapeText(string s)
        {            
            switch (_escapeKind)
            {
                case EscapeKind.Html:
                    return HttpUtility.HtmlEncode(s);
                case EscapeKind.Json:
                    // JsonConvert.ToString() always puts the value inside double quotes
                    return JsonConvert.ToString(s).RemoveLeadingAndTrailingChar('"');
                default:
                    return s;
            }
        }

        public string FormatParameter(ParameterTypes parameterType, object parameterValue, string fmt)
        {
            try
            {
                string value;
                if (string.IsNullOrEmpty(fmt) && 
                    !DefaultFormats.TryGetValue(parameterType, out fmt))
                {
                    value = parameterValue.ToString();
                }
                else
                {
                    var fmtTemplate = $"{{0:{fmt}}}";
                    value = string.Format(_culture, fmtTemplate, parameterValue);
                }
                return EscapeText(value);
            }
            catch
            {
                return parameterValue.ToString();
            }
        }
    }
}
