USE [ArubaMessageBroker]
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'USP_Pick_Next_Scheduler')
	DROP PROCEDURE [dbo].[USP_Pick_Next_Scheduler]	
GO

create proc [dbo].[USP_Pick_Next_Scheduler] (@ConsoleID int, @PreviousSchedulerID int) as
	
	begin tran
	
	declare @dateNow datetime = getdate(),
		@SchedulerID int,
		@HostIP nvarchar(250) = cast(connectionproperty('client_net_address') as nvarchar(50)),
		@HostName nvarchar(250) = cast(host_name() as nvarchar(250))
	
	select	top 1 @SchedulerID = SchedulerID
	from	Scheduler with(updlock, readpast)
	where	ConsoleID = @ConsoleID
	and	Enabled = 1
	and	isnull(IsRunning, 0) = 0
	and	@dateNow >= InitialDate
	and	(@dateNow < ExpiryDate or ExpiryDate is null)
	
	and	isnull(NextDate, InitialDate) < @dateNow
	and	(SchedulerID <> @PreviousSchedulerID or @PreviousSchedulerID is null)
	
	and	(@HostIP is null or FilterConsoleHostIP is null or len(FilterConsoleHostIP) = 0 or @HostIP like FilterConsoleHostIP)
	and	(@HostName is null or FilterConsoleHostName is null or len(FilterConsoleHostName) = 0 or @HostName like FilterConsoleHostName)

	order by isnull(NextDate, InitialDate), SchedulerID
	
	update Scheduler set
		IsRunning = 1,
		UpdateDate = @dateNow
	where	SchedulerID = @SchedulerID
	
	select	*
	from	Scheduler
	where	SchedulerID = @SchedulerID
	
	commit

GO


