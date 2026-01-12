USE [ArubaVoucher]
GO
If object_id('[dbo].[USP_GetVouchersByAnagrafica]') is not null drop procedure [dbo].[USP_GetVouchersByAnagrafica]
GO
-- Example of Usage: exec USP_GetVouchersByAnagrafica @IDAnagrafica = 10847627, @ItemsOnPage = 10, @pageNumber = 1
CREATE PROCEDURE USP_GetVouchersByAnagrafica (
	  @IDAnagrafica int
	, @IDCurrency int = null
	, @IDVoucherType int = null
	, @onlyActive bit = 1
	, @ItemsOnPage int = 10
	, @pageNumber int = 1
) AS

--declare @IDAnagrafica int = 10847627, @IDCurrency int = null, @IDVoucherType int = null, @onlyActive bit=1, @ItemsOnPage int = 10, @pageNumber int = 1
select vt.VoucherKey, vt.Description, vt.Url, vt.VoucherType, vt.Currency
	, Price = case when vt.VoucherType = 1 then vt.Price else v.DiscountValue * 100 end
	, v.DiscountTypeID
	, SentDate = IsNull(DATEADD(hh, DATEDIFF(hh, GETDATE(), GETUTCDATE()), vt.SentDate), v.CreatedOnUtc)
	, DutyDuration = case when vt.VoucherType = 3 then IsNull(DateDiff(day, IsNull(DATEADD(hh, DATEDIFF(hh, GETDATE(), GETUTCDATE()), vt.SentDate), v.CreatedOnUtc), vvrr.ValidityEndUtc), -1) else vt.DutyDuration end
	, VoucherStatusID = case 
		when IsNull(vvrr.ValidityEndUtc, getutcdate() + 1) <= getutcdate() then 1
		when IsNull(v.MaxNumberOfUses, 1) - IsNull(vuc.Used, 0) <= 0 then 2
		else 0 end
	, ValidityEndUtc = vvrr.ValidityEndUtc
	, ExpirationDate = case
		when case when vt.VoucherType = 3 then IsNull(DateDiff(day, IsNull(DATEADD(hh, DATEDIFF(hh, GETDATE(), GETUTCDATE()), vt.SentDate), v.CreatedOnUtc), vvrr.ValidityEndUtc), -1) else vt.DutyDuration end > 0 
		then DateAdd(day, case when vt.VoucherType = 3 then IsNull(DateDiff(day, IsNull(DATEADD(hh, DATEDIFF(hh, GETDATE(), GETUTCDATE()), vt.SentDate), v.CreatedOnUtc), vvrr.ValidityEndUtc), -1) else vt.DutyDuration end, IsNull(vt.SentDate, v.CreatedOnUtc))
		else null end
from sqldbaruba1.Technorail.dbo.W_ArubaVouchers vt
join Voucher v on v.Code = vt.VoucherKey
left join VoucherValidityRangeRule vvrr on vvrr.ID = (select Max(ID) from VoucherValidityRangeRule where VoucherID = v.ID)
left join (
	select VoucherID, Used = sum(CurrentNumberOfUses)
	from VoucherUseCount
	group by VoucherID
) vuc on vuc.VoucherID = v.ID
where vt.IDAnagrafica = @IDAnagrafica
	and (@IDCurrency is null or vt.Currency = @IDCurrency)
	and (@IDVoucherType is null or vt.VoucherType = @IDVoucherType)
	and (@onlyActive=0 
		or IsNull(vvrr.ValidityEndUtc, getutcdate() + 1) > getutcdate() -- not Expired
			and IsNull(v.MaxNumberOfUses, 1) - IsNull(vuc.Used, 0) > 0 -- not used
	)
order by vt.IDVoucher
OFFSET ((@pageNumber-1) * @ItemsOnPage) ROWS FETCH NEXT @ItemsOnPage ROWS ONLY
GO
