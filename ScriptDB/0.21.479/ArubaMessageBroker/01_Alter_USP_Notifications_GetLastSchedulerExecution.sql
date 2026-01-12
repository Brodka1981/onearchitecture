SET XACT_ABORT ON
BEGIN TRAN
  
USE [ArubaMessageBroker]
GO

IF EXISTS (SELECT TOP 1 1 FROM sys.objects WHERE type = 'P' AND name = 'USP_Notifications_GetLastSchedulerExecution')
	DROP PROCEDURE [dbo].[USP_Notifications_GetLastSchedulerExecution]
GO

CREATE PROCEDURE [dbo].[USP_Notifications_GetLastSchedulerExecution]
	@SchedulerName NVARCHAR(250),
	@IsSuccess BIT = NULL
AS
BEGIN
		DECLARE @SchedulerID INT
		SELECT @SchedulerID = [SchedulerID] FROM [Scheduler] WHERE [Name] = @SchedulerName

		SELECT TOP 1
			   se.[SchedulerExecutionsID]
			  ,se.[SchedulerID]
			  ,se.[StartDate]
			  ,se.[EndDate]
			  ,se.[IsSuccess]
			  ,se.[WorkflowClassAssembly]
			  ,se.[WorkflowClassName]
			  ,se.[MessageBrokerRequest]
			  ,se.[WorkflowResult]
			  ,se.[Error]
			  ,se.[MessageID]
			  ,se.[ServerIP]
			  ,se.[ConsoleID]
		  FROM    [SchedulerExecutions] se WITH (NOLOCK)
		 WHERE se.[SchedulerID] = @SchedulerID
		   AND   (@IsSuccess IS NULL OR se.[IsSuccess] = @IsSuccess)
	  ORDER BY se.[SchedulerExecutionsID] DESC

END
GO

COMMIT TRAN
GO
