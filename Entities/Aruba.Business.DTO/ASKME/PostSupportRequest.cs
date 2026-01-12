using System.Collections.Generic;
using System.Text;

namespace Aruba.Business.DTO
{
    public class PostSupportRequest
    { 
        
        public string Subject { get; set; }
        public string Description { get; set; }
        public string ProductType { get; set; }
        public string ProductName { get; set; }
        public string ServiceCode { get; set; }
        public string ParentCode { get; set; }
        public string RequestTypeCode { get; set; }
        public string PriorityCode { get; set; }
        public string NotificationEmail { get; set; }
        public Dictionary<string, string> Parameters { get; set; }
        public List<PostSupportRequestFile> Attachments { get; set; }

        public override string ToString()
        {
            StringBuilder def = new StringBuilder();
            def.AppendFormat("Subject: '{0}'", IsNullOrEmptyReplacer(this.Subject));
            def.AppendFormat(" - Description: '{0}'", IsNullOrEmptyReplacer(this.Description));
            def.AppendFormat(" - ProductType: '{0}'", IsNullOrEmptyReplacer(this.ProductType));
            def.AppendFormat(" - ProductName: '{0}'", IsNullOrEmptyReplacer(this.ProductName));
            def.AppendFormat(" - ServiceCode: '{0}'", IsNullOrEmptyReplacer(this.ServiceCode));
            def.AppendFormat(" - ParentCode: '{0}'", IsNullOrEmptyReplacer(this.ParentCode));
            def.AppendFormat(" - RequestTypeCode: '{0}'", IsNullOrEmptyReplacer(this.RequestTypeCode));
            def.AppendFormat(" - PriorityCode: '{0}'", IsNullOrEmptyReplacer(this.PriorityCode));
            def.AppendFormat(" - NotificationEmail: '{0}'", IsNullOrEmptyReplacer(this.NotificationEmail));
            string pars = "N/A";
            if (this.Parameters != null && this.Parameters.Count > 0)
            {
                pars = "";
                foreach (string key in this.Parameters.Keys)
                {
                    string value = this.Parameters[key];
                    pars += string.Format("Key:{0}#Value:{1}", key, value);
                    if (pars.Length > 0)
                    {
                        pars += "-";
                    }
                }
                pars = pars.Remove(pars.Length - 1, 1);
            }
            def.AppendFormat(" - Parameters: '{0}'", pars);
            string attachmentsFN = "N/A";
            if(this.Attachments != null && this.Attachments.Count > 0)
            {
                attachmentsFN = "";
                foreach(var attachment in this.Attachments)
                {
                    attachmentsFN += attachment.Name;
                    if(attachmentsFN.Length > 0)
                    {
                        attachmentsFN += "-";
                    }
                }
                attachmentsFN = attachmentsFN.Remove(attachmentsFN.Length - 1, 1);
            }
            def.AppendFormat(" - Attachments: '{0}'", attachmentsFN);

            return def.ToString();
        }

        private string IsNullOrEmptyReplacer(string str)
        {
            return string.IsNullOrEmpty(str) ? "N/A" : str;
        }

    }
}