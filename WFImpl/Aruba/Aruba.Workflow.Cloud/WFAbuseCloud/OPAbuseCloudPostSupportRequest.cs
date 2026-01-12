using Aruba.Business.ReadModel;
using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.Business.ReadModel.Enums;
using Aruba.MessageBrokerSystem.Entities;
using System.Collections.Generic;
using DTO = Aruba.Business.DTO;
using System.Linq;
using System.Reflection;
using System.IO;
using Aruba.Interfaces.Common;
using Newtonsoft.Json;
using Aruba.Workflow.Cloud.Common;
using System;
using System.Configuration;
using System.Text;
using Aruba.Interfaces.Cloud.Adapters;
using Aruba.Interfaces.PAT.Models;
using Aruba.Interfaces.PAT.Enums;

namespace Aruba.Workflow.Cloud
{
    class AskMeAbuseTickes
    {
        public string TipoRichiesta { get; set; }
        public List<AskMeAbuseTicketTemplate> Templates { get; set; }
    }

    class AskMeAbuseTicketTemplate
    {
        public string Language { get; set; }
        public string CompanyType { get; set; }
        public AskMeAbuseTicketTemplateDetails Details { get; set; }
    }

    class AskMeAbuseTicketTemplateDetails
    {
        public string Subject { get; set; }
        public string Description { get; set; }
    }

    public class OPAbuseCloudPostSupportRequest : OperationBase<DTO.AbuseCloud, DTO.OPAbuseCloudPostSupportRequestResult, NullWorkflowOperationValidator<DTO.AbuseCloud>>
    {
        private DTO.OPAbuseCloudPostSupportRequestResult _result;
        private StringBuilder _report;

        public OPAbuseCloudPostSupportRequest(DTO.AbuseCloud parameter) : base(parameter)
        {
            this._report = new StringBuilder();
        }

        public override bool CanReverse => false;

        public override bool CanRetry => true;

        public override void Reverse()
        { }

        private const string _brandCode = "Aruba";
        private const int _requestTypeId = 21;
        private PAT_ModelInterface _patModelInterface;
        private CUST_ReadModelInterface _customerReadModelInterface;
        private TECHNO_CUST_ReadModelInterface _technoReadModel;
        private TECHNO_CLOUD_ReadModelInterface _cloudReadModel;
        private TECHNO_CLOUD_ModelInterface _cloudModel;

        public static DateTime DateTimeNow
        {
            get
            {
                DateTime dt = DateTime.Now;
                return new DateTime(dt.Year, dt.Month, dt.Day,
                    dt.Hour, dt.Minute, dt.Second,
                    dt.Millisecond,
                    DateTimeKind.Unspecified);
            }
        }

        public override void Run()
        {
            try
            {
                var request = this.Parameter;

                if (request.IDSegnalazione <= 0)
                    return;

                Result = null; // -1;

                _patModelInterface = new PAT_ModelInterface(UserContext);
                _customerReadModelInterface = new CUST_ReadModelInterface(UserContext);
                _technoReadModel = new TECHNO_CUST_ReadModelInterface(UserContext);
                _cloudReadModel = new TECHNO_CLOUD_ReadModelInterface(UserContext);
                _cloudModel = new TECHNO_CLOUD_ModelInterface(UserContext);

                PaginatedResult<AbuseCloudModel> segnalazioni = _cloudReadModel.GetAbuseCloud(new DTO.GetAbuseCloudRequest() { IDSegnalazione = request.IDSegnalazione });
                if (segnalazioni.TotalItems != 1)
                    throw new WorkflowOperationException(MessageCodesCloud.VLD_CLOUD_ABUSE_SEND_MAIL_ID_SEGNALAZIONE_NOT_VALID);

                var segnalazione = segnalazioni.Items.First();
                //if (!((segnalazione.IDStatoSegnalazione == 1)
                //    ||
                //    (segnalazione.IDStatoSegnalazione == 3 && segnalazione.IDTipoSegnalazione == 1)
                //    ||
                //    (segnalazione.IDStatoSegnalazione == 3 && segnalazione.IDTipoSegnalazione == 2)
                //    ||
                //    (segnalazione.IDStatoSegnalazione == 4 && segnalazione.IDTipoSegnalazione == 2)
                //    ||
                //    (segnalazione.IDStatoSegnalazione == 8 && segnalazione.IDTipoSegnalazione == 2)
                //    ))
                //    throw new WorkflowOperationException(MessageCodesCloud.VLD_CLOUD_ABUSE_SEGNALAZIONE_NOT_OPEN);

                if (segnalazione.AskmeTicketID.HasValue)
                    throw new WorkflowOperationException(MessageCodesCloud.ERR_CLOUD_ABUSE_ASKMETICKETID_ALREADY_PRESENT);

                if (segnalazione.DataCancellazione.HasValue || segnalazione.DataInvioMailAbuso.HasValue)
                {
                    throw new WorkflowOperationException(MessageCodesCloud
                        .VLD_CLOUD_ABUSE_WRONG_STATE
                        .AddPar($"DataCancellazione : {segnalazione.DataCancellazione?.ToShortDateString()}, DataInvioMailAbuso : {segnalazione.DataInvioMailAbuso}"));
                }

                //Cloud / Cloud Abuse / Monitoring            

                var login = _technoReadModel.GetLoginByLoginId(segnalazione.IDLogin);
                var anagrafica = _technoReadModel.GetAnagraficaByLoginId(segnalazione.IDLogin);
                CloudComputing ccService = null;
                if (segnalazione.UserID.HasValue)
                {
                    ccService = _cloudReadModel.GetCloudComputingByUserID(segnalazione.UserID.Value);
                }
                else
                {
                    //throw new WorkflowOperationException(MessageCodesCloud.VLD_CLOUD_ABUSE_SEND_MAIL_ID_SEGNALAZIONE_NOT_VALID);
                    var ccServiceL = _cloudReadModel.GetClodComputingByIDLogin(segnalazione.IDLogin)
                        .Where(x => x.ServiceState == CloudServiceState.Active).ToList();
                    if (ccServiceL.Count != 1)
                    {
                        throw new WorkflowOperationException(MessageCodesCloud.ERR_CLOUD_GET_CLOUD_USER_BY_LOGIN);
                    }
                    ccService = ccServiceL.First();
                }
                var customerInfo = _customerReadModelInterface.GetCustomer(login.Login, anagrafica.IDAnagrafica.ToString());

                //Creazione PATicket
                Ticket ticket = null;
                try
                {
                    var campagnaId = segnalazione.IDTipoSegnalazione;
                    var language = ccService.LanguageCode ?? "EN";
                    var idAnagrafica = anagrafica.IDAnagrafica.ToString();
                    var attaco = _cloudReadModel.GetAbuseTipiAttacco().FirstOrDefault(a => a.IDTipoAttacco == segnalazione.IDTipoAttacco);
                    var desc = attaco == null ? string.Empty : attaco.Descrizione;

                    switch ((Campagna)segnalazione.IDTipoSegnalazione)
                    {
                        case Campagna.ABUSOVM:
                            ticket = _patModelInterface.CreatePATAbusoVM(language, login.Login, idAnagrafica,
                                segnalazione.Ips.First().IPAddress,
                                desc,
                                segnalazione.Username,
                                segnalazione.Login,
                                segnalazione.Dettaglio);
                            break;
                        case Campagna.CHECKORDINE:
                            ticket = _patModelInterface.CreatePATCheckOrdine(language, login.Login, idAnagrafica,
                                segnalazione.OrderId.ToString(),
                                segnalazione.Login);
                            break;
                    }

                    _report.AppendFormat("SUCCESS Created Proactive Ticket '{0}'{1}", ticket.WorkflowID, Environment.NewLine);
                }
                catch (Exception ex)
                {
                    _report.AppendFormat("ERROR Unable to Create Proactive Ticket {0} - Error details: {1}", ex.Message, Environment.NewLine);
                    throw new WorkflowOperationException(MessageCodesNotification.ERR_CREATE_TICKET_FAILED, ex);
                }

                //Save TT ID
                segnalazione.AskmeTicketID = null;
                segnalazione.DataInvioMailAbuso = DateTimeNow;
                //alla fine aggiungo il commento da parte dell'utente di sistema:
                if (MessageCodesNotification.CloudAbuseErrorTest())
                {
                    throw new WorkflowOperationException(MessageCodesNotification.ERR_CLOUDABUSEERRORTEST, "AddComment");
                }
                //AddComment(segnalazione, login, anagrafica, ccService, supportRequestUser);
                _cloudModel.UpdateAbuseCloud(segnalazione);

                _report.Append("Operation completed");

                Result = new DTO.OPAbuseCloudPostSupportRequestResult(AbuseCloudAdapter.ToDTO(segnalazione), _report.ToString());
            }
            catch (Exception ex)
            {
                _report.AppendFormat("ERROR OPAbuseCloudPostSupportRequest. Details: '{0}'{1}{1}", ex.ToString(), Environment.NewLine);
                if (Result == null)
                    Result = new DTO.OPAbuseCloudPostSupportRequestResult(null, _report.ToString());
                else
                    Result.Report = _report.ToString();

                throw new WorkflowOperationException(MessageCodesCloud.ERR_CLOUD_ABUSE_POST_ABUSE_CLOUD_GENERIC, ex);
            }
        }

        //private void AddComment(AbuseCloudModel segnalazione, LoginInfo login,
        //    GetAnagraficaByLoginIdResult anagrafica, CloudComputing ccService,
        //    SupportRequestUser supportRequestUser)
        //{
        //    int askMeCompanyID = ccService.CompanyID.Value;
        //    var customerInfo = _customerReadModelInterface.GetCustomer(login.Login, anagrafica.IDAnagrafica.ToString());
        //    AskMeAbuseTicketTemplateDetails ttDetails = GetAbuseTicketDetails(askMeCompanyID, segnalazione, customerInfo.CommLanguage, string.Empty);
        //    if (ttDetails == null)
        //    {
        //        ttDetails = GetAbuseTicketDetails(askMeCompanyID, segnalazione, string.Empty, string.Empty); //Get default language
        //    }
        //    string descr = ttDetails.Description;
        //    if (!string.IsNullOrEmpty(segnalazione.Dettaglio))
        //    {
        //        descr += "\n\n";
        //        descr += segnalazione.Dettaglio;
        //    }
        //    DTO.PostSupportRequestComment src = new DTO.PostSupportRequestComment()
        //    {
        //        RequestId = segnalazione.AskmeTicketID.Value,
        //        Attachments = new List<DTO.PostSupportRequestFile>(),
        //        Note = descr
        //    };
        //int tmp = supportRequestUser.Id;

        //_askmeModelInterface.AddSuspendedSupportRequestComment(-1, src);
        //_askmeModelInterface.Sospensione(segnalazione.AskmeTicketID.Value,
        //    src.Note, customerInfo.ContactData.Email);

        //_askmeModelInterface.AddSupportRequestComment(-1, src);
        //}

        //private AskMeAbuseTicketTemplateDetails GetAbuseTicketDetails(int companyID, AbuseCloudModel segnalazione, string languageCode, string customType)
        //{
        //    if (string.IsNullOrEmpty(languageCode))
        //    {
        //        languageCode = "default";
        //    }
        //    AskMeAbuseTicketTemplateDetails r = null;
        //    string companyType = companyID == CloudConfig.ArubaCompanyId ? "ARU" : "FrEsCom";
        //    string segnalazioneType = customType;
        //    if (string.IsNullOrEmpty(segnalazioneType))
        //    {
        //        segnalazioneType = ((CloudAbuseTipoSegnalazione)segnalazione.IDTipoSegnalazione).ToString("g");
        //    }

        //    List<AskMeAbuseTickes> list = new List<AskMeAbuseTickes>();

        //    var assembly = Assembly.GetExecutingAssembly();
        //    var resourceName = "Aruba.Workflow.Cloud.Resources.AbusiAskMeBegin.json";

        //    using (Stream stream = assembly.GetManifestResourceStream(resourceName))
        //    {
        //        using (StreamReader reader = new StreamReader(stream))
        //        {
        //            string content = reader.ReadToEnd();
        //            list = JsonConvert.DeserializeObject<List<AskMeAbuseTickes>>(content);
        //        }
        //    }

        //    var templates = list.FirstOrDefault(t => t.TipoRichiesta == segnalazioneType);
        //    if (templates == null)
        //    {
        //        throw new WorkflowOperationException(
        //                MessageCodesNotification.ERR_ASKMEMESSAGEMISSING.AddPar(
        //                    segnalazioneType));
        //    }
        //    if (templates != null)
        //    {
        //        var template = templates.Templates.FirstOrDefault(t => t.Language == languageCode && t.CompanyType == companyType);
        //        if (template == null)
        //        {
        //            template = templates.Templates.FirstOrDefault(t => t.Language == "default" && t.CompanyType == companyType);
        //        }
        //        if (template == null)
        //        {
        //            throw new WorkflowOperationException(
        //                MessageCodesNotification.ERR_ASKMEMESSAGEMISSING.AddPar(
        //                    languageCode + ", " + companyType));
        //        }
        //        if (template != null)
        //            r = template.Details;
        //    }

        //    if (segnalazione != null && r != null)
        //    {
        //        if (segnalazione.OrderId.HasValue)
        //        {
        //            r.Description = r.Description.Replace("@OrderId@", segnalazione.OrderId.Value.ToString());
        //        }
        //        else
        //        {
        //            r.Description = r.Description.Replace("@OrderId@", string.Empty);
        //        }
        //    }
        //    else
        //    {
        //        if (r != null)
        //        {
        //            r.Description = r.Description.Replace("@OrderId@", string.Empty);
        //        }
        //    }
        //    return r;
        //}
    }
}