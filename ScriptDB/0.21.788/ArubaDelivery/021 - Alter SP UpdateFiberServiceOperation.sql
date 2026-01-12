USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'UpdateFiberServiceOperation')
    DROP PROCEDURE [dbo].[UpdateFiberServiceOperation]
GO

CREATE PROCEDURE [dbo].[UpdateFiberServiceOperation]
(	
    @OperationId INT,
	@RequestDateUtc DATETIME,
	@RequestNotificationId VARCHAR(100),
	@RequestNotificationDateUtc DATETIME,
	@RequestSuccess BIT,
	@RequestReasonCode VARCHAR(50),
	@RequestReasonMessage VARCHAR(255),
	@RequestPayload NVARCHAR(MAX),
	@RequestContent NVARCHAR(MAX),
	@ResponseSuccess BIT,
	@ResponseReasonCode VARCHAR(50),
	@ResponseReasonMessage VARCHAR(255),
	@ResponsePayload NVARCHAR(MAX),
	@ResponseContent NVARCHAR(MAX),
	@ProcessingSessionId VARCHAR(50),
	@ProcessingMessageId INT,
	@ProcessingDetails NVARCHAR(MAX),
	@ProcessingSuccess BIT,
	@ProcessingManualExecution BIT,
	@ProcessingAttempt INT
)
AS
BEGIN
    
    UPDATE FiberServiceOperations
    SET RequestDateUtc = @RequestDateUtc,
		RequestNotificationId = @RequestNotificationId,
		RequestNotificationDateUtc = @RequestNotificationDateUtc,
		RequestSuccess = @RequestSuccess,
		RequestReasonCode = @RequestReasonCode,
		RequestReasonMessage = @RequestReasonMessage,
		RequestPayload = @RequestPayload,
		RequestContent = @RequestContent,
		ResponseSuccess = @ResponseSuccess,
		ResponseReasonCode = @ResponseReasonCode,
		ResponseReasonMessage = @ResponseReasonMessage,
		ResponsePayload = @ResponsePayload,
		ResponseContent = @ResponseContent,
		ProcessingSessionId = @ProcessingSessionId,
		ProcessingMessageId = @ProcessingMessageId,
		ProcessingDetails = @ProcessingDetails,
		ProcessingSuccess = @ProcessingSuccess,
		ProcessingManualExecution = @ProcessingManualExecution,
		ProcessingAttempt = @ProcessingAttempt
    WHERE FiberServiceOperationId = @OperationId
    
END