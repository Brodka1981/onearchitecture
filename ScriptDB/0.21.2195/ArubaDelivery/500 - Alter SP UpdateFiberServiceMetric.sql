USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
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
    @IsProviderActivationWithinSla BIT,
    @IsArubaActivationWithinSla BIT,
    @IsPerformanceMeasurable BIT,
    @ActivationDurationDays INT,
    @ProviderPerformance INT,
    @NetPerformance INT,
    @ProviderSuspensionDays INT,
    @OloSuspensionDays INT,
    @OloDacDelayDays INT,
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
        IsProviderActivationWithinSla  = @IsProviderActivationWithinSla,
        IsArubaActivationWithinSla = @IsArubaActivationWithinSla,
        IsPerformanceMeasurable = @IsPerformanceMeasurable,
        ActivationDurationDays = @ActivationDurationDays,
        ProviderPerformance = @ProviderPerformance,
        NetPerformance = @NetPerformance,
        ProviderSuspensionDays = @ProviderSuspensionDays,
        OloSuspensionDays = @OloSuspensionDays,
        OloDacDelayDays = @OloDacDelayDays,
        IsFinalized = @IsFinalized,
        Errors = @Errors,
        LastUpdateDateUtc = GETUTCDATE()
    WHERE ServiceId = @ServiceId;

END