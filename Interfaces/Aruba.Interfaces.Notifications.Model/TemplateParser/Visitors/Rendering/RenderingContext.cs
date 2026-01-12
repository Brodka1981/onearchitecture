using Aruba.Business.Notifications.Model.Enums;
using Aruba.Business.Notifications.Model.ReadModel;
using Aruba.Interfaces.Notifications.Model.TemplateParser.Visitors.Rendering.Output;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Aruba.Interfaces.Notifications.Model.TemplateParser.Visitors.Rendering
{
    public sealed class RenderingContext : VisitingContext, IParametersResolver, ISnippetsResolver, IParametersModifier
    {
        protected IDictionary<string, string> Snippets { get; }
        protected IList<NotificationParameter> Parameters { get; }

        public IRenderingOutput Output { get; set; }

        public IParameterConverter ParameterConverter { get; set; }

        public IParameterFormatter ParameterFormatter { get; set; }

        public EscapeKind EscapeKind { get; set; }

        public RenderingContext(IList<NotificationParameter> parameters,
            IDictionary<string, string> snippets,
            IRenderingOutput output = null,
            IParameterConverter parameterConverter = null,
            IParameterFormatter parameterFormatter = null)
        {
            Output = output;
            ParameterConverter = parameterConverter;
            ParameterFormatter = parameterFormatter;
            Parameters = parameters ?? new List<NotificationParameter>();
            Snippets = snippets ?? new Dictionary<string, string>();            
        }

        public void AddOrUpdateParameter(string parName, ParameterTypes parType, string parVal, bool toObfuscate)
        {
            var par = Parameters.SingleOrDefault(p => p.ParameterName.Equals(parName, StringComparison.OrdinalIgnoreCase));
            if (par != null)
            {
                par.ParameterTypeID = (int)parType;
                par.ParameterValue = parVal;
                par.ToObfuscate = toObfuscate;
            }
            else
            {
                Parameters.Add(
                    new NotificationParameter
                    {
                        ParameterName = parName,
                        ParameterTypeID = (int)parType,
                        ParameterValue = parVal,
                        ToObfuscate = toObfuscate
                    });
            }
        }

        public void SetArrayParameterValue(string collectionName, string itemParName, string parName, string parVal)
        {
            ParameterTypes parType = ParameterTypes.String;
            bool toObfuscate = false;

            //try to get parameter type..
            NotificationParameter collParameter;
            if (TryGetParameterByName($"{collectionName}.{parName}", out collParameter))
            {
                parType = (ParameterTypes)collParameter.ParameterTypeID;
                toObfuscate = collParameter.ToObfuscate;
            }

            AddOrUpdateParameter(
                $"{itemParName}.{parName}",
                parType,
                parVal,
                toObfuscate);
        }

        public void SetArrayParameterValues(string collectionName, string itemParName, IDictionary<string, string> d)
        {
            foreach (var item in d)
            {
                SetArrayParameterValue(collectionName, itemParName, item.Key, item.Value);
            }
        }

        public bool TryGetSnippet(string snippetName, out string snippetText)
        {
            return Snippets.TryGetValue(snippetName, out snippetText);
        }

        public bool TryGetParameterByName(string parameterName, out NotificationParameter parameter)
        {
            parameter = Parameters.SingleOrDefault(p =>
                p.ParameterName.Equals(parameterName, StringComparison.OrdinalIgnoreCase));
            return parameter != null;
        }
    }
}
