USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
SET ANSI_PADDING ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'UpdateFiberServiceMetric')
    DROP PROCEDURE [dbo].[UpdateFiberServiceMetric]
GO

CREATE PROCEDURE [dbo].[UpdateFiberServiceMetric]
(
	@ServiceId INT,
	@ArubaActivationRequestDate DATETIME,
	@ArubaActivationCompleteDate DATETIME,
	@ProviderActivationRequestDate DATETIME,
	@ProviderActivationCompleteDate DATETIME,
	@AgreedActivationCompleteDate DATETIME,
	@ProviderActivationDurationDays INT,
	@ArubaActivationDurationDays INT,
	@ProviderActivationDelayDays INT,
	@ArubaActivationDelayDays INT,
	@IsFinalized BIT,
	@Errors VARCHAR(MAX)
)
AS
BEGIN
	SET NOCOUNT ON;

	UPDATE FiberServiceMetrics
	SET ArubaActivationRequestDate = @ArubaActivationRequestDate,
        ArubaActivationCompleteDate = @ArubaActivationCompleteDate,
        ProviderActivationRequestDate = @ProviderActivationRequestDate,
        ProviderActivationCompleteDate = @ProviderActivationCompleteDate,
        AgreedActivationCompleteDate = @AgreedActivationCompleteDate,
        ProviderActivationDurationDays = @ProviderActivationDurationDays,
        ArubaActivationDurationDays = @ArubaActivationDurationDays,
        ProviderActivationDelayDays = @ProviderActivationDelayDays,
        ArubaActivationDelayDays = @ArubaActivationDelayDays,
        IsFinalized = @IsFinalized,
        Errors = @Errors,
        LastUpdateDateUtc = GETUTCDATE()
	WHERE ServiceId = @ServiceId;

END
GO
