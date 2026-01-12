SET XACT_ABORT ON
BEGIN TRAN

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'InsertMySqlDBService')
	DROP PROCEDURE dbo.[InsertMySqlDBService]
GO

CREATE PROCEDURE [dbo].[InsertMySqlDBService]
	@ServiceID INT,
	@Hostname VARCHAR(512),
	@Username VARCHAR(512)
AS
BEGIN
	INSERT INTO [dbo].[MySqlDBServices]
	VALUES (@ServiceID, @Hostname, @Username)
END
GO
COMMIT