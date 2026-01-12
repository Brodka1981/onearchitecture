USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'SetFiberServiceParentalControlSettingId')
    DROP PROCEDURE [dbo].[SetFiberServiceParentalControlSettingId]
GO

CREATE PROCEDURE [dbo].[SetFiberServiceParentalControlSettingId]
(
    @ServiceId INT,
    @ParentalControlSettingId INT
)
AS
BEGIN

    UPDATE FiberServices
    SET ParentalControlSettingId = @ParentalControlSettingId
    WHERE ServiceId = @ServiceId

END