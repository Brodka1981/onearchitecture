using Aruba.Business.Notifications.Model.DTO;
using Aruba.Business.Notifications.Model.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace Aruba.Interfaces.Notifications.Model.Extensions
{
    public static class ParametersParser
    {
        private static readonly Regex SimpleParameterRegex = new Regex(@"@(?<param>\w+)(:(NOENCODE|""(?:(?:(?=\\)\\(?:[""\\\/bfnrt]|u[0-9a-fA-F]{4}))|[^""\\\0-\x1F\x7F]+)*""))?@");
        private static readonly Regex SectionParameterRegex = new Regex(@"{(?<param>\w+)=(\w+)}([\W\w]*?){\/\k<param>}", RegexOptions.IgnoreCase);
        private static readonly Regex ArrayParameterRegex = new Regex(@"{FOR (?<var>\w+) IN (?<param>[A-Z0-9_]+)}(?<content>[\W\w]*?){\/END FOR \k<param>}");
        private static readonly Regex IfParameterRegex = new Regex(@"{(?:ELSE)?IF\s*(?<param>[\w]+)\s*([!=<>]+)\s*([^}]+)}");
        private static readonly string IfParametersInsideLoopRegexTemplate = @"{{(?:ELSE)?IF\s*{0}\.(?<param>[\w]+)\s*([!=<>]+)\s*([^}}]+)}}";

        [Flags]
        private enum ParametersToParse
        {
            Simple = 1,
            Section = 1 << 1,
            Array = 1 << 2,
            If = 1 << 3,
            Everything = Simple | Section | Array | If
        }

        private sealed class ParseResult
        {
            public List<string> SimpleParameters { get; }            
            public List<string> SectionParameters { get; }
            public List<string> ArrayParameters { get; }
            public List<string> ChildArrayParameters { get; }

            public ParseResult()
            {
                SimpleParameters = new List<string>();
                SectionParameters = new List<string>();
                ArrayParameters = new List<string>();
                ChildArrayParameters = new List<string>();
            }
        }

        private static ParseResult ExtractParametersFromText(string inputText, ParametersToParse parametersToParse)
        {
            var result = new ParseResult();

            if (string.IsNullOrWhiteSpace(inputText))
                return result;

            //Content Parameters
            if ((parametersToParse & ParametersToParse.Simple) == ParametersToParse.Simple)
            {
                result.SimpleParameters.AddRange(
                    SimpleParameterRegex.Matches(inputText).OfType<Match>().Select(m => m.Groups["param"].Value)
                );
            }

            if ((parametersToParse & ParametersToParse.If) == ParametersToParse.If)
            {
                result.SimpleParameters.AddRange(
                    IfParameterRegex.Matches(inputText).OfType<Match>().Select(m => m.Groups["param"].Value)
                );
            }

            //Content Sections
            if ((parametersToParse & ParametersToParse.Section) == ParametersToParse.Section)
            {
                result.SectionParameters.AddRange(SectionParameterRegex.Matches(inputText).OfType<Match>().Select(m => m.Groups["param"].Value));
            }

            //Array Parameters
            if ((parametersToParse & ParametersToParse.Array) == ParametersToParse.Array)
            {                
                var arrayMatches = ArrayParameterRegex.Matches(inputText).OfType<Match>().ToList();
                var childArrayPars = new List<string>();
                foreach (var match in arrayMatches)
                {
                    var parentPar = match.Groups["param"].Value;
                    var variable = match.Groups["var"].Value;
                    var arrContent = match.Groups["content"].Value;

                    //Add Parent Array Parameter
                    result.ArrayParameters.Add(parentPar);

                    var childArrayRegexPattern = SimpleParameterRegex.ToString().Insert(1, $"{variable}\\.");
                    var childArrayRegex = new Regex(childArrayRegexPattern);
                    //Add Child Array Parameters
                    result.ChildArrayParameters.AddRange(childArrayRegex.Matches(arrContent).OfType<Match>()
                        .Select(m => string.Format("{0}.{1}", parentPar, m.Groups["param"].Value))
                        .ToList());

                    if ((parametersToParse & ParametersToParse.If) == ParametersToParse.If)
                    {
                        var regexTemplate = string.Format(IfParametersInsideLoopRegexTemplate, variable);
                        var childIfRegex = new Regex(regexTemplate);
                        result.ChildArrayParameters.AddRange(
                            childIfRegex.Matches(arrContent).OfType<Match>()
                                .Select(m => $"{parentPar}.{m.Groups["param"].Value}")
                                .ToList()
                        );
                    }
                }
            }

            return result;
        }

        public static bool TextContainsParameters(string inputText)
        {
            var parseResult = ExtractParametersFromText(inputText, ParametersToParse.Everything);
            return parseResult.SimpleParameters.Any() || parseResult.SectionParameters.Any() ||
                parseResult.ArrayParameters.Any() || parseResult.ChildArrayParameters.Any();
        }

        public static List<UsedParameter> GetTemplateParameters(this PostNotificationTemplateInternal postNotificationTemplate)
        {
            if (string.IsNullOrWhiteSpace(postNotificationTemplate.TemplateContent) && 
                    string.IsNullOrWhiteSpace(postNotificationTemplate.TemplateTitle))
                return new List<UsedParameter>();

            var contentParseResult = ExtractParametersFromText(postNotificationTemplate.TemplateContent, 
                ParametersToParse.Everything);
            var titleParseResult = ExtractParametersFromText(postNotificationTemplate.TemplateTitle, 
                ParametersToParse.Simple);

            var result = new List<UsedParameter>();

            result.AddRange(contentParseResult.SimpleParameters
                .Union(titleParseResult.SimpleParameters)
                .Union(contentParseResult.ChildArrayParameters)
                .Distinct()
                .Select(p => new UsedParameter { ParameterName = p, ParameterTypeID = 0 /* Different from Section or Array */ }));

            result.AddRange(contentParseResult.SectionParameters
                .Distinct()
                .Select(p => new UsedParameter { ParameterName = p, ParameterTypeID = (int)ParameterTypes.Section }));

            result.AddRange(contentParseResult.ArrayParameters
                .Distinct()
                .Select(p => new UsedParameter { ParameterName = p, ParameterTypeID = (int)ParameterTypes.Array }));

            return result;
        }
    }
}
