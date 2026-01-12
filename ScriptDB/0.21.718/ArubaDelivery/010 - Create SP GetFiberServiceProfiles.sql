USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'GetFiberServiceProfiles')
    DROP PROCEDURE [dbo].[GetFiberServiceProfiles]
GO

CREATE PROCEDURE [dbo].[GetFiberServiceProfiles]
AS
BEGIN

	SELECT 
		FSP.FiberServiceProfileId,
		FSP.OFProfile,
		FSP.RadiusProfile,
		FST.Code AS TypeCode,
		FSP.AreaCode
	FROM FiberServiceProfiles FSP
	JOIN FiberServiceTypes FST ON FST.Id = FSP.FiberServiceTypeId

END