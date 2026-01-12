USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'AddFiberServiceAppliedDiscount')
    DROP PROCEDURE [dbo].[AddFiberServiceAppliedDiscount]
GO

CREATE PROCEDURE [dbo].[AddFiberServiceAppliedDiscount]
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

    INSERT INTO FiberServiceAppliedDiscounts (
        FiberServiceId,
        DiscountCode,
        AppliedDuration,
        IsCurrent,
        StartDate,
        EndDate
    )
    VALUES (
        @ServiceId,
        @DiscountCode,
        @AppliedDuration,
        @IsCurrent,
        @StartDate,
        @EndDate
    )

END