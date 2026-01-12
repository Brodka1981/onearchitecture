USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'AddFiberServiceOperation')
    DROP PROCEDURE [dbo].[AddFiberServiceOperation]
GO

CREATE PROCEDURE [dbo].[AddFiberServiceOperation]
(	
	@FiberServiceWorkOrderId INT,
	@FiberServiceEventTypeId INT,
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
	@ProcessingAttempt INT,
	@FiberServiceOperationId INT OUTPUT
)
AS
BEGIN

	INSERT INTO FiberServiceOperations (
		FiberServiceWorkOrderId,
		FiberServiceEventTypeId,
		RequestDateUtc,
		RequestNotificationId,
		RequestNotificationDateUtc,
		RequestSuccess,
		RequestReasonCode,
		RequestReasonMessage,
		RequestPayload,
		RequestContent,
		ResponseSuccess,
		ResponseReasonCode,
		ResponseReasonMessage,
		ResponsePayload,
		ResponseContent,
		ProcessingSessionId,
		ProcessingMessageId,
		ProcessingDetails,
		ProcessingSuccess,
		ProcessingManualExecution,
		ProcessingAttempt
	)
	VALUES (
		@FiberServiceWorkOrderId,
		@FiberServiceEventTypeId,
		@RequestDateUtc,
		@RequestNotificationId,
		@RequestNotificationDateUtc,
		@RequestSuccess,
		@RequestReasonCode,
		@RequestReasonMessage,
		@RequestPayload,
		@RequestContent,
		@ResponseSuccess,
		@ResponseReasonCode,
		@ResponseReasonMessage,
		@ResponsePayload,
		@ResponseContent,
		@ProcessingSessionId,
		@ProcessingMessageId,
		@ProcessingDetails,
		@ProcessingSuccess,
		@ProcessingManualExecution,
		@ProcessingAttempt
	)

	SELECT @FiberServiceOperationId = SCOPE_IDENTITY();

END