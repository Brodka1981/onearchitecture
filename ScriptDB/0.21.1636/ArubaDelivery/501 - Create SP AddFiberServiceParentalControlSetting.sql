USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'AddFiberServiceParentalControlSetting')
    DROP PROCEDURE [dbo].[AddFiberServiceParentalControlSetting]
GO

CREATE PROCEDURE [dbo].[AddFiberServiceParentalControlSetting]
(
    @ServiceId INT,
    @ParentalControlDnsServerId INT,
    @ParentalControlStatusId INT,
    @RequestedOnUtc DATETIME,
    @RequestedBy NVARCHAR(255),
    @ParentalControlSettingId INT OUTPUT
)
AS
BEGIN

    INSERT INTO FiberServiceParentalControlSettings (
        FiberServiceId,
        ParentalControlDnsServerId,
        ParentalControlStatusId,
        RequestedOnUtc,
        RequestedBy,
        UpdatedOnUtc
    )
    VALUES (
        @ServiceId,
        @ParentalControlDnsServerId,
        @ParentalControlStatusId,
        @RequestedOnUtc,
        @RequestedBy,
        @RequestedOnUtc
    )

    SET @ParentalControlSettingId = SCOPE_IDENTITY();

END