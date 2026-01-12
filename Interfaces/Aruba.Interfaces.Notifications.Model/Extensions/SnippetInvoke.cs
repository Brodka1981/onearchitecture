using Aruba.Interfaces.Notifications.Model.XMLParameters;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Aruba.Interfaces.Notifications.Model.Extensions
{
    public sealed class SnippetInvoke
    {
        public string RegexMatch { get; }
        public string SnippetName { get; }
        public IEnumerable<string> ParametersValues { get; }

        public SnippetInvoke(string regexMatch, string snippetName, IEnumerable<string> parameters = null)
        {
            if (string.IsNullOrWhiteSpace(regexMatch))
                throw new ArgumentNullException(nameof(regexMatch));
            if (string.IsNullOrWhiteSpace(snippetName))
                throw new ArgumentNullException(nameof(snippetName));

            RegexMatch = regexMatch;
            SnippetName = snippetName;
            if (parameters == null)
            {
                ParametersValues = Enumerable.Empty<string>();
            }
            else
            {
                ParametersValues = parameters.ToList().AsReadOnly();
            }
        }

        public static explicit operator UsedSnippet(SnippetInvoke orig)
        {
            return new UsedSnippet()
            {
                SnippetName = orig.SnippetName,
                Parameters = orig.ParametersValues.Count()
            };
        }

        public override bool Equals(object obj)
        {
            if (!(obj is SnippetInvoke))
                return false;

            var other = (SnippetInvoke)obj;
            return SnippetName == other.SnippetName &&
                ParametersValues.SequenceEqual(other.ParametersValues);
        }

        public override int GetHashCode()
        {
            return SnippetName.GetHashCode() ^ ParametersValues.GetHashCode();
        }
    }
}
