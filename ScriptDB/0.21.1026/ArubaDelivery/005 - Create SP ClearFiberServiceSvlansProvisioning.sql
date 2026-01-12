USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'ClearFiberServiceSvlansProvisioning')
    DROP PROCEDURE [dbo].[ClearFiberServiceSvlansProvisioning]
GO

CREATE PROCEDURE [dbo].[ClearFiberServiceSvlansProvisioning]
AS
BEGIN

	DELETE FROM FiberServiceSvlansProvisioning

END