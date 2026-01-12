SET XACT_ABORT ON
BEGIN TRAN

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'InsertPECMailboxService')
	DROP PROCEDURE dbo.[InsertPECMailboxService]
GO

CREATE PROCEDURE [dbo].[InsertPECMailboxService]
	@ServiceID INT,
	@PECMailboxName VARCHAR(512)
AS
BEGIN
	INSERT INTO [dbo].[PECMailboxServices]
	VALUES (@ServiceID, @PECMailboxName)
END
GO
COMMIT