using System;
using System.Text.RegularExpressions;

namespace Aruba.Business.Notifications.Model.DTO
{
    public class PostMasterTemplate
    {
        public string MasterTemplateName { get; set; }
        public string Description { get; set; }
        public string TemplateContent { get; set; }
        public string Note { get; set; }

        /// <summary>
        /// Valid content is not null and must contain one {CONTENT} placeholder.
        /// </summary>
        public bool IsValidContent()
        {
            if (string.IsNullOrWhiteSpace(TemplateContent))
                return false;

            return Regex.Matches(TemplateContent, "{CONTENT}").Count == 1;
        }
    }
}
