using Aruba.Config.Validation;
using Aruba.Interfaces.Common;
using Aruba.Interfaces.Notifications.Model.TemplateParser.Nodes;
using Aruba.Interfaces.ReadModel;
using Microsoft.Ajax.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web;
using DTO = Aruba.Business.DTO;
using NTF = Aruba.WebApi.Client.Notifications;
using NTFInterfaceModel = Aruba.Interfaces.Notifications.Model;
using NTFModel = Aruba.Business.Notifications.Model;
using ReadModel = Aruba.Business.ReadModel;
using RM = Aruba.Business.Notifications.Model.ReadModel;

namespace Aruba.WebApi.DcService.Controllers.LicensePlesk
{
    public class LicensePleskNotificationHelper
    {
        private readonly NTFInterfaceModel.NOTIFICATIONV2_ReadModelInterface ntfReadModelInterface;
        private readonly NTFInterfaceModel.NOTIFICATIONV2_ModelInterface ntfModelInterface;
        private readonly TECHNO_PLESK_ReadModelInterface readModelInterface;
          

        private LicensePleskNotificationHelper(NTFInterfaceModel.NOTIFICATIONV2_ReadModelInterface ntfReadModelInterface, NTFInterfaceModel.NOTIFICATIONV2_ModelInterface ntfModelInterface, TECHNO_PLESK_ReadModelInterface readModelInterface)
        {
            this.ntfReadModelInterface = ntfReadModelInterface;
            this.ntfModelInterface = ntfModelInterface;
            this.readModelInterface = readModelInterface;

        }

        static public LicensePleskNotificationHelper Create(UserContext userContext)
        {
            return new LicensePleskNotificationHelper(new NTFInterfaceModel.NOTIFICATIONV2_ReadModelInterface(userContext), new NTFInterfaceModel.NOTIFICATIONV2_ModelInterface(userContext), new TECHNO_PLESK_ReadModelInterface(userContext));
        }
        
        public ReadModel.PleskLicensesNotificationTemplateInfoResult GetNotificationTemplateLicenzePlesk(string TabServizio, int? IDServizio, int? IDOrdine, int? IDLicenzaMadre, string CodiceLicenza, string EmailCliente, bool parseTag)
        {
            var technoReadModel = new TECHNO_COMM_ReadModelInterface(null);
            var custReadModel = new CUST_ReadModelInterface(null);
            
            ReadModel.PleskLicensesNotificationTemplateInfoResult details = new ReadModel.PleskLicensesNotificationTemplateInfoResult();
            var deliveryChannels = NTFModel.DeliveryProvider.DeliveryChannels.Email;
            int defaultLanguageID = NTFModel.Common.NotificationLanguagesConstants.DefaultLanguageId;
            string customerCommLanguage = null;

            const string defaultLanguageIsoCode = "it";
            //const string defaultIsoCode = "IT";
            //int languageID = 1;

            List<string> arrLanguage = new List<string> { defaultLanguageIsoCode };
            List<RM.Language> languages = new List<RM.Language>();
            RM.Notification templateInfo = new RM.Notification();
            RM.NotificationTemplate template = new RM.NotificationTemplate();
            RM.MasterTemplateDetails masterTemplate = new RM.MasterTemplateDetails();
            IEnumerable<string> snippetsNames = null;
            Dictionary<string, string> snippets = new Dictionary<string, string>();
            List<RM.Parameter> parameterList = new List<RM.Parameter>();
            List<ArrayParameter> arrayParameterList = new List<ArrayParameter>();
            string templateTitle;
            string templateContent;
            
            List <NTF.Parameter> ntfParameters = new List<NTF.Parameter>();   /* Parametri della notifica */
            List<DetailLicense> listAddon = new List<DetailLicense>();
            List<DetailLicense> emptyAddon = new List<DetailLicense>();
            List<RM.NotificationParameter> parameters = new List<RM.NotificationParameter>();
            //VALORIZZO I PARAMETRI
            int notificationId = -1;
            int masterTemplateID = -1;
            NTF.ServiceTypes serviceType = NTF.ServiceTypes.DCSERVICE;
            NTF.NotificationTypes notificationType = NTF.NotificationTypes.AttivaLicenzePleskSD;

            List<ReadModel.PleskLicenseDetails> licenseDetail = new List<ReadModel.PleskLicenseDetails>();
            languages = ntfModelInterface.GetLanguages();

            //retrieving customer info:
            var orderInfo = technoReadModel.GetOrderDetail(IDOrdine.Value);
            if (orderInfo != null)
            {
                var customerInfo = custReadModel.GetAnagraficaByIDAnagrafica((int)orderInfo.IDAnagrafica.Value);
                if (customerInfo != null)
                {
                    customerCommLanguage = customerInfo.CommLanguage;
                }
            }

            try
            {
                notificationId = templateInfo.NotificationID;
                var customerLanguage = languages.FirstOrDefault(l => l.IsoCode == customerCommLanguage);

                try
                {
                    if(customerLanguage != null)
                    {
                        template = ntfModelInterface.GetNotificationTemplate(notificationId, customerLanguage.LanguageID, (int)deliveryChannels);
                        if (!arrLanguage.Contains(customerCommLanguage))
                        {
                            arrLanguage.Add(customerCommLanguage);
                        }
                    }
                    else
                    {
                        template = ntfModelInterface.GetNotificationTemplate(notificationId, defaultLanguageID, (int)deliveryChannels);
                    }
                }
                catch 
                {
                    template = ntfModelInterface.GetNotificationTemplate(notificationId, defaultLanguageID, (int)deliveryChannels);
                }

                //languageID = (languages.FirstOrDefault(l => l.IsoCode == languageIsoCode)?.LanguageID).GetValueOrDefault(NTFModel.Common.NotificationLanguagesConstants.DefaultLanguageId);
                templateInfo = ntfModelInterface.GetNotificationByCode(serviceType.ToString(), notificationType.ToString());
                masterTemplateID = template.MasterTemplateID.GetValueOrDefault(-1);
                masterTemplate = ntfModelInterface.GetMasterTemplate(masterTemplateId: masterTemplateID);
                parameterList = ntfModelInterface.GetParameters(notificationId);
                if (parameterList.Any(p=> (NTFModel.Enums.ParameterTypes)p.ParameterTypeID== NTFModel.Enums.ParameterTypes.Array))
                {
                    foreach (var notificationParam in parameterList.Where(p => (NTFModel.Enums.ParameterTypes)p.ParameterTypeID == NTFModel.Enums.ParameterTypes.Array))
                    {
                        var itemsList = parameterList.Where(x => x.ParameterName.StartsWith(notificationParam.ParameterName + '.')).ToList<RM.Parameter>();
                        arrayParameterList.Add(new ArrayParameter()
                        {
                            ParameterName = notificationParam.ParameterName,
                            items= itemsList
                        });                       
                    }                
                }
               
                emptyAddon.Add(new DetailLicense()
                {
                    IDLicenza = 0,
                    CodiceLicenza = string.Empty,
                    CodiceAttivazione = string.Empty,
                    IDLicenzaMadre = 0,
                    DescrizioneLicenza = string.Empty
                });

                if (parseTag) {
                    licenseDetail = readModelInterface.GetInfoChildPleskLicense(CodiceLicenza, IDLicenzaMadre);

                    if (licenseDetail != null || licenseDetail.Count>0)
                    {
                       
                        foreach (var license in licenseDetail)
                        {

                            if (license.IDLicenzaMadre.GetValueOrDefault(0) > 0)
                            {
                                DetailLicense AddOn = new DetailLicense();
                                AddOn.IDLicenza = license.IDLicenza;
                                AddOn.CodiceLicenza = license.CodiceLicenza;
                                AddOn.CodiceAttivazione = license.CodiceAttivazione;
                                AddOn.IDLicenzaMadre = license.IDLicenzaMadre;
                                AddOn.DescrizioneLicenza = license.DescrizioneLicenza;

                                listAddon.Add(AddOn);
                            }
                            else
                            {
                                ntfParameters.Add(new NTF.Parameter("CODICEATTIVAZIONEPLESK", license.CodiceAttivazione));
                                ntfParameters.Add(new NTF.Parameter("DESCRIZIONEPLESK", license.DescrizioneLicenza));
                                ntfParameters.Add(new NTF.Parameter("IDORDINE", IDOrdine));
                                ntfParameters.Add(new NTF.Parameter("NUMLICENZAPLESK", license.CodiceLicenza));
                               
                            }
                        }
                        ntfParameters.Add(new NTF.Parameter("EXISTADDON", (listAddon.Count > 0 ? 1 : 0)));

                        if (listAddon.Count > 0)
                        {

                            ntfParameters.Add(new NTF.Parameter("ADDON", listAddon.Select(x => new
                            {
                                NOMEADDON = x.DescrizioneLicenza,
                                LICENZAADDON = x.CodiceLicenza,
                                CODICEATTIVAZIONEADDON = x.CodiceAttivazione
                            }).ToList()));
                        }
                        else
                        {
                            ntfParameters.Add(new NTF.Parameter("ADDON", emptyAddon.Select(x => new
                            {
                                NOMEADDON = x.DescrizioneLicenza,
                                LICENZAADDON = x.CodiceLicenza,
                                CODICEATTIVAZIONEADDON = x.CodiceAttivazione
                            }).ToList()));

                            //DetailLicense
                        }
                    }
                }
                else
                {
                    foreach (var notificationParam in parameterList)
                    {
                        /*
                         * se esiste un parametro array 
                         * il tipo contenuto è in notificationParam.ParameterName 
                        */
                        bool isItemArray = false;
                        if(arrayParameterList.Any(p=> notificationParam.ParameterName.StartsWith(p.ParameterName + '.'))){
                            isItemArray = true;
                        }

                        if (!isItemArray)
                        {
                            switch ((NTFModel.Enums.ParameterTypes)notificationParam.ParameterTypeID)
                            {
                                case NTFModel.Enums.ParameterTypes.String:
                                case NTFModel.Enums.ParameterTypes.Section:
                                    ntfParameters.Add(new NTF.Parameter(notificationParam.ParameterName, notificationParam.ParameterName));
                                    break;
                                case NTFModel.Enums.ParameterTypes.Int:
                                case NTFModel.Enums.ParameterTypes.Decimal:
                                    ntfParameters.Add(new NTF.Parameter(notificationParam.ParameterName, 0));
                                    break;
                                case NTFModel.Enums.ParameterTypes.DateTime:
                                    ntfParameters.Add(new NTF.Parameter(notificationParam.ParameterName, DateTime.Now));
                                    break;
                                case NTFModel.Enums.ParameterTypes.Array:
                                    ArrayParameter arrayParam = arrayParameterList.FirstOrDefault(x => x.ParameterName == notificationParam.ParameterName);
                                    /*System.Collections.IDictionary itemsOfArray=new Dictionary<string,string>();
                                   foreach(var item in arrayParam.items)
                                    {
                                        itemsOfArray.Add(item.ParameterName.Split('.')[1], item.ParameterName);
                                     
                                    }
                                    */
                                    System.Collections.IDictionary itemsOfArray = itemsOfArray = arrayParam.items.ToDictionary(item => item.ParameterName.Split('.')[1], item => item.ParameterName);
                                    var itemsSerialized = Newtonsoft.Json.JsonConvert.SerializeObject(itemsOfArray);
                                    ntfParameters.Add(new NTF.Parameter(notificationParam.ParameterName, itemsSerialized));
                                    /*ntfParameters.Add(new NTF.Parameter("ADDON", emptyAddon.Select(x => new
                                    {
                                        NOMEADDON = x.DescrizioneLicenza,
                                        LICENZAADDON = x.CodiceLicenza,
                                        CODICEATTIVAZIONEADDON = x.CodiceAttivazione
                                    }).ToList()));
                                    */
                                    break;
                                default:
                                    // code block
                                    break;
                            }
                        }
                    }
                    //empty parameters
                }

                foreach (var notificationParam in parameterList)
                {
                    parameters.Add(
                        new NTFModel.ReadModel.NotificationParameter
                        {
                            ParameterName = notificationParam.ParameterName,
                            ParameterTypeID = notificationParam.ParameterTypeID,
                            ToObfuscate = notificationParam.ToObfuscate,
                            ParameterValue =  (ntfParameters.FirstOrDefault(p => p.ParameterName==notificationParam.ParameterName)?.ParameterValue)
                    });
                }

                snippetsNames = NTFInterfaceModel.Extensions.SnippetsParser.GetSnippetsNamesFromText(template.TemplateContent);
                snippets = snippetsNames.Distinct().ToDictionary(keySelector: name => name, elementSelector: name => ntfModelInterface.GetSnippetsByName(new string[] { name }).First().Snippet);

                templateTitle =
                    RenderNotificationTemplate(template.TemplateTitle,
                    parameters,
                    snippets,
                    preferredCultureIsoCode: customerCommLanguage,
                    cultureIsoCodes: arrLanguage);
                var notRenderedTemplateContent = template.TemplateContent;
                if (masterTemplateID > 0)
                {
                    notRenderedTemplateContent= masterTemplate.TemplateContent.Replace("{CONTENT}", template.TemplateContent);
                }
                templateContent =
                    RenderNotificationTemplate(notRenderedTemplateContent,
                        parameters,
                        snippets,
                        preferredCultureIsoCode: customerCommLanguage,
                        cultureIsoCodes: arrLanguage);


                details = new ReadModel.PleskLicensesNotificationTemplateInfoResult {
                    NotificationID = notificationId,
                    LanguageID = template.LanguageID,
                    ChannelID = template.ChannelID,
                    TemplateTitle = templateTitle,
                    TemplateContent = templateContent,
                    MailFormat = ReadModel.Enums.MailFormat.Html,
                    NotificationTemplateAttachments = new List<ReadModel.NotificationTemplateAttachment>(),
                    MasterTemplateID = masterTemplateID,
                    WrongParameters =false,
                    WrongResources =false,
                    WrongSnippets =false
            };
                

                
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message,ex.InnerException);

            }
            return details;
        }
       
        protected string RenderNotificationTemplate(string template,IList<RM.NotificationParameter> parameters = null,IDictionary<string, string> snippets = null,string preferredCultureIsoCode = null,IEnumerable<string> cultureIsoCodes = null,NTFInterfaceModel.TemplateParser.Visitors.Rendering.EscapeKind escapeKind = NTFInterfaceModel.TemplateParser.Visitors.Rendering.EscapeKind.None)
        {
            var root = BuildTemplateTree(template);
            return RenderNotificationTemplate(root, parameters, snippets,preferredCultureIsoCode, cultureIsoCodes, escapeKind);
        }
        protected string RenderNotificationTemplate(TreeNode root,
            IList<RM.NotificationParameter> parameters = null,
            IDictionary<string, string> snippets = null,
            string preferredCultureIsoCode = null,
            IEnumerable<string> cultureIsoCodes = null,
            NTFInterfaceModel.TemplateParser.Visitors.Rendering.EscapeKind escapeKind = NTFInterfaceModel.TemplateParser.Visitors.Rendering.EscapeKind.None)
        {
            var sb = new StringBuilder();
            var renderingContext = new NTFInterfaceModel.TemplateParser.Visitors.Rendering.RenderingContext(
                parameters,
                snippets,
                output: new NTFInterfaceModel.TemplateParser.Visitors.Rendering.Output.StringBuilderRenderingOutput(sb),
                parameterConverter: new NTFInterfaceModel.TemplateParser.Visitors.Rendering.DefaultParameterConverter()
            );
            renderingContext.ValueCastingIssuesAsError = true;
            renderingContext.PreferredCultureIsoCode = preferredCultureIsoCode;
            renderingContext.CulturesIsoCodes = cultureIsoCodes;
            renderingContext.EscapeKind = escapeKind;
            renderingContext.ParameterFormatter = new NTFInterfaceModel.TemplateParser.Visitors.Rendering.DefaultParameterFormatter(renderingContext);

            var renderer = new NTFInterfaceModel.TemplateParser.Visitors.Rendering.RenderingVisitor(renderingContext,
                renderObfustacatedParametersValues: true);
            root.Accept(renderingContext, renderer);
            return sb.ToString();
        }
        protected NTFInterfaceModel.TemplateParser.Nodes.TreeNode BuildTemplateTree(string template)
        {
            var parsingContext = NTFInterfaceModel.TemplateParser.ParsingContext.New()
                .AddAllKnownParsers()
                .WithDefaultLastChanceParsers()
                .Build();
            var templateReader = new NTFInterfaceModel.TemplateParser.TemplateReader(parsingContext, template);
            
            return templateReader.BuildTemplateTree();
        }
        class DetailLicense
        {
            public int IDLicenza { get; set; }
            public string CodiceLicenza { get; set; }
            public string CodiceAttivazione { get; set; } = string.Empty;
            public int? IDLicenzaMadre { get; set; }
            public string DescrizioneLicenza { get; set; }

        }
        class ArrayParameter
        {
            public string ParameterName { get; set; }
            public List<RM.Parameter> items { get; set; }

        }
    }
}