using Aruba.ServiceReferences.WsMailService;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Interfaces.Helpers.Mail
{
    public class MailInterface
    {
        public EmailData GetEmailData(int emailTemplate)
        {

            var mail = ServiceReferences.ServiceManager.GetWsMailService();
            var result = mail.GetEmailData(emailTemplate);
            if (result.Success) {
                return result.EmailData;
            }

            throw new Exception($"MailInterface.GetEmailData failed: {result.ResultCode} - {result.ResultMessage ?? result.ExceptionInfo?.Message}", result.ExceptionInfo != null ? new Exception(result.ExceptionInfo.FullString) : null);
        }

        public void SendMail(EmailData emailData, string recipient, string sender, string replyto = null, BaseKitEmailData emailDataToBeReplaced = null)
        {
            var recipients = recipient.Split(new []{';',','});
            SendMail(emailData, recipients, sender, replyto, emailDataToBeReplaced);
        }

        public void SendMail(EmailData emailData, string[] recipients, string sender, string replyto = null, BaseKitEmailData emailDataToBeReplaced = null)
        {

            var mail = ServiceReferences.ServiceManager.GetWsMailService();

            if (emailDataToBeReplaced != null) {
                emailData.Subject = ParameterReplacement(emailData.Subject, null, emailDataToBeReplaced);
                emailData.Text = ParameterReplacement(emailData.Text, null, emailDataToBeReplaced);
            }

            var result = mail.SendMailAndDBLog(new MailMessageData {
                Subject = emailDataToBeReplaced != null ? ParameterReplacement(emailData.Subject, null, emailDataToBeReplaced) : emailData.Subject,
                Body = emailDataToBeReplaced != null ? ParameterReplacement(emailData.Text, null, emailDataToBeReplaced) : emailData.Text,
                To = recipients,
                From = sender, 
                ReplyTo = replyto ?? sender,
                IDEmail = emailData.IdEmail,
                IsBodyHtml = true
            });

            if (!result.Success) {
                throw new Exception($"MailInterface.SendMail failed: {result.ResultCode} - {result.ResultMessage ?? result.ExceptionInfo?.Message}", result.ExceptionInfo != null ? new Exception(result.ExceptionInfo.FullString) : null);
            }
        }

        private string ParameterReplacement(string text, string languageCode, BaseKitEmailData emailData)
        {

            text = text
                .Replace("@NOMESERVER@", emailData.NomeServer)
                .Replace("@PANNELLOCONTROLLO@", emailData.PannelloControllo)
                .Replace("@DOMINIO@", emailData.DomainName)
                .Replace("@NOMEDOMINIO@", emailData.DomainName)
                .Replace("@METODO_PAGAMENTO_IT@", emailData.MetodoPagamento)
                .Replace("@LINK SITO CREATO@", emailData.LinkSito)
                .Replace("@DATAORDINE@", emailData.DataOrdine.HasValue ? emailData.DataOrdine.Value.ToString("dd/MM/yyyy") : "")
                .Replace("@DATAORDINE_EN@", emailData.DataOrdine.HasValue ? emailData.DataOrdine.Value.ToString("MM/dd/yyyy") : "")
                .Replace("@DATASCADENZA@", emailData.DataScadenza.HasValue ? emailData.DataScadenza.Value.ToString("dd/MM/yyyy") : "")
                .Replace("@DATASCADENZA_EN@", emailData.DataScadenza.HasValue ? emailData.DataScadenza.Value.ToString("MM/dd/yyyy") : "")
                .Replace("@DATA_TERMINE_TRIAL@", emailData.DataScadenza.HasValue ? emailData.DataScadenza.Value.ToString("dd/MM/yyyy") : "")
                .Replace("@DATA_TERMINE_TRIAL_EN@", emailData.DataScadenza.HasValue ? emailData.DataScadenza.Value.ToString("MM/dd/yyyy") : "")
                .Replace("@ DATA_TERMINE_TRIAL+10gg_EN@", emailData.DataScadenza.HasValue ? emailData.DataScadenza.Value.AddDays(10).ToString("MM/dd/yyyy") : "")
                .Replace("@ DATA_TERMINE_TRIAL+10gg@", emailData.DataScadenza.HasValue ? emailData.DataScadenza.Value.AddDays(10).ToString("dd/MM/yyyy") : "")
                .Replace("@IDORDINE@", emailData.NumeroOrdine.HasValue ? emailData.NumeroOrdine.Value.ToString() : "")
                .Replace("@ORDINE@", emailData.NumeroOrdine.HasValue ? emailData.NumeroOrdine.Value.ToString() : "")
                .Replace("@IDMULTIORDINEORIDORDINE@", emailData.NumeroOrdine.HasValue ? emailData.NumeroOrdine.Value.ToString() : "")
                .Replace("@METODO_PAGAMENTO_IT@", emailData.MetodoPagamento)
                .Replace("@IT_RIEPILOGOSERVIZIOACQUISTATI@", emailData.DescrizioneArt)
                .Replace("@LOGIN@", emailData.LoginName?.ToString() ?? "")
                .Replace("@PASSWORD@", emailData.Password?.ToString() ?? "")
                .Replace("@DOMINIO3LIV@", emailData.DomainName)
                .Replace("@NOME@", emailData.NomeCliente)
                .Replace("@COGNOMEORRAGIONESOCIALE@", emailData.CognomeRSCliente)
                .Replace("@ANNOCOPYRIGHT@", DateTime.Now.Year.ToString());

            if (languageCode == "EN") {
                text = text.Replace("@DATAATTIVAZIONE@", emailData.DataAttivazione.HasValue ? emailData.DataAttivazione.Value.ToString("MM/dd/yyyy") : "");
            }
            else {
                text = text.Replace("@DATAATTIVAZIONE@", emailData.DataAttivazione.HasValue ? emailData.DataAttivazione.Value.ToString("dd/MM/yyyy") : "");
            }

            return text;
        }

    }

    public class BaseKitEmailData
    {
        public string NomeServizio { get; set; }
        public string NomeServer { get; set; }
        public string NomeCliente { get; set; }
        public string CognomeRSCliente { get; set; }
        public string PannelloControllo { get; set; }
        public string LoginName { get; set; }
        public string DomainName { get; set; }
        public int? NumeroOrdine { get; set; }
        public string EmailAddress { get; set; }
        public string Password { get; set; }
        public int? NumeroPacchetto { get; set; }
        public int NumeroArticolo { get; set; }
        public string MetodoPagamento { get; set; }
        public bool IsRinnovo { get; set; }
        public DateTime? DataScadenza { get; set; }
        public DateTime? DataOrdine { get; set; }
        public decimal? PrezzoSenzaIVA { get; set; }
        public decimal? PrezzoConIVA { get; set; }
        public string DescrizioneArt { get; set; }
        public string RiepilogoServiziAcquistati { get; set; }
        public int? IDAreaVendita { get; set; }
        public int? IDAnagrafica { get; set; }
        public int? IDOrdinePadreSuperSite { get; set; }
        public DateTime? DataAttivazione { get; set; }
        public string LinkSito {
            get {
                if (DomainName != null)
                    return "http://" + DomainName;
                return "";
            }
        }

    }

}
