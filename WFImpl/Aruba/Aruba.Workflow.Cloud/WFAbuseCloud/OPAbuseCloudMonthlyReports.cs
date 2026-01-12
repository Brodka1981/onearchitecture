using System;
using System.Collections.Generic;
using System.Configuration;
using System.Globalization;
using System.Linq;
using System.Text;
using Aruba.Business.DTO;
using Aruba.Business.ReadModel;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.WebApi.Client.Notifications;
using NTF = Aruba.WebApi.Client.Notifications;

namespace Aruba.Workflow.Cloud
{
    public class OPAbuseCloudMonthlyReports : OperationBase<AbuseCloudMonthlyReport, bool, NullWorkflowOperationValidator<AbuseCloudMonthlyReport>>
    {
        public OPAbuseCloudMonthlyReports(AbuseCloudMonthlyReport parameter) : base(parameter)
        {
        }

        public override bool CanReverse => false;

        public override bool CanRetry => true;

        public override void Reverse()
        {

        }

        public override void Run()
        {
            Result = false;
            try
            {
                var openAbuses = new List<AbuseCloudModel>();

                var cloudModelInterface = new TECHNO_CLOUD_ReadModelInterface(UserContext);

                List<AbuseStatiSegnalazioniModel> abuseStauses = cloudModelInterface.GetAbuseStatiSegnalazioni();

                var settings = cloudModelInterface.GetAbuseSettings();

                List<AbuseTipoSegnalazione> abuseTypes = cloudModelInterface.GetAbuseTipiSegnalazione();

                // getting order abuses
                var limitePeriodoRispostaAbuso = settings.SingleOrDefault(x => x.Key == "LimitePeriodoRispostaAbuso");

                var orderPaginatedAbuses = cloudModelInterface.GetAbuseCloud(new GetAbuseCloudRequest()
                {
                    DataCreazione = new DateRange
                    {
                        From = OPAbuseCloudPostSupportRequest.DateTimeNow.AddHours(-Convert.ToInt32(limitePeriodoRispostaAbuso.Value))
                    },
                    IDsTipoSegnalazione = new List<int>
                    {
                        1 // ordine todo: enum, prima definire la label di CheckOrdine non è corretto perchè è un abuso su anagrafica
                    },
                    IDsStatoSegnalazione = new List<int> { 1, 2, 3, 4, 8 },
                    PageNum = 1,
                    PageSize = 10000
                });

                openAbuses.AddRange(orderPaginatedAbuses.Items);

                // getting vm abuses
                var limitePeriodoRispostaDettagliAbuso = settings.SingleOrDefault(x => x.Key == "LimitePeriodoRispostaDettagliAbuso");

                var vmPaginatedAbuses = cloudModelInterface.GetAbuseCloud(new GetAbuseCloudRequest()
                {
                    DataCreazione = new DateRange
                    {
                        From = OPAbuseCloudPostSupportRequest.DateTimeNow.AddHours(-Convert.ToInt32(limitePeriodoRispostaDettagliAbuso.Value))
                    },
                    IDsTipoSegnalazione = new List<int>
                    {
                        2 // ordine todo: enum, prima definire la label di CheckOrdine non è corretto perchè è un abuso su anagrafica
                    },
                    IDsStatoSegnalazione = new List<int> { 1, 2, 3, 4, 8 },
                    PageNum = 1,
                    PageSize = 10000
                });

                openAbuses.AddRange(vmPaginatedAbuses.Items);

                // last month aggregated data
                var today = DateTime.Today;
                var month = new DateTime(today.Year, today.Month, 1);
                //var first = month.AddMonths(-1);
                //var last = month.AddDays(-1);
                var lastMothAbuses = cloudModelInterface.GetAbuseCloud(new GetAbuseCloudRequest()
                {
                    DataCreazione = new DateRange
                    {
                        From = month,
                        To = today
                    },
                    PageNum = 1,
                    PageSize = 10000
                }).Items;


                AbuseCloudReportLastMonthSummary lastMonthReport = new AbuseCloudReportLastMonthSummary();

                lastMonthReport.TotalCountVMAbuse = lastMothAbuses.Count(x => x.IDTipoSegnalazione == 2);

                lastMonthReport.TotalCountOrderAbuse = lastMothAbuses.Count(x => x.IDTipoSegnalazione == 1);

                lastMonthReport.TotalCountPerStatus = lastMothAbuses.GroupBy(x => x.IDStatoSegnalazione).ToDictionary(x => abuseStauses.First(a => a.IDStatoSegnalazione == x.Key).Descrizione, x => x.Count());

                lastMonthReport.TotalCountSuperamentoLimitePeriodoRispostaPerType = lastMothAbuses
                                                                                .Where(x => x.SuperamentoLimitePeriodoRisposta)
                                                                                .GroupBy(x => x.IDTipoSegnalazione)
                                                                                .ToDictionary(x => abuseTypes.First(a => a.IDTipoSegnalazione == x.Key).Descrizione, x => x.Count());

                lastMonthReport.TotalCountPerOperatorAndType = lastMothAbuses
                    .GroupBy(x => new {x.Operatore, x.IDTipoSegnalazione})
                    .Select(x => new TotalCountPerOperatorAndType
                    {
                        Operatore = x.Key.Operatore,
                        IdTipoSegnalazione = x.Key.IDTipoSegnalazione,
                        TipoSegnalazione = abuseTypes.First(a => a.IDTipoSegnalazione == x.Key.IDTipoSegnalazione).Descrizione,
                        SegnalazioniCreate = x.Count()
                    }).ToList();

                lastMonthReport.TotalCountPerType = cloudModelInterface.GetTotalCountPerType()
                    .Select(tpt => 
                    new TotalCountPerType() 
                    { 
                        StatoSegnalazione = tpt.StatoSegnalazione, 
                        TipoAttacco = tpt.TipoAttacco, 
                        Totali = tpt.Totali.Value
                    }).ToList();

                lastMonthReport.TotalCountPerOperatorAndType.ForEach(e =>
                    {
                        e.SegnalazioniChiuse = lastMothAbuses.Count(x =>
                            x.Operatore == e.Operatore && x.IDTipoSegnalazione == e.IdTipoSegnalazione &&
                            x.DataCancellazione.HasValue);
                    });

                if (MessageCodesNotification.CloudAbuseErrorTest())
                {
                    throw new WorkflowOperationException(MessageCodesNotification.ERR_CLOUDABUSEERRORTEST, "SendNotification");
                }

                NTF.NotificationsCaller.SendNotification(
                    NTF.ServiceTypes.CLOUD,
                    NTF.NotificationTypes.AbusiReportGeneraleMensile,
                    recipients:
                        ConfigurationManager.AppSettings["AbusiReportGeneraleMensile_to_recepients"]
                        .Split(';')
                        .Select(x => new Recipient(x.Trim(), AddressTypes.Mail))
                        .ToList()
                    ,    
                    /* indirizzo email e/o numero di telefono */
                    parameters: new List<NTF.Parameter>() 	/* Parametri della notifica */
                    {
                        new NTF.Parameter("CURRENTMONTH", OPAbuseCloudPostSupportRequest.DateTimeNow.ToString("MMMM", new CultureInfo("it-IT"))),
                        new NTF.Parameter("TOTALCOUNTPERSTATUS", lastMonthReport.TotalCountPerStatus.Select(x =>
                            new {
                                DESCRIPTION = x.Value.ToString(),
                                ID = x.Key.ToString()
                            }).ToArray()
                        ),
                        new NTF.Parameter("TOTALCOUNTVMABUSE", lastMonthReport.TotalCountVMAbuse.ToString()),
                        new NTF.Parameter("TOTALCOUNTORDER", lastMonthReport.TotalCountOrderAbuse.ToString()),
                        new NTF.Parameter("TOTALCOUNTORDERSUPERAMENTOLIMITEPERIODORISPOSTA"
                            , lastMonthReport.TotalCountSuperamentoLimitePeriodoRispostaPerType.ContainsKey("1")? lastMonthReport.TotalCountSuperamentoLimitePeriodoRispostaPerType["1"].ToString() : "0" ),
                        new NTF.Parameter("TOTALCOUNTVMSUPERAMENTOLIMITEPERIODORISPOSTA", lastMonthReport.TotalCountSuperamentoLimitePeriodoRispostaPerType.ContainsKey("2")? lastMonthReport.TotalCountSuperamentoLimitePeriodoRispostaPerType["1"].ToString() : "0" ),
                        new NTF.Parameter("TOTALCOUNTPERTYPE", lastMonthReport.TotalCountPerType.Select(x =>
                            new {
                                STATOSEGNALAZIONE = x.StatoSegnalazione,
                                TIPOATTACCO = x.TipoAttacco,
                                TOTALI = x.Totali
                            }).ToArray()
                        ),
                    },
                    languageIsoCode: "it",  /* lingua del template */
                    additionalInfo: new NTF.AdditionalInfo  /* informazioni aggiuntive a fini di ricerca (opzionali) */
                    {
                        UniqueContextCode = OPAbuseCloudPostSupportRequest.DateTimeNow.ToString($"AbusiReportGeneraleMensile_{new DateTime(today.Year, today.Month, 1).AddMonths(-1):MMyyyyy}")  /* generalmente usato nei WorkFlow di reminder */
                    },
                    customInfo: null 	/* oggetto generico con info non previste negli AdditionalInfo (opzionale) */
                    //, attachments: new List<Guid>()
                    //{
                    //    NTF.NotificationsCaller.UploadTempAttachment()
                    //}
                );

                NTF.NotificationsCaller.SendNotification(
                    NTF.ServiceTypes.CLOUD,
                    NTF.NotificationTypes.AbusiReportOperatoriMensile,
                    recipients: ConfigurationManager.AppSettings["AbusiReportOperatoriMensile_to_recepients"]
                        .Split(';')
                        .Select(x => new Recipient(x.Trim(), AddressTypes.Mail))
                        .ToList(),
                    parameters: new List<NTF.Parameter>() 	/* Parametri della notifica */
                    {
                        new NTF.Parameter("CURRENTMONTH", OPAbuseCloudPostSupportRequest.DateTimeNow.ToString("MMMM", new CultureInfo("It-it"))),
                        new NTF.Parameter("SUMMARY", lastMonthReport.TotalCountPerOperatorAndType.Select(x => new
                        {
                            ABUSETYPEDESCRIPTION = x.TipoSegnalazione,
                            OPERATOR = x.Operatore,
                            TOTALCLOSED = x.SegnalazioniChiuse,
                            TOTALCREATED = x.SegnalazioniCreate
                        }).ToList())
                    },
                    languageIsoCode: "it",  /* lingua del template */
                    additionalInfo: new NTF.AdditionalInfo  /* informazioni aggiuntive a fini di ricerca (opzionali) */
                    {
                        UniqueContextCode = OPAbuseCloudPostSupportRequest.DateTimeNow.ToString($"AbusiReportOperatoriMensile_{new DateTime(today.Year, today.Month, 1).AddMonths(-1):MMyyyyy}")  /* generalmente usato nei WorkFlow di reminder */
                    },
                    customInfo: null 	/* oggetto generico con info non previste negli AdditionalInfo (opzionale) */
                );



                StringBuilder sb = new StringBuilder();

                BuildOpenAbusesReport(sb, openAbuses, abuseTypes, abuseStauses);




                NTF.NotificationsCaller.SendNotification(
                    NTF.ServiceTypes.CLOUD,
                    NTF.NotificationTypes.AbusiReportDaChiudereMensile,
                    recipients: ConfigurationManager.AppSettings["AbusiReportDaChiudereMensile_to_recepients"]
                        .Split(';')
                        .Select(x => new Recipient(x.Trim(), AddressTypes.Mail))
                        .ToList(),
                    parameters: new List<NTF.Parameter>() 	/* Parametri della notifica */
                    {
                        new NTF.Parameter("CURRENTMONTH", OPAbuseCloudPostSupportRequest.DateTimeNow.ToString("MMMM", new CultureInfo("It-it")))
                    },
                    languageIsoCode: "it",  /* lingua del template */
                    additionalInfo: new NTF.AdditionalInfo  /* informazioni aggiuntive a fini di ricerca (opzionali) */
                    {
                        UniqueContextCode = OPAbuseCloudPostSupportRequest.DateTimeNow.ToString($"AbusiReportDaChiudereMensile_{new DateTime(today.Year, today.Month, 1).AddMonths(-1):MMyyyyy}")  /* generalmente usato nei WorkFlow di reminder */
                    },
                    customInfo: null    /* oggetto generico con info non previste negli AdditionalInfo (opzionale) */
                    , attachments: new List<Guid>()
                    {
                        NTF.NotificationsCaller.UploadTempAttachment(System.Text.Encoding.UTF8.GetBytes(sb.ToString()), $"AbusiReportDaChiudereMensile_{new DateTime(today.Year, today.Month, 1).AddMonths(-1):MMyyyyy}.csv")
                    }

                );

                Result = true;
            }
            catch (WorkflowOperationException wex)
            {
                throw wex;
            }
            catch (Exception e)
            {
                throw new WorkflowOperationException(MessageCodesCloud.ERR_CLOUD_ABUSE_GENERIC)
                {
                    SystemException = e
                };
            }
        }

        private void WritePropertyToCsv(StringBuilder sb, string value, bool first, bool last)
        {
            if (!value.Contains('\"'))
            {
                if (!first)
                    sb.Append(';');

                sb.Append(value);

                if (last)
                    sb.AppendLine();
            }
            else
            {
                if (!first)
                    sb.Append(";\"");
                else
                    sb.Append('\"');

                sb.Append(value.Replace("\"", "\"\""));

                if (last)
                    sb.AppendLine("\"");
                else
                    sb.Append('\"');
            }
        }

        /// <summary>
        /// simplest csv builder implementation, replace with the one developed for onearch when available
        /// </summary>
        /// <param name="sb"></param>
        /// <param name="openAbuses"></param>
        /// <param name="abuseTypes"></param>
        /// <param name="abuseStauses"></param>
        public void BuildOpenAbusesReport(StringBuilder sb, List<AbuseCloudModel> openAbuses, List<AbuseTipoSegnalazione> abuseTypes, List<AbuseStatiSegnalazioniModel> abuseStauses)
        {
            WritePropertyToCsv(sb, "DataCreazione", true, false);
            WritePropertyToCsv(sb, "AIdPAdminService", false, false);
            WritePropertyToCsv(sb, "AbuseTipoAttacco", false, false);
            WritePropertyToCsv(sb, "Emergency", false, false);
            WritePropertyToCsv(sb, "Note", false, false);
            WritePropertyToCsv(sb, "Username", false, false);
            WritePropertyToCsv(sb, "Login", false, false);
            WritePropertyToCsv(sb, "VirtualMachineName", false, false);
            WritePropertyToCsv(sb, "Nome", false, false);
            WritePropertyToCsv(sb, "Cognome", false, false);
            WritePropertyToCsv(sb, "RegioneSociale", false, false);
            WritePropertyToCsv(sb, "Email", false, false);
            WritePropertyToCsv(sb, "Telefono", false, false);
            WritePropertyToCsv(sb, "StatoSegnalazione", false, false);
            WritePropertyToCsv(sb, "DataComunicazioneAbuso", false, false);
            WritePropertyToCsv(sb, "DataRispostaCliente", false, false);
            //WritePropertyToCsv(sb, "DataComunicazioneDettaglioAbuso", false, false);
            //WritePropertyToCsv(sb, "DataRispostaClienteDettaglio", false, false);
            WritePropertyToCsv(sb, "SuperamentoLimitePeriodoRisposta", false, false);
            WritePropertyToCsv(sb, "Operatore", false, true);

            openAbuses.ForEach(x =>
            {
                WritePropertyToCsv(sb, x.DataCreazione.ToString("dd/MM/yyyy", new CultureInfo("It-it")), true, false);
                WritePropertyToCsv(sb, x.Ips != null ? string.Join<AbuseIPAddressModel>(", ", x.Ips.ToArray()) : "", false, false);
                WritePropertyToCsv(sb, abuseTypes.SingleOrDefault(a => a.IDTipoSegnalazione == x.IDTipoSegnalazione)?.Descrizione, false, false);
                WritePropertyToCsv(sb, x.Emergency ? "si" : "no", false, false);
                WritePropertyToCsv(sb, x.Dettaglio, false, false);
                WritePropertyToCsv(sb, x.Username, false, false);
                WritePropertyToCsv(sb, x.Login, false, false);
                WritePropertyToCsv(sb, x.Ips != null ? string.Join(", ", x.Ips.Select(ip => ip.VMUniqueName).ToArray()) : "", false, false);
                WritePropertyToCsv(sb, x.DettagliAnagrafica != null && x.DettagliAnagrafica.Nome != null ? x.DettagliAnagrafica.Nome : "", false, false);
                WritePropertyToCsv(sb, x.DettagliAnagrafica != null && x.DettagliAnagrafica.Cognome != null ? x.DettagliAnagrafica.Cognome : "", false, false);
                WritePropertyToCsv(sb, x.DettagliAnagrafica != null && x.DettagliAnagrafica.RagioneSociale != null ? x.DettagliAnagrafica.RagioneSociale : "", false, false);
                WritePropertyToCsv(sb, x.DettagliAnagrafica != null && x.DettagliAnagrafica.Email != null ? x.DettagliAnagrafica.Email : "", false, false);
                WritePropertyToCsv(sb, x.DettagliAnagrafica != null && x.DettagliAnagrafica.NumeroCellulare != null ? x.DettagliAnagrafica.NumeroCellulare : "", false, false);
                WritePropertyToCsv(sb, abuseStauses.SingleOrDefault(a => a.IDStatoSegnalazione == x.IDStatoSegnalazione)?.Descrizione, false, false);
                WritePropertyToCsv(sb, x.DataInvioMailAbuso?.ToString("dd/MM/yyyy", new CultureInfo("It-it")) ?? "", false, false);
                WritePropertyToCsv(sb, x.DataRispostaAbuso?.ToString("dd/MM/yyyy", new CultureInfo("It-it")) ?? "", false, false);
                //WritePropertyToCsv(sb, x.DataInvioMailDettagliAbuso?.ToString("dd/MM/yyyy", new CultureInfo("It-it")) ?? "", false, false);
                //WritePropertyToCsv(sb, x.DataRispostaDettagliAbuso?.ToString("dd/MM/yyyy", new CultureInfo("It-it")) ?? "", false, false);
                WritePropertyToCsv(sb, x.SuperamentoLimitePeriodoRisposta ? "si" : "no", false, false);
                WritePropertyToCsv(sb, x.Operatore, false, true);
            });
        }

    }

    public class AbuseCloudReportLastMonthSummary
    {
        public int TotalCountVMAbuse { get; set; }
        public int TotalCountOrderAbuse { get; set; }
        public Dictionary<string, int> TotalCountPerStatus { get; set; }
        public Dictionary<string, int> TotalCountSuperamentoLimitePeriodoRispostaPerType { get; set; }
        public List<TotalCountPerOperatorAndType> TotalCountPerOperatorAndType { get; set; }
        public List<TotalCountPerType> TotalCountPerType { get; set; }
    }

    public class TotalCountPerType
    {
        public string TipoAttacco { get; set; }
        public string StatoSegnalazione { get; set; }
        public int Totali { get; set; }
    }

    public class TotalCountPerOperatorAndType
    {
        public string Operatore { get; set; }
        public int IdTipoSegnalazione { get; set; }
        public string TipoSegnalazione { get; set; }
        public int SegnalazioniCreate { get; set; }
        public int SegnalazioniChiuse { get; set; }
    }

}