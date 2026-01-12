using Aruba.Business.Notifications.Model.DeliveryProvider;
using Aruba.Interfaces.DeliveryProvider.Entities;
using Aruba.Interfaces.DeliveryProvider.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Net.Mime;

namespace Aruba.Interfaces.DeliveryProvider.SmtpProvider
{
    public class SmtpProvider : IDeliveryProvider
    {
        public SmtpProviderConfig Config { get; set; }


        public SmtpProvider(string config)
        {
            Config = SmtpProviderConfig.ParseConfig(config);
        }

        public SendResult Send(IMessage message)
        {
            var result = new SendResult();
            result.Success = true;

            try
            {
                using (var client = new SmtpClient())
                {

                    if (!string.IsNullOrWhiteSpace(Config.Username))
                        client.Credentials = new NetworkCredential(Config.Username, Config.Password.GetClearTextValue(), Config.Domain);

                    client.Host = Config.HostName;
                    if (Config.Port.HasValue)
                        client.Port = Config.Port.Value;

                    var mail = new MailMessage(message.Sender, message.Recipient, message.Title, message.Content);

                    if (message.ReplyToList?.Any() ?? false)
                    {
                        foreach (var item in message.ReplyToList)
                        {
                            if(!string.IsNullOrWhiteSpace(item))
                                mail.ReplyToList.Add(item);
                        }
                    }

                    mail.IsBodyHtml = message.Format == Entities.MessageFormats.Html;
                    if (message.Attachments != null)
                    {
                        foreach (var file in message.Attachments)
                        {
                            if (System.IO.File.Exists(file.FilePath))
                            {
                                var att = new System.Net.Mail.Attachment(file.FilePath);
                                if (!string.IsNullOrWhiteSpace(file.FileName))
                                    att.Name = file.FileName;
                                mail.Attachments.Add(att);
                            }
                        }
                    }

                    var embedded = new List<LinkedResource>();
                    foreach (var resource in message.EmbeddedResources)
                    {
                        try
                        {
                            var request = WebRequest.Create(resource.ResourceUrl);
                            var response = request.GetResponse();
                            var contentType = response.ContentType;

                            switch (contentType)
                            {
                                case MediaTypeNames.Image.Jpeg:
                                case MediaTypeNames.Image.Gif:
                                case "image/png":
                                    var emb = new LinkedResource(response.GetResponseStream(), contentType);
                                    emb.ContentId = resource.ResourceName;
                                    emb.TransferEncoding = TransferEncoding.Base64;
                                    embedded.Add(emb);
                                    break;
                            }
                        }
                        catch (Exception ex)
                        {
                            result.Success = false;
                            result.Error = new DeliveryProviderGenericError("Error embedding resource", ex);
                        }
                    }

                    if (embedded.Any())
                    {
                        AlternateView htmlView = AlternateView.CreateAlternateViewFromString(message.Content, null, "text/html");
                        mail.AlternateViews.Add(htmlView);

                        foreach (var resource in embedded)
                            htmlView.LinkedResources.Add(resource);
                    }

                    client.Send(mail);
                }
            }
            catch (Exception ex)
            {
                result.Error = new DeliveryProviderGenericError(ex);
                result.Success = false;
            }
            return result;
        }
    }
}
