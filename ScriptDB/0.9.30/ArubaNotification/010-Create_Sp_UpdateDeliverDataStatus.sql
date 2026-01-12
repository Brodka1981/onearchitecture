SET XACT_ABORT ON
BEGIN TRAN

USE [ArubaNotification]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'UpdateDeliverDataStatus')
	DROP PROCEDURE dbo.UpdateDeliverDataStatus
GO



CREATE PROCEDURE [dbo].[UpdateDeliverDataStatus]
	@ID uniqueidentifier, 
	@StatusID int = null,
	@IsCopy bit = null,
	@LanguageID int = 1,
	@Title nvarchar(max) = null,
	@Content nvarchar(max) = null
AS
BEGIN

	UPDATE [dbo].[DeliverData]
	SET    [StatusID]=@StatusID, [ModifiedOnUtc] = GETUTCDATE(), [IsCopy] = @IsCopy, [LanguageID] = @LanguageID, [Title] = @Title, [Content] = @Content
	WHERE [ID]=@ID

END 

GO



COMMIT