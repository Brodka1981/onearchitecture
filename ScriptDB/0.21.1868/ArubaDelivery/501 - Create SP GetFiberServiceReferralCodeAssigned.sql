USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO


IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'GetFiberServiceReferralCodeAssigned')
    DROP PROCEDURE [dbo].[GetFiberServiceReferralCodeAssigned]
GO

CREATE PROCEDURE [dbo].[GetFiberServiceReferralCodeAssigned]
(
    @ServiceId INT
)
AS
BEGIN

    SELECT TOP 1 ReferralCode
    FROM FiberServiceReferralCodes WITH(NOLOCK)
    WHERE FiberServiceId = @ServiceId

END