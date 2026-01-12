USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'SetFiberServiceParentalControlSettingProcessingResult')
    DROP PROCEDURE [dbo].[SetFiberServiceParentalControlSettingProcessingResult]
GO

CREATE PROCEDURE [dbo].[SetFiberServiceParentalControlSettingProcessingResult]
(
    @ParentalControlSettingId INT,
    @ProcessingId VARCHAR(255),
    @StatusId INT,
    @IsProcessed BIT,
    @ProcessingDetails NVARCHAR(MAX) = NULL,
    @RadiusRequest NVARCHAR(MAX) = NULL,
    @RadiusResponse NVARCHAR(MAX) = NULL,
    @Result INT OUTPUT
)
AS
BEGIN

    UPDATE FiberServiceParentalControlSettings
    SET ParentalControlStatusId = @StatusId,
        IsProcessed = @IsProcessed,
        ProcessingDetails = @ProcessingDetails,
        ProcessingAttempt = ProcessingAttempt + 1,
        RadiusRequest = @RadiusRequest,
        RadiusResponse = @RadiusResponse,
        UpdatedOnUtc = GETUTCDATE()
    WHERE ParentalControlSettingId = @ParentalControlSettingId
        AND (@ProcessingId IS NULL AND ProcessingId IS NULL OR ProcessingId = @ProcessingId)
        AND IsProcessed = 0

    SET @Result = @@ROWCOUNT

    IF @Result = 0
        UPDATE FiberServiceParentalControlSettings SET IsRogue = 1 WHERE ParentalControlSettingId = @ParentalControlSettingId

END