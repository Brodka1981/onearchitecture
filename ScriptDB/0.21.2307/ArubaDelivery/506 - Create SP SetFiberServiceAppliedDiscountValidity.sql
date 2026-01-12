USE [ArubaDelivery]
GO


SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'SetFiberServiceAppliedDiscountValidity')
    DROP PROCEDURE [dbo].[SetFiberServiceAppliedDiscountValidity]
GO

CREATE PROCEDURE [dbo].[SetFiberServiceAppliedDiscountValidity]
(
    @AppliedDiscountId INT,
    @IsCurrent BIT,
    @StartDate DATETIME,
    @EndDate DATETIME
)
AS
BEGIN

    UPDATE FiberServiceAppliedDiscounts
    SET IsCurrent = @IsCurrent,
        StartDate = @StartDate,
        EndDate = @EndDate
    WHERE FiberServiceAppliedDiscountId = @AppliedDiscountId

END
