USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO


IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'GetFiberServiceReferralReferrer')
    DROP PROCEDURE [dbo].[GetFiberServiceReferralReferrer]
GO

CREATE PROCEDURE [dbo].[GetFiberServiceReferralReferrer]
(
    @Code NVARCHAR(15)
)
AS
BEGIN

    SELECT
        ServiceId,
        ReferralCode
    FROM FiberServices
    WHERE ReferralCode = @Code

END