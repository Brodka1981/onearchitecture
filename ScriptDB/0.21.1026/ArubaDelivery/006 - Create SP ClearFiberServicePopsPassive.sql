USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'ClearFiberServicePopsPassive')
    DROP PROCEDURE [dbo].[ClearFiberServicePopsPassive]
GO

CREATE PROCEDURE [dbo].[ClearFiberServicePopsPassive]
AS
BEGIN

	DELETE FROM FiberServicePopsPassive

END