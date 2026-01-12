USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'GetFiberServiceAppliedDiscounts')
    DROP PROCEDURE [dbo].[GetFiberServiceAppliedDiscounts]
GO

CREATE PROCEDURE [dbo].[GetFiberServiceAppliedDiscounts]
(
    @ServiceId INT
)
AS
BEGIN
 
	SELECT
        DiscountCode,
        AppliedDuration
    FROM FiberServiceAppliedDiscounts
    WHERE FiberServiceId = @ServiceId
 
END