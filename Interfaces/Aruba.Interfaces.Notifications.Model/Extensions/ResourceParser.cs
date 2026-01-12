using Aruba.Business.Notifications.Model.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace Aruba.Interfaces.Notifications.Model.Extensions
{
    public static class ResourceParser
    {
        private const string ResourceRegex = "(<img\\s+(?:[^<>]*?\\s+)?src=\"(?'resprefix'RESNAME|cid):(?'resimg'[^\"]+)\"[^<>]*(\\/?)>)|(<a\\s+(?:[^<>]*?\\s+)?href=\"RESNAME:(?'resa'[^\"]+)\"[^<>]*>)|(background(-image)?:\\s*url\\(\"?RESNAME:(?'resbkg'[^\")]+)\"?\\))";
        private static readonly string[] RegexGroupNames = new string[] { "resimg", "resa", "resbkg" };
        private static readonly string ResPrefixGroupName = "resprefix";

        public static bool TextContainsResources(string inputText)
        {
            return Regex.IsMatch(inputText, ResourceRegex);
        }

        public static UsedResources GetResourcesFromText(string inputText)
        {
            if (string.IsNullOrEmpty(inputText))
                return new UsedResources();

            var regex = new Regex(ResourceRegex);
            var matches = regex.Matches(inputText);


            var resources = new List<string>();
            var embedded = new List<string>();

            foreach (Match match in matches)
            {
                var resName = GetResourceName(match);
                resources.Add(resName);
                if (IsCid(match))
                    embedded.Add(resName);
            }

            return new UsedResources
            {
                Resources = resources.Distinct().ToList(),
                EmbeddedResources = embedded.Distinct().ToList()
            };
        }

        public static string ReplaceResourcesPlaceHolders(string inputText, Func<string, string> replacePlaceHolderFunc)
        {
            if (string.IsNullOrEmpty(inputText))
                return string.Empty;

            var regex = new Regex(ResourceRegex);
            return regex.Replace(inputText, m =>
            {
                //If embedded resource skip replace
                if (IsCid(m)) return m.Value;

                var res_id = GetResourceName(m);
                var replacement = replacePlaceHolderFunc(res_id);
                return m.Value.Replace("RESNAME:" + res_id, replacement);
            });
        }

        private static bool IsCid(Match m)
        {
            var prefix = m.Groups[ResPrefixGroupName].Value;
            return !string.IsNullOrEmpty(prefix) && prefix == "cid";
        }

        private static string GetResourceName(Match m)
        {
            foreach (var grpName in RegexGroupNames)
            {
                var res = m.Groups[grpName].Value;
                if (!string.IsNullOrEmpty(res))
                    return res;
            }
            return string.Empty;
        }
        
        #region Extension Methods

        public static string GetTemplateResourcesAsPipedString(this PostNotificationTemplateInternal entity)
        {
            var resources = GetResourcesFromText(entity.TemplateContent);
            var pipedString = string.Join("|", resources.Resources);
            return pipedString;
        }

        public static string GetTemplateResourcesAsPipedString(this PostMasterTemplate entity)
        {
            var resources = GetResourcesFromText(entity.TemplateContent);
            var pipedString = string.Join("|", resources.Resources);
            return pipedString;
        }

        #endregion


        public class UsedResources
        {
            public List<string> Resources { get; set; }
            public List<string> EmbeddedResources { get; set; }

            public UsedResources()
            {
                Resources = new List<string>();
                EmbeddedResources = new List<string>();
            }
        }
    }
}
