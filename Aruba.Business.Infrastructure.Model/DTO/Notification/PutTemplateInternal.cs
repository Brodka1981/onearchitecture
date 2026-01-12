using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Aruba.Business.Infrastructure.Model.DTO.Notification
{
    public class PutTemplateInternal
    {
        public int NotificationId { get; set; }
        public int LanguageId { get; set; }
        public int ChannelId { get; set; }
        public string TemplateTitle { get; set; }
        public string TemplateContent { get; set; }

        public PutTemplateInternal()
        { }

        public PutTemplateInternal(PutTemplate entity)
        {
            NotificationId = entity.NotificationId;
            LanguageId = entity.LanguageId;
            ChannelId = entity.ChannelId;
            TemplateTitle = entity.TemplateTitle;
            TemplateContent = entity.TemplateContent;
        }

        public string GetTemplateParamtersAsPipedString()
        {
            if (TemplateContent == null)
                return string.Empty;

            var regex = new Regex(@"\@(?<param>\w+)\@");
            var contentMatches = regex.Matches(TemplateContent).OfType<Match>().Select(m => m.Groups["param"].Value);
            var titleMatches = regex.Matches(TemplateTitle).OfType<Match>().Select(m => m.Groups["param"].Value);
            var parameters = contentMatches.Union(titleMatches).Distinct();
            var pipedStringParametersList = string.Join("|", parameters);
            return pipedStringParametersList;
        }
    }
}
