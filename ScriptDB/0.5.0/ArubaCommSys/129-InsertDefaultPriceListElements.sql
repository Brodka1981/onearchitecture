/*
set xact_abort on
begin tran

use ArubaCommSys

declare @pl int = (select PriceListID from COMM_Brands where Name = 'WebSolutions');
declare @pid int;

set @pid = (select ProductID from COMM_Products where ProductCode = 'DOM-REDIRECT');
IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_PriceListElements] WHERE PriceListID = @pl and ProductID = @pid and PricingTypeID = 2
) INSERT INTO [dbo].[COMM_PriceListElements] (
	[Price], [DurationPeriods], [PeriodTypeID], [PricingTypeID], [ProductID], [StatusID], [PriceListID]
) VALUES (0.00,12,15,2,@pid,1,@pl)
IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_PriceListElements] WHERE PriceListID = @pl and ProductID = @pid and PricingTypeID = 3
) INSERT INTO [dbo].[COMM_PriceListElements] (
	[Price], [DurationPeriods], [PeriodTypeID], [PricingTypeID], [ProductID], [StatusID], [PriceListID]
) VALUES (0.00,12,15,3,@pid,1,@pl)

set @pid = (select ProductID from COMM_Products where ProductCode = 'DOM-ALIAS');
IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_PriceListElements] WHERE PriceListID = @pl and ProductID = @pid and PricingTypeID = 2
) INSERT INTO [dbo].[COMM_PriceListElements] (
	[Price], [DurationPeriods], [PeriodTypeID], [PricingTypeID], [ProductID], [StatusID], [PriceListID]
) VALUES (0.00,12,15,2,@pid,1,@pl)
IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_PriceListElements] WHERE PriceListID = @pl and ProductID = @pid and PricingTypeID = 3
) INSERT INTO [dbo].[COMM_PriceListElements] (
	[Price], [DurationPeriods], [PeriodTypeID], [PricingTypeID], [ProductID], [StatusID], [PriceListID]
) VALUES (0.00,12,15,3,@pid,1,@pl)

set @pid = (select ProductID from COMM_Products where ProductCode = 'DOM-DNS');
IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_PriceListElements] WHERE PriceListID = @pl and ProductID = @pid and PricingTypeID = 2
) INSERT INTO [dbo].[COMM_PriceListElements] (
	[Price], [DurationPeriods], [PeriodTypeID], [PricingTypeID], [ProductID], [StatusID], [PriceListID]
) VALUES (0.00,12,15,2,@pid,1,@pl)
IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_PriceListElements] WHERE PriceListID = @pl and ProductID = @pid and PricingTypeID = 3
) INSERT INTO [dbo].[COMM_PriceListElements] (
	[Price], [DurationPeriods], [PeriodTypeID], [PricingTypeID], [ProductID], [StatusID], [PriceListID]
) VALUES (0.00,12,15,3,@pid,1,@pl)

set @pid = (select ProductID from COMM_Products where ProductCode = 'DOM-PARK');
IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_PriceListElements] WHERE PriceListID = @pl and ProductID = @pid and PricingTypeID = 2
) INSERT INTO [dbo].[COMM_PriceListElements] (
	[Price], [DurationPeriods], [PeriodTypeID], [PricingTypeID], [ProductID], [StatusID], [PriceListID]
) VALUES (0.00,12,15,2,@pid,1,@pl)
IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_PriceListElements] WHERE PriceListID = @pl and ProductID = @pid and PricingTypeID = 3
) INSERT INTO [dbo].[COMM_PriceListElements] (
	[Price], [DurationPeriods], [PeriodTypeID], [PricingTypeID], [ProductID], [StatusID], [PriceListID]
) VALUES (0.00,12,15,3,@pid,1,@pl)

set @pid = (select ProductID from COMM_Products where ProductCode = 'WS-REG-COM.PR');
IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_PriceListElements] WHERE PriceListID = @pl and ProductID = @pid and PricingTypeID = 2
) INSERT INTO [dbo].[COMM_PriceListElements] (
	[Price], [DurationPeriods], [PeriodTypeID], [PricingTypeID], [ProductID], [StatusID], [PriceListID]
) VALUES (140.00,12,15,2,@pid,1,@pl)
IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_PriceListElements] WHERE PriceListID = @pl and ProductID = @pid and PricingTypeID = 3
) INSERT INTO [dbo].[COMM_PriceListElements] (
	[Price], [DurationPeriods], [PeriodTypeID], [PricingTypeID], [ProductID], [StatusID], [PriceListID]
) VALUES (140.00,12,15,3,@pid,1,@pl)

set @pid = (select ProductID from COMM_Products where ProductCode = 'CERTIFICATO-SSL');
IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_PriceListElements] WHERE PriceListID = @pl and ProductID = @pid and PricingTypeID = 2
) INSERT INTO [dbo].[COMM_PriceListElements] (
	[Price], [DurationPeriods], [PeriodTypeID], [PricingTypeID], [ProductID], [StatusID], [PriceListID]
) VALUES (100.00,12,15,2,@pid,1,@pl)
IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_PriceListElements] WHERE PriceListID = @pl and ProductID = @pid and PricingTypeID = 3
) INSERT INTO [dbo].[COMM_PriceListElements] (
	[Price], [DurationPeriods], [PeriodTypeID], [PricingTypeID], [ProductID], [StatusID], [PriceListID]
) VALUES (100.00,12,15,3,@pid,1,@pl)

set @pid = (select ProductID from COMM_Products where ProductCode = 'ASS-IP');
IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_PriceListElements] WHERE PriceListID = @pl and ProductID = @pid and PricingTypeID = 2
) INSERT INTO [dbo].[COMM_PriceListElements] (
	[Price], [DurationPeriods], [PeriodTypeID], [PricingTypeID], [ProductID], [StatusID], [PriceListID]
) VALUES (60.00,12,15,2,@pid,1,@pl)
IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_PriceListElements] WHERE PriceListID = @pl and ProductID = @pid and PricingTypeID = 3
) INSERT INTO [dbo].[COMM_PriceListElements] (
	[Price], [DurationPeriods], [PeriodTypeID], [PricingTypeID], [ProductID], [StatusID], [PriceListID]
) VALUES (60.00,12,15,3,@pid,1,@pl)

commit
*/