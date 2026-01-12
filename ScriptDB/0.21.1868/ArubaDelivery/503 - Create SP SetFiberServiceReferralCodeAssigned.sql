USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO


IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'SetFiberServiceReferralCodeAssigned')
    DROP PROCEDURE [dbo].[SetFiberServiceReferralCodeAssigned]
GO

CREATE PROCEDURE [dbo].[SetFiberServiceReferralCodeAssigned]
(
    @Code CHAR(5),
    @ServiceId INT,
    @Result INT OUTPUT
)
AS
BEGIN

    UPDATE FiberServiceReferralCodes
    SET FiberServiceId = @ServiceId
    WHERE ReferralCode = @Code AND FiberServiceId IS NULL

    SET @Result = @@ROWCOUNT

END