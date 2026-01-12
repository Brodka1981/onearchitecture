USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO


IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'SetFiberServiceReferralCode')
    DROP PROCEDURE [dbo].[SetFiberServiceReferralCode]
GO

CREATE PROCEDURE [dbo].[SetFiberServiceReferralCode]
(
    @ServiceId INT,
    @Code NVARCHAR(15)
)
AS
BEGIN

    UPDATE FiberServices
    SET ReferralCode = @Code
    WHERE ServiceId = @ServiceId

END