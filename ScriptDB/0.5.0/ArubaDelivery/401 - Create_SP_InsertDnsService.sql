SET XACT_ABORT ON
BEGIN TRAN

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'InsertDnsService')
	DROP PROCEDURE dbo.[InsertDnsService]
GO

CREATE PROCEDURE [dbo].[InsertDnsService]
	@ServiceID INT,
	@ZoneName VARCHAR(512),
	@AliasHost VARCHAR(512)
AS
BEGIN
	INSERT INTO [dbo].[DnsServices]
	VALUES (@ServiceID, @ZoneName, @AliasHost)
END
GO
COMMIT