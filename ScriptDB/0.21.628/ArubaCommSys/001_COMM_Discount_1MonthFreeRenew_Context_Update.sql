
USE [ArubaCommSys]
GO

declare @DiscountCode Varchar(50);

set @DiscountCode = '1MONTHFREE_BASIC1_5_19A-RENEW'

if exists (select 1 from COMM_Discounts where DiscountCode = @DiscountCode and Context is not null)
begin
	update COMM_Discounts
	set Context = null
	where DiscountCode = @DiscountCode

	print(@DiscountCode + ' updated')
end


set @DiscountCode = '1MONTHFREE_BASIC2_5_19A-RENEW'

if exists (select 1 from COMM_Discounts where DiscountCode = @DiscountCode and Context is not null)
begin
	update COMM_Discounts
	set Context = null
	where DiscountCode = @DiscountCode

	print(@DiscountCode + ' updated')
end

set @DiscountCode = '1MONTHFREE_STD1_7_19A-RENEW'

if exists (select 1 from COMM_Discounts where DiscountCode = @DiscountCode and Context is not null)
begin
	update COMM_Discounts
	set Context = null
	where DiscountCode = @DiscountCode

	print(@DiscountCode + ' updated')
end

set @DiscountCode = '1MONTHFREE_STD2_7_19A-RENEW'

if exists (select 1 from COMM_Discounts where DiscountCode = @DiscountCode and Context is not null)
begin
	update COMM_Discounts
	set Context = null
	where DiscountCode = @DiscountCode

	print(@DiscountCode + ' updated')
end

set @DiscountCode = '1MONTHFREE_STD3_7_19A-RENEW'

if exists (select 1 from COMM_Discounts where DiscountCode = @DiscountCode and Context is not null)
begin
	update COMM_Discounts
	set Context = null
	where DiscountCode = @DiscountCode

	print(@DiscountCode + ' updated')
end

set @DiscountCode = '1MONTHFREE_PRO1_8_19A-RENEW'

if exists (select 1 from COMM_Discounts where DiscountCode = @DiscountCode and Context is not null)
begin
	update COMM_Discounts
	set Context = null
	where DiscountCode = @DiscountCode

	print(@DiscountCode + ' updated')
end

set @DiscountCode = '1MONTHFREE_PRO3_8_19A-RENEW'

if exists (select 1 from COMM_Discounts where DiscountCode = @DiscountCode and Context is not null)
begin
	update COMM_Discounts
	set Context = null
	where DiscountCode = @DiscountCode

	print(@DiscountCode + ' updated')
end

set @DiscountCode = '1MONTHFREE_PRO4_8_19A-RENEW'

if exists (select 1 from COMM_Discounts where DiscountCode = @DiscountCode and Context is not null)
begin
	update COMM_Discounts
	set Context = null
	where DiscountCode = @DiscountCode

	print(@DiscountCode + ' updated')
end

set @DiscountCode = '1MONTHFREE_PRO5_8_19A-RENEW'

if exists (select 1 from COMM_Discounts where DiscountCode = @DiscountCode and Context is not null)
begin
	update COMM_Discounts
	set Context = null
	where DiscountCode = @DiscountCode

	print(@DiscountCode + ' updated')
end

set @DiscountCode = '1MONTHFREE_PRO_STORAGE2_8_19A-RENEW'

if exists (select 1 from COMM_Discounts where DiscountCode = @DiscountCode and Context is not null)
begin
	update COMM_Discounts
	set Context = null
	where DiscountCode = @DiscountCode

	print(@DiscountCode + ' updated')
end

set @DiscountCode = '1MONTHFREE_PRO_STORAGE3_8_19A-RENEW'

if exists (select 1 from COMM_Discounts where DiscountCode = @DiscountCode and Context is not null)
begin
	update COMM_Discounts
	set Context = null
	where DiscountCode = @DiscountCode

	print(@DiscountCode + ' updated')
end

GO