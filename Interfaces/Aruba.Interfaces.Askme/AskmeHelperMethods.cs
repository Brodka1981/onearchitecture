using Aruba.Interfaces.Askme.Models;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Interfaces.Askme
{
    internal class AskmeHelperMethods
    {
        internal static AskmeRequest MapRequestFromList(JToken token, string groupKey, string productNameKey, string productTypeKey)
        {
            AskmeRequest request = new AskmeRequest();
            request.RequestId = token.Value<int>("idRichiesta");
            request.State = token.Value<string>("statoRichiesta");
            request.Subject = token.Value<string>("oggetto");
            request.RequestDate = UnixTimeStampToDateTime(token.Value<long>("dataRichiesta"));
            request.CreatedBy = GetAskmeUser(token, "UtenteCre");
            request.ClosedBy = GetAskmeUser(token, "UtenteChiusura");
            request.SuspendedBy = GetAskmeUser(token, "UtenteUltimaSuspensione");
            request.TicketId = token.Value<int>("nrTicket");
            request.PriorityCode = token.Value<string>("codicePriorita");
            request.CompanyCode = token.Value<string>("codiceAzienda");
            request.ServiceCode = token.Value<string>("codiceServizio");
            request.AssetCode = token.Value<string>("codiceAsset");
            request.RequestTypeCode = token.Value<string>("codiceTipoRichiesta");
            request.AdvanceState = token.Value<string>("statoAvanz");
            request.Description = token.Value<string>("descrizione");
            request.ProductName = GetAttribute<string>(token, "attributiAggiuntivi", string.Format("{0}_{1}", groupKey, productNameKey));
            request.ProductType = GetAttribute<string>(token, "attributiAggiuntivi", string.Format("{0}_{1}", groupKey, productTypeKey));
            return request;
        }

        internal static AskmeRequest MapRequestFromDetail(JToken token, string groupKey, string productNameKey, string productTypeKey)
        {
            AskmeRequest request = new AskmeRequest();
            request.RequestId = token.Value<int>("idRichiesta");
            request.State = token.Value<string>("statoRichiesta");
            request.Subject = token.Value<string>("oggetto");
            request.RequestDate = UnixTimeStampToDateTime(token.Value<long>("dataRichiesta"));
            request.CreatedBy = GetAskmeUser(token.SelectToken("utenteCre"));
            request.ClosedBy = GetAskmeUser(token.SelectToken("utenteChiusura"));
            if (token.SelectToken("ultimaSospensione") != null)
                request.SuspendedBy = GetAskmeUser(token.SelectToken("ultimaSospensione").SelectToken("utenteSospensione"));
            request.TicketId = token.Value<int>("nrTicket");
            request.PriorityCode = GetValue<string>(token, "priorita", "codice");
            request.CompanyCode = GetValue<string>(token, "aziendaCliente", "codice");
            request.ServiceCode = GetValue<string>(token, "servizio", "codice");
            request.AssetCode = GetValue<string>(token, "assetPadre", "codice");
            request.RequestTypeCode = GetValue<string>(token, "tipoRichiesta", "codice");
            request.Description = token.Value<string>("descrizione");
            request.AdvanceState = token.Value<string>("statoAvanz");
            request.ProductName = GetAttribute<string>(token, "sezioni", groupKey, productNameKey);
            request.ProductType = GetAttribute<string>(token, "sezioni", groupKey, productTypeKey);
            request.Comments = GetComments(token);
            request.Attachments = GetAttachments(token);
            return request;
        }

        internal static List<AskmeComment> GetComments(JToken token)
        {
            List<AskmeComment> comments = new List<AskmeComment>();
            if (token.SelectToken("utentePCarico") != null && token.Value<long?>("dataPcarico") != null)
            {
                AskmeComment comment = new AskmeComment();
                comment.CreatedBy = GetAskmeUser(token.SelectToken("utentePCarico"));
                if (token.Value<long?>("dataPcarico") != null)
                    comment.Date = UnixTimeStampToDateTime(token.Value<long>("dataPcarico"));
                comment.Note = token.Value<string>("notePcarico");
                comment.Type = "C";
                comments.Add(comment);
            }

            if (token.SelectToken("eventiRichiesta") != null)
            {
                foreach (JToken eventToken in token.SelectToken("eventiRichiesta").Children())
                {
                    AskmeComment comment = new AskmeComment();
                    comment.CreatedBy = GetAskmeUser(eventToken.SelectToken("autoreEvento"));
                    comment.Date = UnixTimeStampToDateTime(eventToken.Value<long>("dataEvento"));
                    comment.Note = eventToken.Value<string>("noteEvento");
                    comment.Type = eventToken.Value<string>("tipoEvento");
                    comments.Add(comment);
                }
            }

            return comments;
        }

        internal static List<AskmeFileInfo> GetAttachments(JToken token)
        {
            List<AskmeFileInfo> attachments = new List<AskmeFileInfo>();

            if (token.SelectToken("allegati") != null)
            {
                foreach (JToken attchToken in token.SelectToken("allegati").Children())
                {
                    AskmeFileInfo attachment = new AskmeFileInfo();
                    attachment.FileId = attchToken.Value<int>("idAllegato");
                    attachment.Date = UnixTimeStampToDateTime(attchToken.Value<long>("dataInserimento"));
                    attachment.Name = attchToken.Value<string>("nomeAllegato");
                    attachment.Size = attchToken.Value<int>("sizeAllegato");                    
                    attachments.Add(attachment);
                }
            }

            return attachments;
        }

        internal static DateTime UnixTimeStampToDateTime(double unixTimeStamp)
        {
            DateTime dtDateTime = new DateTime(1970, 1, 1, 0, 0, 0, 0, System.DateTimeKind.Utc);
            dtDateTime = dtDateTime.AddMilliseconds(unixTimeStamp).ToLocalTime();
            return dtDateTime;
        }

        internal static T GetAttribute<T>(JToken token, string group, string key)
        {
            if (token.SelectToken(group) != null && token.SelectToken(group).SelectToken(key) != null)
            {
                return token.SelectToken(group).SelectToken(key).Value<T>();
            }
            else
                return default(T);
        }


        internal static T GetAttribute<T>(JToken token, string sectionName, string groupName, string keyName)
        {
            T returnValue = default(T);
            if (token.SelectToken(sectionName) != null && token.SelectToken(sectionName).Children().Count() > 0)
            {
                JToken groupToken = token.SelectToken(sectionName).Children().FirstOrDefault(s => s.Value<string>("codice") == groupName);
                if (groupToken != null && groupToken.SelectToken("listaAttributiSezione") != null)
                {
                    JToken keyToken = groupToken.SelectToken("listaAttributiSezione").FirstOrDefault(j => j.Value<string>("codiceAttributo") == keyName);
                    if (keyToken != null)
                        returnValue = keyToken.Value<T>("valoreAttributo");
                }
            }
            return returnValue;
        }

        internal static AskmeRequestAttribute GetProductInfo(JArray list, string sectionName, string productNameKey, string productTypeKey)
        {
            if (list == null || list.Count == 0)
                return null;
            AskmeRequestAttribute attributes = null;
            JToken groupToken = list.FirstOrDefault(s => s.Value<string>("codice") == sectionName);
            if (groupToken != null && groupToken.SelectToken("listaAttributiSezione") != null)
            {
                attributes = new AskmeRequestAttribute();
                attributes.SecionId = groupToken.Value<int>("idSezione");
                JToken keyToken = groupToken.SelectToken("listaAttributiSezione").FirstOrDefault(j => j.Value<string>("codiceAttributo") == productNameKey);
                if (keyToken != null)
                    attributes.ProductNameAttrId = keyToken.Value<int>("idAttributo");
                keyToken = groupToken.SelectToken("listaAttributiSezione").FirstOrDefault(j => j.Value<string>("codiceAttributo") == productTypeKey);
                if (keyToken != null)
                    attributes.ProductTypeAttrId = keyToken.Value<int>("idAttributo");                
            }
            
            return attributes;
        }

        internal static T GetValue<T>(JToken token, string property, string propertyKey)
        {
            if (token.SelectToken(property) != null)
            {
                return token.SelectToken(property).Value<T>(propertyKey);
            }
            else
                return default(T);
        }

        internal static AskmeUser GetAskmeUser(JToken token, string suffix = null)
        {
            if (token == null || token.Value<JObject>() == null || (token.Value<string>(string.Format("nome{0}", suffix)) == null && token.Value<string>(string.Format("cognome{0}", suffix)) == null))
                return null;
            return new AskmeUser
            {
                Id = token.Value<int>(string.Format("idUtente{0}",suffix)),
                Name = token.Value<string>(string.Format("nome{0}", suffix)),
                Surname = token.Value<string>(string.Format("cognome{0}", suffix)),
                UserCode = token.Value<string>(string.Format("matricola{0}", suffix))
            };
        }
    }
}
