USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'SetFiberServiceAppliedDiscount')
    DROP PROCEDURE [dbo].[SetFiberServiceAppliedDiscount]
GO

CREATE PROCEDURE [dbo].[SetFiberServiceAppliedDiscount]
(
    @ServiceId INT,
    @DiscountCode VARCHAR(50),
    @AppliedDuration INT = NULL,
    @IsCurrent BIT = 1,
    @StartDate DATETIME = NULL,
    @EndDate DATETIME = NULL
)
AS
BEGIN

    UPDATE FiberServiceAppliedDiscounts
    SET AppliedDuration = @AppliedDuration,
        IsCurrent = @IsCurrent,
        StartDate = @StartDate,
        EndDate = @EndDate
    WHERE FiberServiceId = @ServiceId AND DiscountCode = @DiscountCode AND IsCurrent = 1

END