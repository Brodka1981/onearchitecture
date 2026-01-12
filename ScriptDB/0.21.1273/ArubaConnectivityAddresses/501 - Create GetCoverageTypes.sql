USE [ArubaConnectivityAddresses]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'GetCoverageTypes')
	DROP PROCEDURE [dbo].[GetCoverageTypes]
GO

CREATE PROCEDURE [dbo].[GetCoverageTypes]
AS
BEGIN

	SELECT
		Code,
		[Priority],
		[Enabled],
		CoverageNotificationEnabled
	FROM CoverageTypes

END