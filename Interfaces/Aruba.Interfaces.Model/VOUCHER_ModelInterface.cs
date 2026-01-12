using Aruba.Business.DTO.Voucher;
using Aruba.Business.ReadModel.Voucher;
using Aruba.Interfaces.Common;
using Aruba.Interfaces.ReadModel;
using Aruba.Managment.DAL.FullDAL;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data.Entity.Core.Objects;
using System.Linq;
using System.Security.Cryptography;
using System.Text;

namespace Aruba.Interfaces.Model
{
    public class VOUCHER_ModelInterface : ModelInterfaceBase
    {
        private static readonly int _voucherDefaultLength = int.Parse(System.Configuration.ConfigurationManager.AppSettings["Voucher_Default_Length"]);
        public VOUCHER_ModelInterface(UserContext userContext)
            : base(userContext)
        { }

        public void InsertVoucher(Voucher voucher)
        {
            if (voucher.ID != 0)
                throw new ApplicationException("Voucher ID is not zero");

            var dal = new ArubaVoucherFullDAL();

            // autogenerate code if empty on creation
            if (string.IsNullOrEmpty(voucher.Code))
            {
                do
                {
                    voucher.Code = KeyGenerator.GetRandomKey(_voucherDefaultLength);

                    //TODO: send message to admin if voucher code generation requires many iterations
                }
                while (dal.Context.Select_Voucher_By_Code(voucher.Code).Any());
            }

            try
            {

                using (var dbTransaction = dal.Context.Database.BeginTransaction(System.Data.IsolationLevel.ReadCommitted))
                {
                    var by = string.IsNullOrEmpty(voucher.Operator) ? UserContext.UserName : voucher.Operator + "(" + UserContext.UserName + ")";
                    var voucherID_ObjectParameter = new ObjectParameter("ID", typeof(int));

                    dal.Context.Insert_Voucher(voucher.Code, voucher.Description, voucher.ExternalCode, voucher.VoucherCampaignID, voucher.DiscountArticleCode,
                        voucher.DiscountTypeID, voucher.DiscountValue, voucher.MaxDiscountTypeID, voucher.MaxDiscountValue,
                        voucher.MaxDiscountThresholdActionID, voucher.MinDiscountedTypeID, voucher.MinDiscountedValue, voucher.MinDiscountedThresholdActionID,
                        voucher.SameLoginMaxNumberOfUses, voucher.MaxNumberOfUses, voucher.AllowOnlyValidityRangeRules, voucher.AllowOnlyCompanyRules,
                        voucher.AllowOnlyLoginRules, voucher.AllowOnlySalesAreaRules, voucher.AllowOnlyProductFamilyRules, voucher.AllowOnlyArticleRules,
                        voucher.AllowOnlyPurchaseTypeRules, voucher.AllowPromotionalArticles, DateTime.UtcNow, by, voucherID_ObjectParameter, voucher.AllowOnlyMetadataRules, voucher.ApplyOnlyOnFirstDiscountable,
                        voucher.MinFilterType, voucher.MinFilterValue, voucher.MaxFilterType, voucher.MaxFilterValue);

                    voucher.ID = (int)voucherID_ObjectParameter.Value;

                    InsertVoucherRules(voucher, dal);

                    dbTransaction.Commit();
                }
            }
            catch (Exception)
            {
                voucher.ID = 0;
                throw;
            }
        }

        public void UpdateVoucher(Voucher voucher)
        {
            if (voucher.ID <= 0) throw new ApplicationException("Voucher ID required");

            var dal = new ArubaVoucherFullDAL();
            var by = string.IsNullOrEmpty(voucher.Operator) ? UserContext.UserName : voucher.Operator + "(" + UserContext.UserName + ")";


            using (var dbTransaction = dal.Context.Database.BeginTransaction(System.Data.IsolationLevel.ReadCommitted))
            {
                HistoricizesVoucher(voucher.ID, by, dal);

                dal.Context.Update_Voucher(voucher.Code, voucher.Description, voucher.ExternalCode, voucher.VoucherCampaignID, voucher.DiscountArticleCode,
                    voucher.DiscountTypeID, voucher.DiscountValue, voucher.MaxDiscountTypeID, voucher.MaxDiscountValue,
                    voucher.MaxDiscountThresholdActionID, voucher.MinDiscountedTypeID, voucher.MinDiscountedValue, voucher.MinDiscountedThresholdActionID,
                    voucher.SameLoginMaxNumberOfUses, voucher.MaxNumberOfUses, voucher.AllowOnlyValidityRangeRules, voucher.AllowOnlyCompanyRules,
                    voucher.AllowOnlyLoginRules, voucher.AllowOnlySalesAreaRules, voucher.AllowOnlyProductFamilyRules, voucher.AllowOnlyArticleRules,
                    voucher.AllowOnlyPurchaseTypeRules, voucher.AllowPromotionalArticles, DateTime.UtcNow, by, voucher.ID, voucher.ApplyOnlyOnFirstDiscountable,voucher.AllowOnlyMetadataRules,
                    voucher.MinFilterType, voucher.MinFilterValue, voucher.MaxFilterType, voucher.MaxFilterValue);

                InsertVoucherRules(voucher, dal);

                dbTransaction.Commit();
            }
        }

        private void HistoricizesVoucher(int id, string historizedBy, ArubaVoucherFullDAL dal)
        {
            var voucher = dal.Context.Select_Voucher_By_ID(id).SingleOrDefault();

            if (voucher == null) throw new ApplicationException("Voucher not found");

            var validityRangeRulesOld = dal.Context.Select_VoucherValidityRangeRule(voucher.ID).ToList();
            var companyRulesOld = dal.Context.Select_VoucherCompanyRule(voucher.ID).ToList();
            var loginRulesOld = dal.Context.Select_VoucherLoginRule(voucher.ID).ToList();
            var salesAreaRulesOld = dal.Context.Select_VoucherSalesAreaRule(voucher.ID).ToList();
            var productFamilyRulesOld = dal.Context.Select_VoucherProductFamilyRule(voucher.ID).ToList();
            var articleRulesOld = dal.Context.Select_VoucherArticleRule(voucher.ID).ToList();
            var purchaseTypeRulesOld = dal.Context.Select_VoucherPurchaseTypeRule(voucher.ID).ToList();
            var metadataRulesOld = dal.Context.Select_VoucherMetadataRule(voucher.ID).ToList();
            var voucherArticleNotAllowed = dal.Context.Select_VoucherArticleNotAllowed(voucher.ID).ToList();

            var voucherJSON = JsonConvert.SerializeObject(new
            {
                Voucher = voucher,
                VoucherValidityRangeRules = validityRangeRulesOld,
                VoucherCompanyRules = companyRulesOld,
                VoucherLoginRules = loginRulesOld,
                VoucherSalesAreaRules = salesAreaRulesOld,
                VoucherProductFamilyRules = productFamilyRulesOld,
                VoucherArticleRules = articleRulesOld,
                VoucherPurchaseTypeRules = purchaseTypeRulesOld,
                VoucherMetadataRules = metadataRulesOld,
                VoucherArticleNotAllowed = voucherArticleNotAllowed
            });

            dal.Context.Delete_VoucherValidityRangeRule(voucher.ID);
            dal.Context.Delete_VoucherLoginRule(voucher.ID);
            dal.Context.Delete_VoucherSalesAreaRule(voucher.ID);
            dal.Context.Delete_VoucherProductFamilyRule(voucher.ID);
            dal.Context.Delete_VoucherArticleRule(voucher.ID);
            dal.Context.Delete_VoucherPurchaseTypeRule(voucher.ID);
            dal.Context.Delete_VoucherMetadataRule(voucher.ID);
            dal.Context.Delete_VoucherArticleNotAllowed(voucher.ID);

            var voucherHistoryID_ObjectParameter = new ObjectParameter("ID", typeof(int));

            // save old voucher in json format
            dal.Context.Insert_VoucherHistory(voucher.ID, voucher.Version, voucher.Code, voucher.DiscountTypeID, voucher.DiscountValue, voucherJSON,
                DateTime.UtcNow, historizedBy, voucherHistoryID_ObjectParameter);
        }

        private static void InsertVoucherRules(Voucher voucher, ArubaVoucherFullDAL dal)
        {
            if (voucher.ValidityRangeRules != null)
            {
                var voucherValidityRangeRuleID_ObjectParameter = new ObjectParameter("ID", typeof(int));

                foreach (var validityRangeRule in voucher.ValidityRangeRules.Distinct())
                {
                    dal.Context.Insert_VoucherValidityRangeRule(voucher.ID, validityRangeRule.ValidityBeginUtc, validityRangeRule.ValidityEndUtc,
                        validityRangeRule.Allow, voucherValidityRangeRuleID_ObjectParameter);
                }
            }

            if (voucher.CompanyRules != null)
            {
                dal.Context.Delete_VoucherCompanyRule(voucher.ID);

                var voucherCompanyRuleID_ObjectParameter = new ObjectParameter("ID", typeof(int));
                foreach (var companyRule in voucher.CompanyRules.Distinct())
                {
                    dal.Context.Insert_VoucherCompanyRule(voucher.ID, companyRule.CompanyCode, companyRule.Allow,
                        voucherCompanyRuleID_ObjectParameter);
                }
            }

            if (voucher.LoginRules != null)
            {
                var loginRuleID_ObjectParameter = new ObjectParameter("ID", typeof(int));
                foreach (var loginRule in voucher.LoginRules.Distinct())
                {
                    dal.Context.Insert_VoucherLoginRule(voucher.ID, loginRule.CompanyCode, loginRule.Username, loginRule.Allow,
                        loginRuleID_ObjectParameter);
                }
            }

            if (voucher.SalesAreaRules != null)
            {
                var salesAreaRuleID_ObjectParameter = new ObjectParameter("ID", typeof(int));
                foreach (var salesAreaRule in voucher.SalesAreaRules.Distinct())
                {
                    dal.Context.Insert_VoucherSalesAreaRule(voucher.ID, salesAreaRule.CompanyCode, salesAreaRule.SalesAreaCode,
                        salesAreaRule.Allow, salesAreaRuleID_ObjectParameter);
                }
            }

            if (voucher.ProductFamilyRules != null)
            {
                var productTypeRuleID_ObjectParameter = new ObjectParameter("ID", typeof(int));
                foreach (var productTypeRule in voucher.ProductFamilyRules.Distinct())
                {
                    dal.Context.Insert_VoucherProductFamilyRule(voucher.ID, productTypeRule.CompanyCode, productTypeRule.ProductFamilyCode,
                        productTypeRule.Allow, productTypeRuleID_ObjectParameter);
                }
            }

            if (voucher.ArticleRules != null)
            {
                var articleRuleID_ObjectParameter = new ObjectParameter("ID", typeof(int));
                foreach (var articleRule in voucher.ArticleRules.Distinct())
                {
                    dal.Context.Insert_VoucherArticleRule(voucher.ID, articleRule.CompanyCode, articleRule.ArticleCode,
                        articleRule.Allow, articleRuleID_ObjectParameter);
                }
            }

            if (voucher.PurchaseTypeRules != null)
            {
                var purchaseTypeRuleID_ObjectParameter = new ObjectParameter("ID", typeof(int));
                foreach (var purchaseTypeRule in voucher.PurchaseTypeRules.Distinct())
                {
                    dal.Context.Insert_VoucherPurchaseTypeRule(voucher.ID, purchaseTypeRule.PurchaseTypeCode,
                        purchaseTypeRule.Allow, purchaseTypeRuleID_ObjectParameter);
                }
            }

            if (voucher.MetadataRules != null)
            {
                var MetadataRulesID_ObjectParameter = new ObjectParameter("ID", typeof(int));
                foreach (var metadataRules in voucher.MetadataRules.Distinct())
                {
                    dal.Context.Insert_VoucherMetadataRule(voucher.ID, metadataRules.CompanyCode,
                        metadataRules.MetadataCode, metadataRules.Allow, MetadataRulesID_ObjectParameter);
                }
            }

            if (voucher.ArticlesNotAllowedRules != null)
            {
                var MetadataRulesID_ObjectParameter = new ObjectParameter("ID", typeof(int));
                foreach (var notAllowedRule in voucher.ArticlesNotAllowedRules.Distinct())
                {
                    dal.Context.Insert_VoucherArticleNotAllowed(voucher.ID, notAllowedRule.CompanyCode,
                        notAllowedRule.ArticleCode, notAllowedRule.Allow, MetadataRulesID_ObjectParameter);
                }
            }
        }


        public void DeleteVoucher(VoucherDeletion voucherDeletion)
        {
            var dal = new ArubaVoucherFullDAL();
            dal.Context.Delete_Voucher(voucherDeletion.VoucherID, DateTime.UtcNow, UserContext.UserName);
        }

        public VoucherDiscountUsedResult CreateVoucherDiscountUsed(VoucherDiscountUsed voucherDiscountUsed)
        {
            var dal = new ArubaVoucherFullDAL();

            var voucherDiscountUsedResult = new VoucherDiscountUsedResult();

            var voucher_ReadModelInterface = new VOUCHER_ReadModelInterface(this.UserContext);

            var voucherDiscountResult = voucher_ReadModelInterface.GetVoucherDiscount(voucherDiscountUsed.Order);

            /* MaxNumberOfUsesReached */

            if (voucherDiscountResult.DiscountFailedReason != null)
            {
                switch (voucherDiscountResult.DiscountFailedReason)
                {
                    case Aruba.Business.ReadModel.Enums.VoucherDiscountFailedReason.MaxNumberOfUsesReached:
                        voucherDiscountUsedResult.DiscountUsedFailedReason = Aruba.Business.ReadModel.Enums.VoucherUsedFailedReason.MaxNumberOfUsesReached;
                        voucherDiscountUsedResult.DiscountUsedMessage = voucherDiscountResult.DiscountMessage;
                        return voucherDiscountUsedResult;
                    default:
                        throw new ApplicationException();
                }
            }

            /*  VersionChanged */

            if (voucherDiscountResult.VoucherVersion != voucherDiscountUsed.VoucherVersion)
            {
                voucherDiscountUsedResult.DiscountUsedFailedReason = Aruba.Business.ReadModel.Enums.VoucherUsedFailedReason.VersionChanged;
                voucherDiscountUsedResult.DiscountUsedMessage = "Version: " + voucherDiscountResult.VoucherVersion;
                return voucherDiscountUsedResult;
            }


            /* use */

            voucherDiscountUsedResult.UseID = voucherDiscountUsed.UseID.Value;

            using (var dbTransaction = dal.Context.Database.BeginTransaction(System.Data.IsolationLevel.ReadCommitted))
            {
                dal.Context.InsertOrUpdate_VoucherUseCount(Guid.NewGuid(), voucherDiscountUsed.VoucherID);

                if (!string.IsNullOrEmpty(voucherDiscountUsed.Order.Username))
                {
                    dal.Context.InsertOrUpdate_VoucherLoginUseCount(Guid.NewGuid(), voucherDiscountUsed.VoucherID, voucherDiscountUsed.Order.CompanyCode,
                      voucherDiscountUsed.Order.Username);
                }

                dal.Context.Insert_VoucherUse(voucherDiscountUsedResult.UseID, voucherDiscountUsed.VoucherID, voucherDiscountUsed.VoucherVersion, voucherDiscountUsed.Order.CompanyCode,
                    voucherDiscountUsed.Order.Username, voucherDiscountUsed.Order.SalesAreaCode, voucherDiscountUsed.Order.Code,
                    voucherDiscountResult.DiscountAmount, DateTime.UtcNow);

                

                foreach (var orderItem in voucherDiscountUsed.Order.Items)
                {

                    string voucherMetadataJSON = null; 
                    if (orderItem.MetadataItems != null)
                        voucherMetadataJSON = JsonConvert.SerializeObject(new { MetadataItems = orderItem.MetadataItems });

                    var orderItemDiscount = voucherDiscountResult.DiscountItems.Where(i => i.OrderItemCode == orderItem.Code).SingleOrDefault();

                    decimal? discountAmount = null;
                    bool applied = false;

                    if (orderItemDiscount != null)
                    {
                        applied = orderItemDiscount.DiscountItemFailedReason == null;
                        discountAmount = orderItemDiscount.DiscountAmount;
                    }

                    dal.Context.Insert_VoucherUseItem(Guid.NewGuid(), voucherDiscountUsedResult.UseID,  orderItem.Code, orderItem.ArticleCode,
                        orderItem.ProductFamilyCode, orderItem.PurchaseTypeCode, orderItem.IsPromotionalArticle,
                        orderItem.Amount, orderItem.VAT, discountAmount, applied, voucherMetadataJSON);
                }

                dbTransaction.Commit();
            }


            return voucherDiscountUsedResult;
        }

        public void DeleteVoucherDiscountUsed(VoucherDiscountUsedDeletion voucherDiscountUsedDeletion)
        {
            var dal = new ArubaVoucherFullDAL();
            var voucherUses = dal.Context.Select_VoucherUses(voucherDiscountUsedDeletion.UseID).SingleOrDefault();
            if (voucherUses != null)
            {
                using (var dbTransaction = dal.Context.Database.BeginTransaction(System.Data.IsolationLevel.ReadCommitted))
                {
                    dal.Context.DeleteOrUpdate_VoucherUseCount(voucherUses.VoucherID);

                    if (!string.IsNullOrEmpty(voucherUses.Username))
                    {
                        dal.Context.DeleteOrUpdate_VoucherLoginUseCount(voucherUses.VoucherID,
                            voucherUses.CompanyCode, voucherUses.Username);
                    }

                    dal.Context.Delete_VoucherUseItem(null, voucherDiscountUsedDeletion.UseID);

                    dal.Context.Delete_VoucherUse(voucherDiscountUsedDeletion.UseID);

                    dbTransaction.Commit();
                }
            }
        }

        public void InsertVoucherNotification(VoucherUserNotification voucherUserNotification)
        {
            var dal = new ArubaVoucherFullDAL();
            var id = Guid.NewGuid();

            dal.Context.Insert_VoucherNotification(
                id,
                voucherUserNotification.VoucherID,
                voucherUserNotification.CompanyCode,
                voucherUserNotification.Username,
                voucherUserNotification.ExternalCode,
                null,
                null,
                null,
                voucherUserNotification.UserEmail,
                DateTime.UtcNow,
                UserContext.UserName
                );

            voucherUserNotification.ID = id;
        }

        public void UpdateVoucherNotification(Guid id, string notificationMessage, VoucherNotificationStatus? notificationStatus, DateTime? notificationOnUtc)
        {
            var dal = new ArubaVoucherFullDAL();

            int? notificationStatusID = null;
            if (notificationStatus != null) notificationStatusID = (int)notificationStatus;

            var voucher = dal.Context.Update_VoucherNotification(
                id,
                notificationMessage,
                notificationStatusID,
                notificationOnUtc);

        }

        public CreateVoucherCampaignResult CreateVoucherCampaign(string companyCode, string description, string externalCode)
        {
            CreateVoucherCampaignResult result = new CreateVoucherCampaignResult();
            var dal = new ArubaVoucherFullDAL();

            var campaignAlreadyExist = dal.Context.Select_VoucherCampaignByDescription(companyCode, description).SingleOrDefault() != null;
            if (campaignAlreadyExist)
            {
                throw new ApplicationException("Campaign already exists");
            }

            var campaignID_ObjectParameter = new ObjectParameter("ID", typeof(int));
            dal.Context.Insert_VoucherCampaign(companyCode, description, externalCode, campaignID_ObjectParameter);
            result.ID = (int)campaignID_ObjectParameter.Value;

            return result;
        }

        public UpdateVoucherCampaignResult UpdateVoucherCampaign(int ID, string description, string externalCode)
        {
            UpdateVoucherCampaignResult result = new UpdateVoucherCampaignResult();
            var dal = new ArubaVoucherFullDAL();

            var campaignAlreadyExist = dal.Context.Select_VoucherCampaign(ID).SingleOrDefault() != null;
            if (!campaignAlreadyExist)
            {
                throw new ApplicationException("Campaign does not exist");
            }

            dal.Context.Update_VoucherCampaign(ID, description, externalCode);
            return result;
        }

        #region TEMPLATES

        public CreateTemplateAndVoucherResult CreateTemplateAndVoucher(VoucherTemplate template)
        {
            CreateTemplateAndVoucherResult result = new CreateTemplateAndVoucherResult();
            var dal = new ArubaVoucherFullDAL();
            var voucher = template.Voucher;

            using (var dbTransaction = dal.Context.Database.BeginTransaction(System.Data.IsolationLevel.ReadCommitted))
            {
                string by = string.IsNullOrEmpty(voucher.Operator) ? UserContext.UserName : voucher.Operator + "(" + UserContext.UserName + ")";
                Nullable<System.DateTime> onUtc = DateTime.UtcNow;
                var templateID_ObjectParameter = new ObjectParameter("TemplateID", typeof(int));
                var voucherID_ObjectParameter = new ObjectParameter("VoucherID", typeof(int));

                dal.Context.USP_Insert_Voucher_and_Template(template.Description, template.ValidityBeginUtc, template.ValidityEndUtc, template.CompanyCode,
                    voucher.Code, voucher.Description, voucher.ExternalCode, voucher.VoucherCampaignID, voucher.DiscountArticleCode, voucher.DiscountTypeID, 
                    voucher.DiscountValue, voucher.MaxDiscountTypeID, voucher.MaxDiscountValue, voucher.MaxDiscountThresholdActionID,
                    voucher.MinDiscountedTypeID, voucher.MinDiscountedValue, voucher.MinDiscountedThresholdActionID, voucher.SameLoginMaxNumberOfUses, 
                    voucher.MaxNumberOfUses, voucher.AllowOnlyValidityRangeRules, voucher.AllowOnlyCompanyRules, voucher.AllowOnlyLoginRules,
                    voucher.AllowOnlySalesAreaRules, voucher.AllowOnlyProductFamilyRules, voucher.AllowOnlyArticleRules, voucher.AllowOnlyPurchaseTypeRules,
                    voucher.AllowPromotionalArticles,
                    onUtc, by, templateID_ObjectParameter, voucherID_ObjectParameter,
                    voucher.MinFilterType, voucher.MinFilterValue, voucher.MaxFilterType, voucher.MaxFilterValue);

                result.ID = (int)templateID_ObjectParameter.Value;


                template.ID = (int)templateID_ObjectParameter.Value;
                InsertVoucherTemplateRules(template, dal);

                voucher.ID = (int)voucherID_ObjectParameter.Value;
                InsertVoucherRules(voucher, dal);


                dbTransaction.Commit();
            }

            return result;
        }
        private static void InsertVoucherTemplateRules(VoucherTemplate template, ArubaVoucherFullDAL dal)
        {
            if (template.ProductFamilyRules != null)
            {
                var productTypeRuleID_ObjectParameter = new ObjectParameter("TemplateProductFamilyRuleID", typeof(int));
                foreach (var productTypeRule in template.ProductFamilyRules.Distinct())
                {
                    dal.Context.USP_Insert_TemplateProductFamilyRule(template.ID, productTypeRule.ProductFamilyCode,
                        productTypeRule.Allow, productTypeRuleID_ObjectParameter);
                }
            }
        }

        public UpdateTemplateAndVoucherResult UpdateTemplateAndVoucher(VoucherTemplate template)
        {
            //TODO: VoucherTemplates - implement with parameters and check USP names
            UpdateTemplateAndVoucherResult result = new UpdateTemplateAndVoucherResult();
            var dal = new ArubaVoucherFullDAL();
            var voucher = template.Voucher;

            var templateAlreadyExist = dal.Context.USP_Select_Template(template.ID, template.CompanyCode).SingleOrDefault() != null;
            if (!templateAlreadyExist)
            {
                throw new ApplicationException("Template does not exist");
            }

            using (var dbTransaction = dal.Context.Database.BeginTransaction(System.Data.IsolationLevel.ReadCommitted))
            {
                string by = string.IsNullOrEmpty(voucher.Operator) ? UserContext.UserName : voucher.Operator + "(" + UserContext.UserName + ")";
                Nullable<System.DateTime> onUtc = DateTime.UtcNow;

                HistoricizesVoucher(voucher.ID, by, dal);

                dal.Context.USP_Update_Voucher_and_Template(template.ID, template.Description, template.ValidityBeginUtc, template.ValidityEndUtc, 
                    voucher.Code, voucher.Description, voucher.ExternalCode, voucher.VoucherCampaignID, voucher.DiscountArticleCode,
                    voucher.DiscountTypeID, voucher.DiscountValue, voucher.MaxDiscountTypeID, voucher.MaxDiscountValue,
                    voucher.MinDiscountedThresholdActionID, voucher.MinDiscountedTypeID, voucher.MinDiscountedValue, voucher.MinDiscountedThresholdActionID,
                    voucher.SameLoginMaxNumberOfUses, voucher.MaxNumberOfUses, voucher.AllowOnlyValidityRangeRules, voucher.AllowOnlyCompanyRules,
                    voucher.AllowOnlyLoginRules, voucher.AllowOnlySalesAreaRules, voucher.AllowOnlyProductFamilyRules, voucher.AllowOnlyArticleRules,
                    voucher.AllowOnlyPurchaseTypeRules, voucher.AllowPromotionalArticles, onUtc, by,
                    voucher.MinFilterType, voucher.MinFilterValue, voucher.MaxFilterType, voucher.MaxFilterValue);

                dal.Context.USP_Delete_TemplateProductFamilyRule(template.ID);
                InsertVoucherTemplateRules(template, dal);
                InsertVoucherRules(voucher, dal);

                dbTransaction.Commit();

            }
            return result;
        }

        public GetVoucherResult GenerateTemplateVoucher(VoucherTemplateInfo voucherTemplateInfo)
        {
            var dal = new ArubaVoucherFullDAL();
            var readDal = new VOUCHER_ReadModelInterface(this.UserContext);

            //Get product families
            var productFamilies = string.Join(",", voucherTemplateInfo.ProductFamilyCodes);

            //Get template from info
            var template = dal.Context.USP_Search_TemplateVoucher(productFamilies, voucherTemplateInfo.Company, voucherTemplateInfo.ValidityDate).SingleOrDefault();

            // IF NO TEMPLATE 
            if (template == null)
            {
                //throw new System.ApplicationException();
                return null;
            }

            var readVoucher = readDal.GetVoucher(template.Value);

            //Map ReadModel to DTO
            var voucher = new Voucher()
            {
                Code = null,
                ArticleRules = readVoucher.ArticleRules.Select(x => new VoucherArticleRule()
                {
                    Allow = x.Allow,
                    ArticleCode = x.ArticleCode,
                    CompanyCode = x.CompanyCode
                }).ToList(),
                ArticlesNotAllowedRules = readVoucher.ArticlesNotAllowed.Select(x => new VoucherArticleNotAllowed()
                {
                    Allow = x.Allow,
                    ArticleCode = x.ArticleCode,
                    CompanyCode = x.CompanyCode
                }).ToList(),
                AllowOnlyArticleRules = readVoucher.AllowOnlyArticleRules,
                AllowOnlyCompanyRules = readVoucher.AllowOnlyCompanyRules,
                AllowOnlyLoginRules = readVoucher.AllowOnlyLoginRules,
                AllowOnlyProductFamilyRules = readVoucher.AllowOnlyProductFamilyRules,
                AllowOnlyPurchaseTypeRules = readVoucher.AllowOnlyPurchaseTypeRules,
                AllowOnlySalesAreaRules = readVoucher.AllowOnlySalesAreaRules,
                AllowOnlyValidityRangeRules = readVoucher.AllowOnlyValidRangeRules,
                AllowPromotionalArticles = readVoucher.AllowPromotionalArticles,
                Description = readVoucher.Description,
                DiscountArticleCode = readVoucher.DiscountArticleCode,
                DiscountTypeID = readVoucher.DiscountTypeID,
                DiscountValue = readVoucher.DiscountValue,
                ExternalCode = readVoucher.ExternalCode,
                MaxNumberOfUses = readVoucher.MaxNumberOfUses,
                VoucherCampaignID = readVoucher.VoucherCampaignID,
                ValidityRangeRules = readVoucher.ValidityRangeRules.Select(x => new VoucherValidityRangeRule()
                {
                    Allow = x.Allow,
                    ValidityBeginUtc = x.ValidityBeginUtc.Value,
                    ValidityEndUtc = x.ValidityEndUtc.Value
                }).ToList(),
                SameLoginMaxNumberOfUses = readVoucher.SameLoginMaxNumberOfUses,
                SalesAreaRules = readVoucher.SalesAreaRules.Select(x => new VoucherSalesAreaRule()
                {
                    Allow = x.Allow,
                    CompanyCode = x.CompanyCode,
                    SalesAreaCode = x.SalesAreaCode
                }).ToList(),
                PurchaseTypeRules = readVoucher.PurchaseTypeRules.Select(x => new VoucherPurchaseTypeRule()
                {
                    Allow = x.Allow,
                    PurchaseTypeCode = x.PurchaseTypeCode
                }).ToList(),
                ProductFamilyRules = readVoucher.ProductFamilyRules.Select(x => new VoucherProductFamilyRule()
                {
                    Allow = x.Allow,
                    CompanyCode = x.CompanyCode,
                    ProductFamilyCode = x.ProductFamilyCode
                }).ToList()
            };

            //Insert Voucher
            this.InsertVoucher(voucher);

            //Map to ReadModel return type
            readVoucher.Code = voucher.Code;
            readVoucher.ID = voucher.ID;

            //Return inserted voucher
            return readVoucher;
        }
        #endregion TEMPLATES


        public void DeleteTemplate(TemplateDeletion templateDeletion)
        {
            var dal = new ArubaVoucherFullDAL();
            var by = string.IsNullOrEmpty(templateDeletion.Operator) ? UserContext.UserName : templateDeletion.Operator + "(" + UserContext.UserName + ")";

            var deletedTemplate = dal.Context.USP_Delete_Template(templateDeletion.TemplateID, by, DateTime.UtcNow);
            if (deletedTemplate == 0)
                throw new ApplicationException(string.Format("Template {0} does not exist", templateDeletion.TemplateID));
        }

    }

    public class KeyGenerator
    {
        public static string GetRandomKey(int maxSize)
        {
            byte[] data;
            using (var crypto = new RNGCryptoServiceProvider())
            {
                data = new byte[maxSize];
                crypto.GetBytes(data);
            }

            return ConvertToChars(data);
        }

        private static string ConvertToChars(byte[] data)
        {
            char[] chars = new char[32]; // using mod to index into the chars array means that you'll get biased output unless chars.Length happens to be a divisor of 256. 
            chars = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789".ToCharArray(); // unwanted chars: l(lover case), 1 (one), I (upper case), O (upper case), 0 (zero)

            StringBuilder result = new StringBuilder(data.Length);
            foreach (byte b in data)
            {
                result.Append(chars[b % (chars.Length)]);
            }
            return result.ToString();
        }
    }
}