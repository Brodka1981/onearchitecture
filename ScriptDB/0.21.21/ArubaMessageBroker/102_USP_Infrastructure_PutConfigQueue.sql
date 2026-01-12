SET XACT_ABORT ON
BEGIN TRAN

USE [ArubaMessageBroker]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'USP_Infrastructure_PutConfigQueue')
	DROP PROCEDURE dbo.[USP_Infrastructure_PutConfigQueue]
GO

CREATE PROCEDURE [dbo].[USP_Infrastructure_PutConfigQueue]
	@Name varchar(50),
	@ConsumerInstances int
AS
BEGIN
	-- ReloadConfigCache
	IF NOT EXISTS (SELECT 1 FROM ReloadConfigCache WHERE ReloadConfigCacheID = 1) 
	BEGIN
		INSERT INTO ReloadConfigCache (ReloadConfigCacheID, ReloadCacheKey) VALUES (1, '1')
	END

	UPDATE [dbo].[ConfigQueue]
		SET ConsumerInstances = @ConsumerInstances
		WHERE [Name] = @Name
	
	-- Force cache refresh
	UPDATE ReloadConfigCache SET ReloadCacheKey = CONVERT(varchar(50), getdate(), 126) WHERE ReloadConfigCacheID = 1
END
GO

COMMIT
GO
