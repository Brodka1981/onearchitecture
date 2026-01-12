USE [ArubaMessageBroker]
GO

/****** Object:  StoredProcedure [dbo].[GetSslCertificateServicesWithItemSearch]    Script Date: 03/13/2015 12:42:03 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'USP_GetReportMessages')
	DROP PROCEDURE dbo.USP_GetReportMessages
GO

CREATE PROCEDURE [dbo].[USP_GetReportMessages]
	@CompanyID Int,
	@ReferenceID int,
	@ReferenceValue VARCHAR(100),	
	@MaxMessageID int
AS
BEGIN
	SET NOCOUNT ON;
	Set transaction isolation level read uncommitted;
	
	  SELECT TOP 11 [MessageID]
      ,[WorkflowClassAssembly]
      ,[WorkflowClassName]
      ,[WorkflowParameters]
      ,[IsAsync]
      ,[IsProcessed]
      ,[IsSuccess]
      ,[IsRunning]
      ,[IsToRetry]
      ,[NextAttempDelaySec]
      ,[CurrentStep]
      ,[TotalSteps]
      ,[CurrentAttemp]
      ,[MaxAttemps]
      ,[CanReverse]
      ,[CanRetry]
      ,[IsReversing]
      ,[HasError]
      ,[Error]
      ,[HasReverseError]
      ,[ReverseError]
      ,[IsReversed]
      ,[InsertDate]
      ,[UpdateDate]
      ,[StartDate]
      ,[EndDate]
      ,[ClientIP]
      ,[AppName]
      ,[Login]
      ,[CompanyID]
      ,[SessionID]
      ,[RequestID]
      ,[ReferenceID]
      ,[ReferenceValue]
      ,[Controller]
      ,[Action]
      ,[Version]
      ,[QueueConfigName]
      ,[Result]
      ,[MessageBrokerRequest]
      ,[ParentMessageID]
      ,[SysError]
      ,[InitialMsgProvider]
      ,[MsgProvider]
      ,[ServerIP]
      ,[ConsoleID]
      ,[CallerIP]	  
      FROM [dbo].MessageQueue M
	  where 
	  CompanyID = @CompanyID 
	  AND (@MaxMessageID is null or M.MessageID<=@MaxMessageID)
	  And (@ReferenceID is null or M.ReferenceID=@ReferenceID)
	  And (@ReferenceValue is null or M.ReferenceValue=@ReferenceValue)
	  order by M.MessageID desc

END

GO


