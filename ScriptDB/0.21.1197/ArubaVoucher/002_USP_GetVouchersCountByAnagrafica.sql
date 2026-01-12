USE [ArubaVoucher]
GO
If object_id('[dbo].[USP_GetVouchersCountByAnagrafica]') is not null drop procedure [dbo].USP_GetVouchersCountByAnagrafica
GO
-- Example of Usage: declare @vouchersCount int exec USP_GetVouchersCountByAnagrafica @IDAnagrafica = 10847627, @vouchersCount = @vouchersCount output select @vouchersCount
CREATE PROCEDURE USP_GetVouchersCountByAnagrafica (
	  @IDAnagrafica int
	, @IDCurrency int = null
	, @IDVoucherType int = null
	, @onlyActive bit = 1
	, @vouchersCount int = 0 output
) AS

--declare @IDAnagrafica int = 10847627, @IDCurrency int = null, @onlyActive bit=1, @ItemsOnPage int = 10, @pageNumber int = 1
select @vouchersCount = count(*)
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
GO
