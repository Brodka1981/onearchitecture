SET XACT_ABORT ON
BEGIN TRAN

USE [ArubaMessageBroker]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'USP_Infrastructure_GetReloadConfigCache')
	DROP PROCEDURE dbo.[USP_Infrastructure_GetReloadConfigCache]
GO

CREATE PROCEDURE [dbo].[USP_Infrastructure_GetReloadConfigCache]
AS
BEGIN
	SELECT TOP 1 ReloadConfigCacheID, ReloadCacheKey, LastReloadDate FROM ReloadConfigCache;
END
GO

COMMIT
GO
