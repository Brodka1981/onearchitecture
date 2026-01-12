USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'GetFiberServiceKitsProvisioning')
    DROP PROCEDURE [dbo].[GetFiberServiceKitsProvisioning]
GO

CREATE PROCEDURE [dbo].[GetFiberServiceKitsProvisioning]
AS
BEGIN

	SELECT
		Kit,
		ProvinceCode
	FROM FiberServiceKitsProvisioning
 
END