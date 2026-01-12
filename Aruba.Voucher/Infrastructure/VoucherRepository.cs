
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Text;

using Dapper;

namespace Aruba.Voucher.Infrastructure
{
    public class VoucherRepository : RepositoryBase, IVoucherRepository
    {
        public void AddVoucher(Domain.Voucher voucher)
        {
            var dbProviderFactory = DbProviderFactories.GetFactory(RepositoryBase.CBA_Master_ConnectionString_Settings.ProviderName);
            using (var dbConnection = dbProviderFactory.CreateConnection())
            {
                dbConnection.ConnectionString = CBA_Master_ConnectionString_Settings.ConnectionString;
                dbConnection.Open();

                using (var dbTransaction = dbConnection.BeginTransaction(IsolationLevel.ReadCommitted))
                {
                    var voucherDiscountRule_List = new List<Domain.VoucherDiscountRule>(
                        voucher.SpecificDiscountRules.Select(sdr=>sdr.DiscountRule));

                    voucherDiscountRule_List.Add(voucher.DiscountRule);

                    //Insert_VoucherDiscountRules
                    foreach (var voucherDiscountRule in voucherDiscountRule_List)
                    {
                        using (var dbCommand = dbConnection.CreateCommand())
                        {
                            dbCommand.Transaction = dbTransaction;

                            dbCommand.CommandType = System.Data.CommandType.StoredProcedure;

                            dbCommand.CommandText = "SP071_Insert_VoucherDiscountRule";

                            dbCommand.AddParameter("DiscountArticleCode", voucherDiscountRule.DiscountArticleCode);
                            dbCommand.AddParameter("DiscountTypeID", voucherDiscountRule.DiscountTypeID);
                            dbCommand.AddParameter("DiscountValue", voucherDiscountRule.DiscountValue);
                            dbCommand.AddParameter("MaxDiscountTypeID", voucherDiscountRule.MaxDiscountTypeID);
                            dbCommand.AddParameter("MaxDiscountValue", voucherDiscountRule.MaxDiscountValue);
                            dbCommand.AddParameter("MaxNumberOfUses", voucherDiscountRule.MaxNumberOfUses);
                            dbCommand.AddParameter("CurrentNumberOfUses", voucherDiscountRule.CurrentNumberOfUses);                         

                            var voucherDiscountRuleID_Parameter = dbCommand.AddParameter("ID", ParameterDirection.Output);

                            dbCommand.ExecuteNonQuery();

                            voucherDiscountRule.ID = (int)voucherDiscountRuleID_Parameter.Value;
                        }
                    }

                    //Insert_Voucher
                    using (var dbCommand = dbConnection.CreateCommand())
                    {
                        dbCommand.Transaction = dbTransaction;

                        dbCommand.CommandType = System.Data.CommandType.StoredProcedure;

                        dbCommand.CommandText = "SP072_Insert_Voucher";

                        dbCommand.AddParameter("Code", voucher.Code);
                        dbCommand.AddParameter("DiscountRuleID", voucher.DiscountRule.ID);
                        dbCommand.AddParameter("AllowOnlyValidRangeRules", voucher.AllowOnlyValidRangeRules);
                        dbCommand.AddParameter("AllowOnlyCompanyRules", voucher.AllowOnlyCompanyRules);
                        dbCommand.AddParameter("AllowOnlyLoginRules", voucher.AllowOnlyLoginRules);
                        dbCommand.AddParameter("AllowOnlySalesAreaRules", voucher.AllowOnlySalesAreaRules);
                        dbCommand.AddParameter("AllowOnlyProductTypeRules", voucher.AllowOnlyProductTypeRules);
                        dbCommand.AddParameter("AllowOnlyArticleRules", voucher.AllowOnlyArticleRules);
                        dbCommand.AddParameter("AllowOnlyPurchaseTypeRules", voucher.AllowOnlyPurchaseTypeRules);
                        dbCommand.AddParameter("Deleted", voucher.Deleted);

                        var voucherID_Parameter = dbCommand.AddParameter("ID", ParameterDirection.Output);

                        dbCommand.ExecuteNonQuery();

                        voucher.ID = (int)voucherID_Parameter.Value;
                    }

                    //Insert_VoucherSpecificDiscountRule
                    foreach (var specificDiscountRule in voucher.SpecificDiscountRules)
                    {
                        using (var dbCommand = dbConnection.CreateCommand())
                        {
                            dbCommand.Transaction = dbTransaction;

                            dbCommand.CommandType = System.Data.CommandType.StoredProcedure;

                            dbCommand.CommandText = "SP073_Insert_VoucherSpecificDiscountRule";

                            dbCommand.AddParameter("VoucherID", voucher.ID);
                            dbCommand.AddParameter("DiscountRuleID", specificDiscountRule.DiscountRule.ID);

                            dbCommand.AddParameter("CompanyID", specificDiscountRule.CompanyID);
                            dbCommand.AddParameter("LoginID", specificDiscountRule.LoginID);
                            dbCommand.AddParameter("SalesAreaCode", specificDiscountRule.SalesAreaCode);
                            dbCommand.AddParameter("ProductTypeID", specificDiscountRule.ProductTypeID);
                            dbCommand.AddParameter("ArticleCode", specificDiscountRule.ArticleCode);
                            dbCommand.AddParameter("PurchaseTypeID", specificDiscountRule.PurchaseTypeID);
                            dbCommand.AddParameter("ValidityBeginUtc", specificDiscountRule.ValidityBeginUtc);
                            dbCommand.AddParameter("ValidityEndUtc", specificDiscountRule.ValidityEndUtc);

                            var specificDiscountRuleID_Parameter = dbCommand.AddParameter("ID", ParameterDirection.Output);

                            dbCommand.ExecuteNonQuery();

                            specificDiscountRule.ID = (int)specificDiscountRuleID_Parameter.Value;
                        }
                    }

                    //Insert_VoucherCompanyRule
                    foreach (var companyRule in voucher.CompanyRules)
                    {
                        using (var dbCommand = dbConnection.CreateCommand())
                        {
                            dbCommand.Transaction = dbTransaction;

                            dbCommand.CommandType = System.Data.CommandType.StoredProcedure;

                            dbCommand.CommandText = "SP074_Insert_VoucherCompanyRule";

                            dbCommand.AddParameter("VoucherID", voucher.ID);
                            dbCommand.AddParameter("CompanyID", companyRule.CompanyID);
                            dbCommand.AddParameter("Allow", companyRule.Allow);

                            var companyRuleID_Parameter = dbCommand.AddParameter("ID", ParameterDirection.Output);

                            dbCommand.ExecuteNonQuery();

                            companyRule.ID = (int)companyRuleID_Parameter.Value;
                        }
                    }

                    //Insert_VoucherLoginRule
                    foreach (var loginRule in voucher.LoginRules)
                    {
                        using (var dbCommand = dbConnection.CreateCommand())
                        {
                            dbCommand.Transaction = dbTransaction;

                            dbCommand.CommandType = System.Data.CommandType.StoredProcedure;

                            dbCommand.CommandText = "SP075_Insert_VoucherLoginRule";

                            dbCommand.AddParameter("VoucherID", voucher.ID);
                            dbCommand.AddParameter("CompanyID", loginRule.CompanyID);
                            dbCommand.AddParameter("LoginID", loginRule.LoginID);
                            dbCommand.AddParameter("Allow", loginRule.Allow);

                            var loginRuleID_Parameter = dbCommand.AddParameter("ID", ParameterDirection.Output);

                            dbCommand.ExecuteNonQuery();

                            loginRule.ID = (int)loginRuleID_Parameter.Value;
                        }
                    }

                    //Insert_VoucherSalesAreaRule
                    foreach (var salesAreaRule in voucher.SalesAreaRules)
                    {
                        using (var dbCommand = dbConnection.CreateCommand())
                        {
                            dbCommand.Transaction = dbTransaction;

                            dbCommand.CommandType = System.Data.CommandType.StoredProcedure;

                            dbCommand.CommandText = "SP076_Insert_VoucherSalesAreaRule";

                            dbCommand.AddParameter("VoucherID", voucher.ID);
                            dbCommand.AddParameter("CompanyID", salesAreaRule.CompanyID);
                            dbCommand.AddParameter("SalesAreaCode", salesAreaRule.SalesAreaCode);
                            dbCommand.AddParameter("Allow", salesAreaRule.Allow);

                            var salesAreaRuleID_Parameter = dbCommand.AddParameter("ID", ParameterDirection.Output);

                            dbCommand.ExecuteNonQuery();

                            salesAreaRule.ID = (int)salesAreaRuleID_Parameter.Value;
                        }
                    }

                    //Insert_ProductTypeRule
                    foreach (var productTypeRule in voucher.ProductTypeRules)
                    {
                        using (var dbCommand = dbConnection.CreateCommand())
                        {
                            dbCommand.Transaction = dbTransaction;

                            dbCommand.CommandType = System.Data.CommandType.StoredProcedure;

                            dbCommand.CommandText = "SP077_Insert_VoucherProductTypeRule";

                            dbCommand.AddParameter("VoucherID", voucher.ID);
                            dbCommand.AddParameter("CompanyID", productTypeRule.CompanyID);
                            dbCommand.AddParameter("ProductTypeID", productTypeRule.ProductTypeID);
                            dbCommand.AddParameter("Allow", productTypeRule.Allow);

                            var productTypeRuleID_Parameter = dbCommand.AddParameter("ID", ParameterDirection.Output);

                            dbCommand.ExecuteNonQuery();

                            productTypeRule.ID = (int)productTypeRuleID_Parameter.Value;
                        }
                    }

                    //Insert_ArticleRule
                    foreach (var articleRule in voucher.ArticleRules)
                    {
                        using (var dbCommand = dbConnection.CreateCommand())
                        {
                            dbCommand.Transaction = dbTransaction;

                            dbCommand.CommandType = System.Data.CommandType.StoredProcedure;

                            dbCommand.CommandText = "SP078_Insert_VoucherArticleRule";

                            dbCommand.AddParameter("VoucherID", voucher.ID);
                            dbCommand.AddParameter("CompanyID", articleRule.CompanyID);
                            dbCommand.AddParameter("ArticleCode", articleRule.ArticleCode);
                            dbCommand.AddParameter("Allow", articleRule.Allow);

                            var articleRuleID_Parameter = dbCommand.AddParameter("ID", ParameterDirection.Output);

                            dbCommand.ExecuteNonQuery();

                            articleRule.ID = (int)articleRuleID_Parameter.Value;
                        }
                    }

                    //Insert_PurchaseTypeRule
                    foreach (var purchaseTypeRule in voucher.PurchaseTypeRules)
                    {
                        using (var dbCommand = dbConnection.CreateCommand())
                        {
                            dbCommand.Transaction = dbTransaction;

                            dbCommand.CommandType = System.Data.CommandType.StoredProcedure;

                            dbCommand.CommandText = "SP079_Insert_VoucherPurchaseTypeRule";

                            dbCommand.AddParameter("VoucherID", voucher.ID);
                            dbCommand.AddParameter("PurchaseTypeID", purchaseTypeRule.PurchaseTypeID);
                            dbCommand.AddParameter("Allow", purchaseTypeRule.Allow);

                            var purchaseTypeRuleID_Parameter = dbCommand.AddParameter("ID", ParameterDirection.Output);

                            dbCommand.ExecuteNonQuery();

                            purchaseTypeRule.ID = (int)purchaseTypeRuleID_Parameter.Value;
                        }
                    }

                    //Insert_ValidityRangeRule
                    foreach (var validityRangeRule in voucher.ValidityRangeRules)
                    {
                        using (var dbCommand = dbConnection.CreateCommand())
                        {
                            dbCommand.Transaction = dbTransaction;

                            dbCommand.CommandType = System.Data.CommandType.StoredProcedure;

                            dbCommand.CommandText = "SP080_Insert_VoucherValidityRangeRule";

                            dbCommand.AddParameter("VoucherID", voucher.ID);
                            dbCommand.AddParameter("ValidityBeginUtc", validityRangeRule.ValidityBeginUtc);
                            dbCommand.AddParameter("ValidityEndUtc", validityRangeRule.ValidityEndUtc);
                            dbCommand.AddParameter("Allow", validityRangeRule.Allow);

                            var validityRangeRuleID_Parameter = dbCommand.AddParameter("ID", ParameterDirection.Output);

                            dbCommand.ExecuteNonQuery();

                            validityRangeRule.ID = (int)validityRangeRuleID_Parameter.Value;
                        }
                    }

                    dbTransaction.Commit();
                }
            }
        }

        //public Domain.Voucher GetVoucherByCode(string voucherCode)
        //{
        //    var voucher = default(Domain.Voucher);

        //    var dbProviderFactory = DbProviderFactories.GetFactory(RepositoryBase.CBA_Slave_ConnectionString_Settings.ProviderName);
        //    using (DbConnection dbConnection = dbProviderFactory.CreateConnection())
        //    {
        //        dbConnection.ConnectionString = CBA_Slave_ConnectionString_Settings.ConnectionString;
        //        dbConnection.Open();

        //        using (var gridReader = dbConnection.QueryMultiple("SP081_Select_Voucher",
        //            new { VoucherCode = voucherCode }, commandType: CommandType.StoredProcedure))
        //        {
        //            voucher = gridReader.Read<Domain.Voucher, Domain.VoucherDiscountRule, Domain.Voucher>(
        //                (v, vdr) => { v.DiscountRule = vdr; return v; }, splitOn: "ID").SingleOrDefault();

        //            if (voucher != null)
        //            {
        //                voucher.SpecificDiscountRules = gridReader.Read<Domain.VoucherSpecificDiscountRule, Domain.VoucherDiscountRule, Domain.VoucherSpecificDiscountRule>(
        //                    (v, vdr) =>  { v.DiscountRule = vdr; return v; }, splitOn: "ID").ToList();

        //                voucher.ValidityRangeRules = gridReader.Read<Domain.VoucherValidityRangeRule>().ToList();
        //                voucher.CompanyRules = gridReader.Read<Domain.VoucherCompanyRule>().ToList();
        //                voucher.LoginRules = gridReader.Read<Domain.VoucherLoginRule>().ToList();
        //                voucher.SalesAreaRules = gridReader.Read<Domain.VoucherSalesAreaRule>().ToList();
        //                voucher.ProductTypeRules = gridReader.Read<Domain.VoucherProductTypeRule>().ToList();
        //                voucher.ArticleRules = gridReader.Read<Domain.VoucherArticleRule>().ToList();
        //                voucher.PurchaseTypeRules = gridReader.Read<Domain.VoucherPurchaseTypeRule>().ToList();
        //            }
        //        }
        //    }

        //    return voucher;
        //}

        public Domain.Voucher GetVoucherByOrder(Domain.Order order)
        {
            var voucher = default(Domain.Voucher);

            var dbProviderFactory = DbProviderFactories.GetFactory(RepositoryBase.CBA_Slave_ConnectionString_Settings.ProviderName);
            using (DbConnection dbConnection = dbProviderFactory.CreateConnection())
            {
                dbConnection.ConnectionString = CBA_Slave_ConnectionString_Settings.ConnectionString;
                dbConnection.Open();

                using (var gridReader = dbConnection.QueryMultiple("SP081_Select_Voucher_By_Order",
                    new { VoucherCode = order.VoucherCode, LoginID = order.LoginID, CompanyID = order.CompanyID }, 
                    commandType: CommandType.StoredProcedure))
                {
                    voucher = gridReader.Read<Domain.Voucher, Domain.VoucherDiscountRule, Domain.Voucher>(
                        (v, vdr) => { v.DiscountRule = vdr; return v; }, splitOn: "ID").SingleOrDefault();

                    if (voucher != null)
                    {
                        voucher.SpecificDiscountRules = gridReader.Read<Domain.VoucherSpecificDiscountRule, Domain.VoucherDiscountRule, Domain.VoucherSpecificDiscountRule>(
                            (v, vdr) => { v.DiscountRule = vdr; return v; }, splitOn: "ID").ToList();

                        voucher.ValidityRangeRules = gridReader.Read<Domain.VoucherValidityRangeRule>().ToList();
                        voucher.CompanyRules = gridReader.Read<Domain.VoucherCompanyRule>().ToList();
                        voucher.LoginRules = gridReader.Read<Domain.VoucherLoginRule>().ToList();
                        voucher.SalesAreaRules = gridReader.Read<Domain.VoucherSalesAreaRule>().ToList();
                        voucher.ProductTypeRules = gridReader.Read<Domain.VoucherProductTypeRule>().ToList();
                        voucher.ArticleRules = gridReader.Read<Domain.VoucherArticleRule>().ToList();
                        voucher.PurchaseTypeRules = gridReader.Read<Domain.VoucherPurchaseTypeRule>().ToList();
                    }
                }
            }

            return voucher;
        }


        public void AddVoucherUses(Domain.Voucher voucher)
        {
             var dbProviderFactory = DbProviderFactories.GetFactory(RepositoryBase.CBA_Master_ConnectionString_Settings.ProviderName);
             using (var dbConnection = dbProviderFactory.CreateConnection())
             {
                 dbConnection.ConnectionString = CBA_Slave_ConnectionString_Settings.ConnectionString;
                 dbConnection.Open();

                 using (var dbTransaction = dbConnection.BeginTransaction(IsolationLevel.ReadCommitted))
                 {
                     foreach (var voucherUse in voucher.VoucherUses)
                     {
                         //Insert_VoucherUse
                         using (var dbCommand = dbConnection.CreateCommand())
                         {
                             dbCommand.Transaction = dbTransaction;

                             dbCommand.CommandType = System.Data.CommandType.StoredProcedure;

                             dbCommand.CommandText = "SP082_Insert_VoucherUse";

                             dbCommand.AddParameter("ID", voucherUse.ID);
                             dbCommand.AddParameter("VoucherID", voucherUse.VoucherID);
                             dbCommand.AddParameter("CompanyID", voucherUse.CompanyID);
                             dbCommand.AddParameter("LoginID", voucherUse.LoginID);
                             dbCommand.AddParameter("SalesAreaCode", voucherUse.SalesAreaCode);
                             dbCommand.AddParameter("OrderCode", voucherUse.OrderCode);
                             dbCommand.AddParameter("UsedOnUtc", voucherUse.UsedOnUtc);

                             dbCommand.ExecuteNonQuery();
                         }

                         //Insert_VoucherUseItem + VoucherDiscountRule_IncreaseCurrentNumberOfUses
                         foreach (var voucherUseItem in voucherUse.VoucherUseItems)
                         {
                             using (var dbCommand = dbConnection.CreateCommand())
                             {
                                 dbCommand.Transaction = dbTransaction;

                                 dbCommand.CommandType = System.Data.CommandType.StoredProcedure;

                                 dbCommand.CommandText = "SP083_Insert_VoucherUseItem";

                                 dbCommand.AddParameter("ID", voucherUseItem.ID);
                                 dbCommand.AddParameter("UseID", voucherUse.ID);
                                 dbCommand.AddParameter("ProductTypeID", voucherUseItem.ProductTypeID);
                                 dbCommand.AddParameter("ArticleCode", voucherUseItem.ArticleCode);
                                 dbCommand.AddParameter("PurchaseTypeID", voucherUseItem.PurchaseTypeID);
                                 dbCommand.AddParameter("Amount", voucherUseItem.Amount);
                                 dbCommand.AddParameter("DiscountRuleID", voucherUseItem.DiscountRule.ID);

                                 dbCommand.ExecuteNonQuery();
                             }

                             using (var dbCommand = dbConnection.CreateCommand())
                             {
                                 dbCommand.Transaction = dbTransaction;

                                 dbCommand.CommandType = System.Data.CommandType.StoredProcedure;

                                 dbCommand.CommandText = "SP083_VoucherDiscountRule_IncreaseCurrentNumberOfUses";

                                 dbCommand.AddParameter("ID", voucherUseItem.DiscountRule.ID);

                                 dbCommand.ExecuteNonQuery();
                             }

                             // TODO: increase voucher version
                         }
                     }

                     dbTransaction.Commit();
                 }
             }
        }

        public Domain.VoucherUse GetVoucherUse(Guid voucherUseID)
        {
            var voucherUse = default(Domain.VoucherUse);

            var dbProviderFactory = DbProviderFactories.GetFactory(RepositoryBase.CBA_Slave_ConnectionString_Settings.ProviderName);
            using (DbConnection dbConnection = dbProviderFactory.CreateConnection())
            {
                dbConnection.ConnectionString = CBA_Slave_ConnectionString_Settings.ConnectionString;
                dbConnection.Open();
 
                using (var gridReader = dbConnection.QueryMultiple("SP084_Select_VoucherUse",
                    new { VoucherUseID = voucherUseID }, commandType: CommandType.StoredProcedure))
                {
                    voucherUse = gridReader.Read<Domain.VoucherUse>().SingleOrDefault();
                    if (voucherUse != null)
                    {
                        voucherUse.VoucherUseItems = gridReader.Read<Domain.VoucherUseItem>().ToList();
                    }
                }
            }

            return voucherUse;
        }


    }
}
