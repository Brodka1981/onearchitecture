using System.Collections.Generic;
using Aruba.Business.Notifications.Model.Enums;

namespace Aruba.Interfaces.Notifications.Model.TemplateParser.Visitors
{
    public interface IParametersModifier
    {
        void AddOrUpdateParameter(string parName, ParameterTypes parType, string parVal, bool toObfuscate);
        void SetArrayParameterValue(string collectionName, string itemParName, string parName, string parVal);
        void SetArrayParameterValues(string collectionName, string itemParName, IDictionary<string, string> d);
    }
}