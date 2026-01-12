SET XACT_ABORT ON
BEGIN TRAN

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'InsertSqlServerDBService')
	DROP PROCEDURE dbo.[InsertSqlServerDBService]
GO

CREATE PROCEDURE [dbo].[InsertSqlServerDBService]
	@ServiceID INT,
	@Hostname VARCHAR(512),
	@Username VARCHAR(512)
AS
BEGIN
	INSERT INTO [dbo].[SqlServerDBServices]
	VALUES (@ServiceID, @Hostname, @Username)
END
GO
COMMIT