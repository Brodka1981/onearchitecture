USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO


IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'GetFiberServiceReferralCodeToAssign')
    DROP PROCEDURE [dbo].[GetFiberServiceReferralCodeToAssign]
GO

CREATE PROCEDURE [dbo].[GetFiberServiceReferralCodeToAssign]
AS
BEGIN

    SELECT TOP 1 ReferralCode
    FROM FiberServiceReferralCodes WITH(UPDLOCK, READPAST)
    WHERE FiberServiceId IS NULL
    ORDER BY [Order]

END