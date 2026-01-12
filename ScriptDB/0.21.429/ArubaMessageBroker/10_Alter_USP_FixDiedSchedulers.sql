USE [ArubaMessageBroker]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[USP_FixDiedSchedulers]') AND type in (N'P', N'PC'))
BEGIN
EXEC dbo.sp_executesql @statement = N'CREATE PROCEDURE [dbo].[USP_FixDiedSchedulers] AS' 
END
GO


ALTER proc [dbo].[USP_FixDiedSchedulers] (
	@ConsoleID int,
	@CheckSchedulerRunningEffectiveSec int ) as

declare @dateNow datetime = getdate()

if isnull(@CheckSchedulerRunningEffectiveSec, 0) <= 300
	set @CheckSchedulerRunningEffectiveSec = 300

update Scheduler set
	IsRunning = 0
where	ConsoleID = @ConsoleID
and	Enabled = 1
and	@dateNow >= InitialDate
and	(@dateNow < ExpiryDate or ExpiryDate is null)
and	IsRunning = 1
and	datediff(s, UpdateDate, getdate()) > @CheckSchedulerRunningEffectiveSec

update Scheduler set
       IsRunning = 0
where  Enabled = 1
and    IsRunning = 1
and    NextDate <= dateadd(s, @CheckSchedulerRunningEffectiveSec * -1, getdate())

GO


