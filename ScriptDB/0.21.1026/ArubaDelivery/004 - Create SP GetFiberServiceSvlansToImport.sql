USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'GetFiberServiceSvlansToImport')
    DROP PROCEDURE [dbo].[GetFiberServiceSvlansToImport]
GO

CREATE PROCEDURE [dbo].[GetFiberServiceSvlansToImport]
AS
BEGIN

	SELECT
		FSSP.Pop,
		FSSP.Kit,
		FSSP.Svlan 
	FROM FiberServiceSvlansProvisioning FSSP
	LEFT JOIN FiberServiceSvlans FSS ON FSS.Pop = FSSP.Pop AND FSS.Svlan = FSSP.Svlan
	WHERE FSSP.Pop NOT IN (SELECT Pop FROM FiberServicePopsPassive)
		AND FSSP.ProvisioningStatus = 'Espletato'
		AND FSS.Pop IS NULL
	ORDER BY FSSP.Pop

END