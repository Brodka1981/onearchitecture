USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'GetFiberServiceRouterTypes')
    DROP PROCEDURE [dbo].[GetFiberServiceRouterTypes]
GO

CREATE PROCEDURE [dbo].[GetFiberServiceRouterTypes]
AS
BEGIN

    SELECT
        FiberServiceRouterTypeId AS RouterTypeId,
        Code,
        [Description],
        OFDeviceType,
        FiberServiceProviderId,
        DefaultCgnatState
    FROM FiberServiceRouterTypes

END