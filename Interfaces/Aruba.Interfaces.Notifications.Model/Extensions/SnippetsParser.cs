using Aruba.Interfaces.Notifications.Model.XMLParameters;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace Aruba.Interfaces.Notifications.Model.Extensions
{
    public static class SnippetsParser
    {
        private const string SnippetsRegex = @"{SNIPPET:(?'snippet_name'\w+)(?'snippet_parameters'(?:\|(?:(?>""(?>\\(?>[""\\\/bfnrt]|u[a-fA-F0-9]{4})|[^""\\\0-\x1F\x7F]+)*"")|@(?:\w+\.)?\w+@| *))*)?}";
        private const string SnippetParametersRegex = @"\|(?'parameter'(?>""(?>\\(?>[""\\\/bfnrt]|u[a-fA-F0-9]{4})|[^""\\\0-\x1F\x7F]+)*"")|@(?:\w+\.)?\w+@| *)";
        private const string SnippetsPositionalParametersRegex = @"{\d+}";
        private const string RegexGroupName = "snippet_name";
        private const string RegexGroupParameters = "snippet_parameters";

        public static int GetCountOfParametersUsedInSnippetText(string snippetText)
        {
            if (string.IsNullOrWhiteSpace(snippetText))
                return 0;
            
            var matches = Regex.Matches(snippetText, SnippetsPositionalParametersRegex);
            if (matches.Count == 0)
                return 0;

            var maxParameterIndex = matches.Cast<Match>().Select(m =>
                Int32.Parse(m.Value.RemoveCharInString("{}"))).Max();
            return maxParameterIndex + 1;
        }

        public static UsedSnippetsCollection GetUsedSnippetsSummary(string inputText)
        {
            var usedSnippetsCollection = new UsedSnippetsCollection();
            var matches = Regex.Matches(inputText, SnippetsRegex);
            foreach (Match match in matches)
            {
                var snippetName = match.Groups[RegexGroupName].Value;                
                if (String.IsNullOrWhiteSpace(snippetName))
                    continue;

                var snippetParameters = match.Groups[RegexGroupParameters].Value;
                var parametersMatches = Regex.Matches(snippetParameters, SnippetParametersRegex);
                usedSnippetsCollection.AddSnippetIfNew(snippetName, parametersMatches.Count);
            }
            return usedSnippetsCollection;
        }

        /// <summary>
        /// Returns all the snippets used in the input text.
        /// Duplicated snippets are returned once.
        /// </summary>
        public static IEnumerable<string> GetSnippetsNamesFromText(string inputText)
        {
            if (string.IsNullOrEmpty(inputText))
                return Enumerable.Empty<string>();

            var snippets = new List<string>();
            var matches = Regex.Matches(inputText, SnippetsRegex);
            foreach (Match match in matches)
            {
                var snippetName = match.Groups[RegexGroupName].Value;
                if (String.IsNullOrWhiteSpace(snippetName))
                    continue;
                snippets.Add(snippetName);
            }
            return snippets;
        }

        public static bool TextContainsSnippets(string inputText)
        {
            return GetSnippetsNamesFromText(inputText).Any();
        }

        public static bool IsValidSnippetName(string snippetName)
        {
            return Regex.IsMatch(snippetName, "^\\w+$");
        }
    }
}
