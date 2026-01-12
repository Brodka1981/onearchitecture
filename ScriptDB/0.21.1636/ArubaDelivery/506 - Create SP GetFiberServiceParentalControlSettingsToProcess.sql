USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'GetFiberServiceParentalControlSettingsToProcess')
    DROP PROCEDURE [dbo].[GetFiberServiceParentalControlSettingsToProcess]
GO

CREATE PROCEDURE [dbo].[GetFiberServiceParentalControlSettingsToProcess]
(
    @RequestedBeforeUtc DATETIME
)
AS
BEGIN

    SET XACT_ABORT ON

	DECLARE @processingId INT
	DECLARE @settingsToProcess TABLE (SettingId INT)

    BEGIN TRANSACTION

    UPDATE FiberServiceProcessingLocks
	SET AcquiredOnUtc = GETUTCDATE(),
		@processingId = ProcessingId = ProcessingId + 1
	WHERE LockId = 'PARENTAL_CONTROL_PROVISIONING'

	UPDATE FiberServiceParentalControlSettings
	SET ProcessingId = @processingId
	OUTPUT INSERTED.ParentalControlSettingId INTO @settingsToProcess
	WHERE IsProcessed = 0 AND RequestedOnUtc <= @RequestedBeforeUtc

    COMMIT

    SELECT
        S.ParentalControlSettingId,
		S.FiberServiceId,
		CAST(@processingId AS VARCHAR(255)) AS ProcessingId
    FROM FiberServiceParentalControlSettings S
	JOIN @settingsToProcess STP ON STP.SettingId = S.ParentalControlSettingId
	ORDER BY S.UpdatedOnUtc

END