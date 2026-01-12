USE [ArubaMessageBroker]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[USP_SchedulerExecutions_Update]') AND type in (N'P', N'PC'))
BEGIN
EXEC dbo.sp_executesql @statement = N'CREATE PROCEDURE [dbo].[USP_SchedulerExecutions_Update] AS' 
END
GO


ALTER proc [dbo].[USP_SchedulerExecutions_Update] (
	@SchedulerExecutionsID int,

	@SchedulerID int,
	@StartDate datetime,
	@EndDate datetime,
	@IsSuccess bit,
	@WorkflowClassAssembly varchar(250),
	@WorkflowClassName varchar(250),
	@MessageBrokerRequest varchar(max),
	@WorkflowResult varchar(max),
	@Error varchar(max),
	@MessageID int,
	@ServerIP varchar(50),
	@ConsoleID varchar(50)	) as

update SchedulerExecutions set
	SchedulerID = @SchedulerID, 
	StartDate = @StartDate, 
	EndDate = @EndDate, 
	IsSuccess = @IsSuccess, 
	WorkflowClassAssembly = @WorkflowClassAssembly, 
	WorkflowClassName = @WorkflowClassName, 
	MessageBrokerRequest = @MessageBrokerRequest, 
	WorkflowResult = @WorkflowResult, 
	Error = @Error, 
	MessageID = @MessageID, 
	ServerIP = @ServerIP, 
	ConsoleID = @ConsoleID
where	SchedulerExecutionsID = @SchedulerExecutionsID

GO


