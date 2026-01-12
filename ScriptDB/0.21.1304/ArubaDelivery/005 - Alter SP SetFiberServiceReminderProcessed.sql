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
    @ReminderContext VARCHAR(255) = '',
    @MatchReminderContext BIT = 1,
    @IsProcessingAborted BIT = NULL
)
AS
BEGIN

    IF @MatchReminderContext = 1
    BEGIN
        UPDATE FiberServiceReminders
        SET ProcessedOnUtc = @ProcessedOnUtc,
            IsProcessingAborted = @IsProcessingAborted
        WHERE FiberServiceId = @ServiceId AND ReminderCode = @ReminderCode AND ReminderContext = @ReminderContext
    END
    ELSE
    BEGIN
        UPDATE FiberServiceReminders
        SET ReminderContext = @ReminderContext,
            ProcessedOnUtc = @ProcessedOnUtc,
            IsProcessingAborted = @IsProcessingAborted
        WHERE FiberServiceId = @ServiceId AND ReminderCode = @ReminderCode
    END

    IF @@ROWCOUNT = 0
    BEGIN

        INSERT INTO FiberServiceReminders (
            FiberServiceId,
            ReminderCode,
            ReminderContext,
            ProcessedOnUtc,
            IsProcessingAborted
        )
        VALUES (
            @ServiceId,
            @ReminderCode,
            @ReminderContext,
            @ProcessedOnUtc,
            @IsProcessingAborted
        )

    END

END