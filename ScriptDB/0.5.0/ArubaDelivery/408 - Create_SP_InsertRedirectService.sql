SET XACT_ABORT ON
BEGIN TRAN

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'InsertRedirectService')
	DROP PROCEDURE dbo.[InsertRedirectService]
GO

CREATE PROCEDURE [dbo].[InsertRedirectService]
	@ServiceID INT,
	@RedirectUrl VARCHAR(512)
AS
BEGIN
	INSERT INTO [dbo].[RedirectServices]
	VALUES (@ServiceID, @RedirectUrl)
END
GO
COMMIT