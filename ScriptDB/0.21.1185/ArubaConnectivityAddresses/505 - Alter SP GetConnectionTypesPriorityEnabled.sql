USE [ArubaConnectivityAddresses]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'GetConnectionTypesPriorityEnabled')
    DROP PROCEDURE [dbo].[GetConnectionTypesPriorityEnabled]
GO

CREATE PROCEDURE [dbo].[GetConnectionTypesPriorityEnabled]
AS
BEGIN

	SELECT
		Id,
		[Name],
		Code,
		[Priority],
		[Enabled],
		CoverageNotificationEnabled
	FROM ConnectionTypesPriority
	WHERE [Enabled] = 1
	ORDER BY [Priority]

END