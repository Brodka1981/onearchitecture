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
    @AppliedDuration INT = NULL
)
AS
BEGIN
 
    UPDATE FiberServiceAppliedDiscounts
    SET AppliedDuration = @AppliedDuration
    WHERE FiberServiceId = @ServiceId AND DiscountCode = @DiscountCode

	IF @@ROWCOUNT = 0
	BEGIN

		INSERT INTO FiberServiceAppliedDiscounts (
			FiberServiceId,
			DiscountCode,
			AppliedDuration
		)
		VALUES (
			@ServiceId,
			@DiscountCode,
			@AppliedDuration
		)
		
	END
 
END