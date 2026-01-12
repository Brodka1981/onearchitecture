using Aruba.Business.DTO;
using Aruba.Business.DTO.Enums;
using Aruba.Business.ReadModel;
using Aruba.Interfaces.ReadModel;
using DTO = Aruba.Business.DTO;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Aruba.MessageBrokerSystem.Entities;

namespace Aruba.Workflow.Operator.CommercialContract
{
    public class CommercialContractHelpers
    {
        private List<CommercialContractServiceArticleTypeMap> _serviceTypeMaps;

        private List<CommercialContractServiceArticleTypeMap> GetServiceTypeMaps()
        {
            if (_serviceTypeMaps == null)
            {
                var technoCommReadModel = new TECHNO_COMM_ReadModelInterface(null);
                _serviceTypeMaps = technoCommReadModel.GetCommercialContractServiceTypeMaps();
            }

            return _serviceTypeMaps;

        }

        private CommercialContractServiceArticleTypeMap GetServiceArticleTypeMap(int? articleId, int? categoryId, int? subCategoryId, int serviceType, bool isDiscount, CommContractsArticleType articleType)
        {
            var serviceTypeMaps = GetServiceTypeMaps()
                .Where(stm => stm.ArticleType == articleType);

            return serviceTypeMaps
                .Where(s => (s.ServiceType == null || s.ServiceType == serviceType) &&
                            (s.ArticleID == null || s.ArticleID == articleId) &&
                            (s.CategoryID == null || s.CategoryID == categoryId) &&
                            (s.SubCategoryID == null || s.SubCategoryID == subCategoryId) &&
                            (s.IsValidForDiscount == isDiscount))
                .OrderByDescending(s => s.ServiceType.HasValue)
                .ThenByDescending(s => s.CategoryID.HasValue)
                .ThenByDescending(s => s.SubCategoryID.HasValue)
                .ThenByDescending(s => s.ArticleID.HasValue)
                .FirstOrDefault();
        }

        public int? FindArticleInListOfType(List<CommercialContractServiceOrderItem> items, CommContractsServiceType serviceType, CommContractsArticleType articleType)
        {
            int? articleId = null;

            int totArticles = 0;

            foreach (var item in items.OrderByDescending(i => i.ArticleID))
            {
                var testItem = GetServiceArticleTypeMap(item.ArticleID, item.CategoryID, item.SubCategoryID, (int)serviceType, item.IsDiscount, articleType);
                if (testItem != null)
                {
                    totArticles++;
                    articleId = item.ArticleID;
                    // return item.ArticleID;
                }
            }

            if (totArticles > 1) articleId = null;

            return articleId;
        }

        public CommercialContractServiceArticleTypeMap FindCorrelationArticleOfType(int? articleId, int? categoryId, int? subCategoryId, bool isDiscount, CommContractsServiceType serviceType, CommContractsArticleType articleType)
        {
            return GetServiceArticleTypeMap(articleId, categoryId, subCategoryId, (int)serviceType, isDiscount, articleType);
        }

        public decimal VatValuePrice(decimal price, decimal vatRate)
        {
            var vatValue = vatRate;
            decimal vatValuePrice = price * (1 + (vatValue / 100));

            return Math.Ceiling(vatValuePrice * 100m) / 100m;
        }

        public int GetCommercialContractSalesAreaId()
        {
            var salesAreaName = ConfigurationManager.AppSettings.Get("commercialContractSalesAreaName").ToStringEx("Contratti Commerciali");
            var technorailreadModelInterface = new TECHNO_COMM_ReadModelInterface(null);
            return technorailreadModelInterface.GetSalesAreaIdByName(salesAreaName);
        }

        public int GetCommercialContractSalesTypeId(CommContractsServiceType serviceType, CommContractsOrderType orderType, bool isUnaTantum)
        {
            if (serviceType == CommContractsServiceType.DedicatedServer || serviceType == CommContractsServiceType.Colocation)
            {
                if (isUnaTantum)
                {
                    return 2;
                }
                else
                {
                    return 1;
                }
            }
            else if (serviceType == CommContractsServiceType.CloudComputing || serviceType == CommContractsServiceType.ManagedServices)
            {
                if (isUnaTantum)
                {
                    return 2;
                }
                else
                {
                    return 1;
                }

            }
            else if (serviceType == CommContractsServiceType.Discount)
            {
                if (isUnaTantum)
                {
                    return 2;
                }
                else
                {
                    return 1;
                }
            }
            else
            {
                return 0;
            }
        }

        public int GetMissingMonthsToExpirationDate(DateTime expiresOnUtc, DateTime orderDate, int expirationDaysDelay)
        {
            var missingMonths = (expiresOnUtc.Month - orderDate.Month) + 12 * (expiresOnUtc.Year - orderDate.Year);
            if (missingMonths == 0)
            {
                if ((expiresOnUtc.Day - orderDate.Day) >= expirationDaysDelay)
                {
                    missingMonths = 1;
                }
            }
            return missingMonths;
        }

        public int? GetVersionOfContractForOrder(string contractCode, int? versionId, CommContractsRequestSavingType savingType)
        {
            var technorailReadModelInterface = new TECHNO_COMM_ReadModelInterface(null);
            int? versionToTake = null;
            if (savingType == CommContractsRequestSavingType.Renew || savingType == CommContractsRequestSavingType.ForcedRenew)
            {
                versionToTake = technorailReadModelInterface.GetCommercialContractLastContractVersionEvaded(contractCode);
                if (!versionToTake.HasValue)
                {
                    //Give error
                    throw new WorkflowOperationException(MessageCodesCommercialContracts.ERR_COMMCONTRACTORDER_RENEW_EVADED_VERSION_NOTFOUND.AddPar(contractCode));
                }
            }
            else
            {
                versionToTake = versionId;
            }

            return versionToTake;
        }

        public int GetOrderDuration(CommercialContractDetail contract, int minDaysToMonthRenew)
        {
            if (contract.IsDummyContract)
            {
                return contract.DurationMonth ?? 0;
            }
            else if (contract.ServiceRenewMonthlyFrequency == 0)
            {
                return contract.NextRenewServiceDate.HasValue && contract.ContractDate.HasValue
                    ? DateHelper.GetMounthDifferenceDefect(contract.NextRenewServiceDate.Value, GetContractExpirationDate(contract.ContractDate.Value, contract.DurationMonth.Value, contract.ServiceRenewMonthlyFrequency.Value,contract.IsFlexible, contract.ForcedActivationDate))
                    : contract.DurationMonth ?? 0;
            }
            else
            {
                if (!contract.ContractDate.HasValue)
                {
                    return contract.ServiceRenewMonthlyFrequency ?? 0;
                }
                else
                {
                    var expiredDate = GetContractExpirationDate(contract.ContractDate.Value, contract.DurationMonth.Value, contract.ServiceRenewMonthlyFrequency.Value,contract.IsFlexible, contract.ForcedActivationDate).Date;
                    var newRenewDay = contract.NextRenewServiceDate.Value.AddMonths(contract.ServiceRenewMonthlyFrequency.Value).Date;
                    if (newRenewDay <= expiredDate)
                    {
                        return contract.ServiceRenewMonthlyFrequency ?? 0;
                    }
                    else
                    {
                        int renewDuration = 0;
                        var partialRenewDate = contract.NextRenewServiceDate.Value.Date;
                        while (true)
                        {
                            if (partialRenewDate <= expiredDate && (expiredDate - partialRenewDate).TotalDays >= minDaysToMonthRenew)
                            {
                                partialRenewDate = partialRenewDate.AddMonths(1);
                                renewDuration++;
                            }
                            else
                            {
                                break;
                            }
                        }

                        return renewDuration;
                    }
                }
            }
        }
        public CommercialContractCalendarSpan GetOrderDurationDay(Aruba.Business.ReadModel.CommercialContract contract)
        {
            //calcolo fatturazione parziale
            //int ordersDurationDays = 0;
            CommercialContractCalendarSpan ordersDuration = new CommercialContractCalendarSpan();
            ordersDuration.Months = 0;
            ordersDuration.Days = 0;

            if (contract!=null && contract.ForcedActivationDate.HasValue && contract.NextRenewServiceDate.HasValue && contract.ContractExpirationDate.HasValue)
            {
                CommercialContractCalendarSpan difference = new CommercialContractCalendarSpan();

                if (contract.NextRenewServiceDate.Value < contract.ContractExpirationDate.Value)
                {
                    difference = DifferenceInMonthsAndDays(contract.NextRenewServiceDate.Value, contract.ContractExpirationDate.Value);

                    if ((difference.Months <= 0 || difference.Months < contract.BillingMonthlyFrequency || (contract.BillingMonthlyFrequency == 0 && difference.Months > 0)) && difference.Days > 0)
                    {
                        ordersDuration.Days = difference.Days;
                        ordersDuration.Months = difference.Months;
                    }
                }
            }

            return ordersDuration;
        }

        public CommercialContractCalendarSpan DifferenceInMonthsAndDays(DateTime startDate, DateTime endDate)
        {
            //Ensuring that the larger of two dates is the latter argument 
            if (startDate > endDate)
                return DifferenceInMonthsAndDays(endDate, startDate);

            //Start with getting the difference in months
            var months = 12 * (endDate.Year - startDate.Year) + endDate.Month - startDate.Month;

            int days;
            //Add the difference in months to the smaller of the two dates
            var addedMonths = startDate.AddMonths(months);
            if (addedMonths <= endDate)
                //So long as we can avoid negative numbers, just do the simple math
                days = endDate.Day - addedMonths.Day;
            else
            {
                //Otherwise, backoff by 1 months, and use the built in Subtract logic to get the number of days between the two dates
                months--;
                addedMonths = startDate.AddMonths(months);
                days = endDate.Subtract(addedMonths).Days;
            }

            CommercialContractCalendarSpan result = new CommercialContractCalendarSpan();
            result.Months = months;
            result.Days = days;

            return result;
        }
        public DateTime GetContractExpirationDate(DateTime contractEffectiveDate, int contractDuration, int billingMonthlyFrequency, bool? isFlexible, DateTime? forcedActivationDate)
        {
            DateTime expirationDate;

            if (forcedActivationDate.HasValue) contractEffectiveDate = forcedActivationDate.Value;
            
            //if (!isFlexible.GetValueOrDefault(false)) {
                if (billingMonthlyFrequency > 0)                
                {
                    expirationDate = contractEffectiveDate.Date;

                    int fullPeriods = contractDuration / billingMonthlyFrequency;
                    for (int periodCount = 1; periodCount <= fullPeriods; ++periodCount)
                    {
                        expirationDate = expirationDate.AddMonths(billingMonthlyFrequency);
                    }

                    if (contractDuration % billingMonthlyFrequency > 0)
                    {
                        int partialPeriodMonths = contractDuration - (fullPeriods * billingMonthlyFrequency);
                        expirationDate = expirationDate.AddMonths(partialPeriodMonths);
                    }
                }
                else
                {
                    expirationDate = contractEffectiveDate.Date.AddMonths(contractDuration);
                }
            /*}
            else
            {
                if (billingMonthlyFrequency > 0)
                {

                    expirationDate = contractEffectiveDate.Date;

                    int fullPeriods = contractDuration / billingMonthlyFrequency;
                    for (int periodCount = 1; periodCount <= fullPeriods; ++periodCount)
                    {
                        expirationDate = expirationDate.AddDays((billingMonthlyFrequency*30));
                    }

                    if (contractDuration % billingMonthlyFrequency > 0)
                    {
                        int partialPeriodMonths = contractDuration - (fullPeriods * billingMonthlyFrequency);
                        expirationDate = expirationDate.AddDays((partialPeriodMonths*30));
                    }
                }
                else
                {
                    expirationDate = contractEffectiveDate.Date.AddDays((contractDuration*30));
                }

            }*/
            return expirationDate;
        }
        public DateTime? GetNewExpirationDate(DTO.CommercialContractUpdate newContract)
        {
            var technorailReadModelInterface = new TECHNO_COMM_ReadModelInterface(null);
            Business.ReadModel.CommercialContract currentContract = technorailReadModelInterface.GetCommercialContract(newContract.ContractId.Value);

            int? newDuration = newContract.ContractDurationMonth;
            int? newBillingTypeId = newContract.BillingTypeId;
            DateTime? newExpirationDate = null;

            if (currentContract.ContractEffectiveDate.HasValue && newDuration.HasValue && newBillingTypeId.HasValue)
            {
                CommercialContractBillingType newBillingType = technorailReadModelInterface.GetCommercialContractBillingType(newBillingTypeId.Value);
                newExpirationDate = GetContractExpirationDate(currentContract.ContractEffectiveDate.Value, newDuration.Value, newBillingType.MonthlyFrequency,currentContract.IsFlexible, null);
            }

            return newExpirationDate;
        }
        public static string NormalizeEmail(string email) // in future find more suitable place for this...
        {
            return !string.IsNullOrWhiteSpace(email)
                ? email.Trim().ToLowerInvariant()
                : null;
        }
    }
}
