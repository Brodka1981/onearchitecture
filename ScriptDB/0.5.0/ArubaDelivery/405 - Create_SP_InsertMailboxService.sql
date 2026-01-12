SET XACT_ABORT ON
BEGIN TRAN

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'InsertMailboxService')
	DROP PROCEDURE dbo.[InsertMailboxService]
GO

CREATE PROCEDURE [dbo].[InsertMailboxService]
	@ServiceID INT,
	@MailboxName NVARCHAR(512)
AS
BEGIN
	INSERT INTO [dbo].[MailboxServices]
	VALUES (@ServiceID, @MailboxName)
END
GO
COMMIT