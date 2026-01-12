set XACT_ABORT on
begin tran
go

USE ArubaMessageBroker
GO

	DECLARE @Tomorrow DATETIME = DATEADD(DAY, 1, GETDATE());
	DECLARE @Day INT = DATEPART(DAY, @Tomorrow);
	DECLARE @Month INT = DATEPART(MONTH, @Tomorrow);
	DECLARE @Year INT = DATEPART(Year, @Tomorrow);
	DECLARE @NextAsString VARCHAR(255) = CAST(@Year as VARCHAR)+'/'+CAST(@Month as VARCHAR)+'/'+CAST(@Day as VARCHAR)+' 08:00:00.000';

	DECLARE @Next DATETIME = CAST(@NextAsString as DATETIME)

	declare @SchedulerID int;
	declare @Name nvarchar(250) = 'CLOUD_VIES_REPORT';

select @SchedulerID = SchedulerID
from [ArubaMessageBroker].[dbo].[Scheduler]
where Name = @Name


	update Scheduler set NextDate = @Next
	where SchedulerID = @SchedulerID
go

commit
go


