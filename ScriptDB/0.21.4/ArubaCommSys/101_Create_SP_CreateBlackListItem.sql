SET XACT_ABORT ON
BEGIN TRAN

USE [ArubaCommSys]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'CreateBlackListItem')
	DROP PROCEDURE dbo.[CreateBlackListItem]
GO

CREATE PROCEDURE [dbo].[CreateBlackListItem]
	--@ItemID INT OUTPUT,
	@Item nvarchar(255),
	@ItemTypeID int,
	@CreatedBy nvarchar(64),
	@Description nvarchar(1024)
AS
BEGIN
	INSERT INTO [dbo].[CUST_BlackListItems] ([Item], [ItemTypeID], [CreatedOnUtc],[CreatedBy], [Description])
	VALUES (@Item, @ItemTypeID, GETUTCDATE(), @CreatedBy, @Description)
	
	--SET @ItemID = SCOPE_IDENTITY()
END
GO

COMMIT
GO