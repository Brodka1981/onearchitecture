using Aruba.Business.ReadModel;
using Aruba.Workflow.Connectivity.PassiveInvoice.Etl.Models;
using Aruba.Workflow.Connectivity.PassiveInvoice.Etl.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using ReadModelEnums = Aruba.Business.ReadModel.Enums;

namespace Aruba.Workflow.Connectivity.PassiveInvoice.Etl
{
    public class ReconciliationItemHelper
    {
        private readonly PassiveInvoiceTryGetItemMatch itemMatch;
        private readonly PassiveInvoiceGetInvoiceItem item;
        private readonly PassiveInvoiceGetEntry entry;

        private DateTime itemPeriodStartDateAligned;
        private DateTime? itemPeriodEndDateAligned;

        public ReconciliationItemHelper(PassiveInvoiceTryGetItemMatch itemMatch, PassiveInvoiceGetInvoiceItem item, PassiveInvoiceGetEntry entry,
            List<PassiveInvoiceEntryBoundsStyle> entryBoundsStyles)
        {
            this.itemMatch = itemMatch;
            this.item = item;
            this.entry = entry;

            AlignDate(entryBoundsStyles);
        }

        private void AlignDate(List<PassiveInvoiceEntryBoundsStyle> entryBoundsStyles)
        {
            itemPeriodStartDateAligned = item.PeriodStart;
            itemPeriodEndDateAligned = item.PeriodEnd;

            if (entry.EntryTemporalTypeId != ReadModelEnums.PassiveInvoiceEntryTemporalType.Periodo)
            {
                return;
            }

            var entryBoundsStyle = entryBoundsStyles.First(x => x.PassiveInvoiceEntryBoundsStyleId == entry.EntryBoundsStyleId);

            // PeriodStart must be included
            if (!entryBoundsStyle.IsLowerIncluded)
            {
                itemPeriodStartDateAligned = itemPeriodStartDateAligned.AddDays(1);
            }

            // PeriodEnd must be included
            if (!entryBoundsStyle.IsUpperIncluded && itemPeriodEndDateAligned.HasValue)
            {
                itemPeriodEndDateAligned = itemPeriodEndDateAligned.Value.AddDays(-1);
            }
        }

        public ReconciliateRowResult CheckInvoiceItemDate()
        {
            if (!itemPeriodStartDateAligned.Date.IsBetween(entry.ValidityStart.Date, entry.ValidityEnd.Date, true))
            {
                return ReconciliateRowResult.AsError(item.PassiveInvoiceItemId, ErrorCodes.R2_ValidityDateMismatch);
            }

            if (itemPeriodEndDateAligned.HasValue && !itemPeriodEndDateAligned.Value.Date.IsBetween(entry.ValidityStart.Date, entry.ValidityEnd.Date, true))
            {
                return ReconciliateRowResult.AsError(item.PassiveInvoiceItemId, ErrorCodes.R2_ValidityDateMismatch);
            }

            return null;
        }

        public ReconciliateRowResult CheckInvoiceItemPrice()
        {
            decimal expectedEntryUnitPrice, expectedEntryTotalPrice;
            var errorCode = GetExpectedEntryUnitPrice(out expectedEntryUnitPrice);

            if (errorCode != null)
            {
                return ReconciliateRowResult.AsError(item.PassiveInvoiceItemId, errorCode);
            }

            expectedEntryTotalPrice = expectedEntryUnitPrice * item.Quantity;

            if (item.UnitPrice != expectedEntryUnitPrice)
            {
                return ReconciliateRowResult.AsError(item.PassiveInvoiceItemId, ErrorCodes.R2_InvalidUnitPrice)
                    .WithExpectedPrice(expectedEntryUnitPrice, expectedEntryTotalPrice);
            }

            return ReconciliateRowResult.AsSuccess(item.PassiveInvoiceItemId)
                .WithExpectedPrice(expectedEntryUnitPrice, expectedEntryTotalPrice);
        }

        private ErrorCode GetExpectedEntryUnitPrice(out decimal expectedEntryUnitPrice)
        {
            expectedEntryUnitPrice = 0;

            if (entry.EntryTemporalTypeId == ReadModelEnums.PassiveInvoiceEntryTemporalType.Data)
            {
                expectedEntryUnitPrice = entry.UnitPrice;
                return null;
            }

            if (entry.EntryTemporalTypeId == ReadModelEnums.PassiveInvoiceEntryTemporalType.Periodo)
            {
                var referenceDays = entry.PassiveInvoiceEntryTypeId == ReadModelEnums.PassiveInvoiceEntryType.MonthlyFee
                    ? DateHelper.GetMonthDayCount(itemPeriodStartDateAligned, entry.EntryModeId.Value)
                    : DateHelper.GetYearDayCount(itemPeriodStartDateAligned, entry.EntryModeId.Value);

                decimal accrual;
                var errorCode = GetEntryAccrual(referenceDays, out accrual);
                if (errorCode != null)
                {
                    return errorCode;
                }

                expectedEntryUnitPrice = accrual;
                return null;
            }

            return null;
        }

        private ErrorCode GetEntryAccrual(int referenceDays, out decimal accrual)
        {
            accrual = 0;

            if (!itemPeriodEndDateAligned.HasValue)
            {
                return ErrorCodes.R2_PeriodEndMissing;
            }

            var itemPeriodDays = (itemPeriodEndDateAligned.Value.Date - itemPeriodStartDateAligned.Date).Days + 1;
            if (itemPeriodDays <= 0)
            {
                return ErrorCodes.R2_PeriodDateMismatch;
            }

            var entryPricePerDay = entry.UnitPrice / referenceDays;
            accrual = Math.Round(entryPricePerDay * itemPeriodDays, 2);
            return null;
        }
    }
}
