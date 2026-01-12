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
		  FROM    [SchedulerExecutions] se
	INNER JOIN    [Scheduler] s
			ON  s.[SchedulerID] = se.[SchedulerID]
		 WHERE  s.[Name] = @SchedulerName
		   AND   (@IsSuccess IS NULL OR se.[IsSuccess] = @IsSuccess)
	  ORDER BY se.[SchedulerExecutionsID] DESC

END
GO

COMMIT TRAN
GO
