using System;
using System.Collections.Generic;
using System.Linq;
using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.Interfaces.ReadModel.Aruba.Business.ReadModel;
using DTO = Aruba.Business.DTO;
using RM = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Cloud
{
    public class OPCheckCommitments :
        OperationBase<DTO.CheckCommitments, RM.CheckCommitmentsResult, NullWorkflowOperationValidator<DTO.CheckCommitments>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return true; } }

        const string STATE_KEY = "CHECK_COMMITMENTS";
        const string COMPANY_SETTINGS_TEMPLATES_KEY = "WFCheckCommitments.InsertPlatformNews.Templates";
        const int DEFAULT_BATCH_SIZE = 10;
        const int FLEXIBLE_CONTRACT_STATUS_ACTIVE = 2;
        const int COMPANY_SETTINGS_STATUS_ACTIVE = 1;

        public OPCheckCommitments(DTO.CheckCommitments parameter) : base(parameter) { }

        public override void Run()
        {
            Result = new RM.CheckCommitmentsResult() { Success = true };

            var rmi = new TECHNO_CLOUD_ReadModelInterface(UserContext);
            var mi = new TECHNO_CLOUD_ModelInterface(UserContext);
            var serviceManager = new ServiceReferences.ServiceManager();

            var count = 0u;
            var batchSize = Parameter.BatchSize ?? DEFAULT_BATCH_SIZE;
            var exceptions = new List<Exception>();

            using (var cloudState = CloudStateManager.BeginWork(STATE_KEY, ParentWorkflow?.Message?.MessageId, forceRun: true))
            {
                for (var page = 1; ; page++)
                {
                    var flexibleContractsPageResult = rmi.GetFlexibleContracts(batchSize, page, null, null, null, null, null, null, FLEXIBLE_CONTRACT_STATUS_ACTIVE, null, null, null);
                    var flexibleContracts = flexibleContractsPageResult.Items;
                    if (!flexibleContracts.Any())
                        break;

                    foreach (var fc in flexibleContracts)
                    {
                        try
                        {
                            cloudState.SetInfoMessage($"CheckCommitments: {(++count).ToString()} / {flexibleContractsPageResult.TotalItems}");

                            if (fc.MonthlyCommitment == null)
                                continue;

                            var templatesJson = rmi.GetCloudCompanySetting(fc.CompanyID.Value, COMPANY_SETTINGS_TEMPLATES_KEY, COMPANY_SETTINGS_STATUS_ACTIVE);
                            var templates = JsonSerializer.StringToObject<TemplateSetting>(templatesJson);

                            using (var wsAdmin = serviceManager.GetWsAdminServiceByCompany(fc.CompanyID.Value))
                            {
                                var res = wsAdmin.GetUserMonthlyProjection(fc.UserID.Value);
                                if (!res.Success)
                                    throw new Exception($"GetUserMonthlyProjection Error. Code: {res.ResultCode} Msg: {res.ResultMessage}");

                                var monthlyProjection = res.Value.Total;

                                mi.UpdateFlexibleContractProjection(fc.FlexibleContractID, monthlyProjection);

                                TemplateData template = null;
                                if (monthlyProjection < fc.MonthlyCommitment)
                                {
                                    template = templates.GetKO(fc.CommLanguage, monthlyProjection, fc.MonthlyCommitment.Value);
                                }
                                else if (fc.MonthlyProjection < fc.MonthlyCommitment && monthlyProjection >= fc.MonthlyCommitment)
                                {
                                    template = templates.GetOK(fc.CommLanguage, monthlyProjection, fc.MonthlyCommitment.Value);
                                }

                                if (template != null)
                                {
                                    var newsRes =
                                        wsAdmin.InsertPlatformNews(DateTime.Now.Date, DateTime.Now.Date.AddMonths(6),
                                            ServiceReferences.WsAdminService.AdminPlatformNewsPriority.High,
                                            ServiceReferences.WsAdminService.AdminPlatformNewsCategory.Alert,
                                            template.Language,
                                            template.Template,
                                            null, fc.UserID, fc.CompanyID);

                                    if (!newsRes.Success)
                                        throw new Exception($"InsertPlatformNews Error. Code: {res.ResultCode} Msg: {res.ResultMessage}");
                                }

                            }
                        }
                        catch (Exception ex)
                        {
                            exceptions.Add(ex);
                        }
                    }

                    cloudState.UpdateLastSyncDate(DateTime.UtcNow);
                }

                if (exceptions.Any())
                {
                    cloudState.SetError(new AggregateException(exceptions));
                }
            }
        }


        public override void Reverse()
        { }

        #region Templates DTO

        class TemplateSetting
        {
            const string FALLBACK_LNG = "it";

            public TemplateData[] CheckCommitmentKO { get; set; }
            public TemplateData[] CheckCommitmentOK { get; set; }

            public TemplateData GetKO(string language, decimal projection, decimal commitment)
            {
                language = language ?? FALLBACK_LNG;
                var template = CheckCommitmentKO.SingleOrDefault(x => x.Language == language) ??
                    CheckCommitmentKO.Single(x => x.Language == FALLBACK_LNG);
                return new TemplateData
                {
                    Language = template.Language,
                    Template = template.Template.Replace("{MonthlyProjection}", projection.ToString("N2")).Replace("{MonthlyCommitment}", commitment.ToString("N2"))
                };
            }

            public TemplateData GetOK(string language, decimal projection, decimal commitment)
            {
                language = language ?? FALLBACK_LNG;
                var template = CheckCommitmentOK.SingleOrDefault(x => x.Language == language) ??
                    CheckCommitmentOK.Single(x => x.Language == FALLBACK_LNG);
                return new TemplateData
                {
                    Language = template.Language,
                    Template = template.Template.Replace("{MonthlyProjection}", projection.ToString("N2")).Replace("{MonthlyCommitment}", commitment.ToString("N2"))
                };
            }
        }

        class TemplateData
        {
            public string Language { get; set; }
            public string Template { get; set; }
        }

        #endregion
    }
}
