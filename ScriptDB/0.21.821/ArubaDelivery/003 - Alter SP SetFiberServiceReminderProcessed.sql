USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'SetFiberServiceReminderProcessed')
    DROP PROCEDURE [dbo].[SetFiberServiceReminderProcessed]
GO

CREATE PROCEDURE [dbo].[SetFiberServiceReminderProcessed]
(
	@ServiceId INT,
	@ReminderCode VARCHAR(255),
	@ProcessedOnUtc DATETIME,
	@ReminderContext VARCHAR(255) = ''
)
AS
BEGIN

	UPDATE FiberServiceReminders
	SET ProcessedOnUtc = @ProcessedOnUtc
	WHERE FiberServiceId = @ServiceId AND ReminderCode = @ReminderCode AND ReminderContext = @ReminderContext

	IF @@ROWCOUNT = 0
	BEGIN

		INSERT INTO FiberServiceReminders (
			FiberServiceId,
			ReminderCode,
			ReminderContext,
			ProcessedOnUtc
		)
		VALUES (
			@ServiceId,
			@ReminderCode,
			@ReminderContext,
			@ProcessedOnUtc
		)
		
	END

END