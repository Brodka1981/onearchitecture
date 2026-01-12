set XACT_ABORT on
begin tran
go

USE ArubaMessageBroker
GO
	
	DECLARE @InitDateAsString DATETIME = CAST(DATEPART(Year, GETDATE()) as VARCHAR)+'/'+CAST(DATEPART(Month, GETDATE()) as VARCHAR)+'/'+CAST(DATEPART(Day, GETDATE()) as VARCHAR)+' 12:00:00.000';
	DECLARE @Today DATETIME = GETDATE();
	DECLARE @Day INT = DATEPART(DAY, @Today);
	DECLARE @Month INT = DATEPART(MONTH, @Today);
	DECLARE @Year INT = DATEPART(Year, @Today);
	DECLARE @NextAsString VARCHAR(255) = CAST(@Year as VARCHAR)+'/'+CAST(@Month as VARCHAR)+'/'+CAST(@Day as VARCHAR)+' 12:00:00.000';

	DECLARE @Next DATETIME = CAST(@NextAsString as DATETIME)
	DECLARE @InitDate DATETIME = CAST(@InitDateAsString as DATETIME)

	DECLARE @UM char(2) = 'HH'
	declare @NextQuantity	int = 12;

	declare @SchedulerID int;
	declare @Name nvarchar(250) = 'CLOUD_VIES_REPORT';

select @SchedulerID = SchedulerID
from [ArubaMessageBroker].[dbo].[Scheduler]
where Name = @Name


	update Scheduler set NextDate = @Next, InitialDate = @InitDate, UM = @UM, NextQuantity = @NextQuantity
	where SchedulerID = @SchedulerID
go

commit
go


