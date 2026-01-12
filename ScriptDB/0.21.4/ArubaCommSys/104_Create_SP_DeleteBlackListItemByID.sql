SET XACT_ABORT ON
BEGIN TRAN

USE [ArubaCommSys]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'DeleteBlackListItemByID')
	DROP PROCEDURE dbo.[DeleteBlackListItemByID]
GO

CREATE PROCEDURE [dbo].[DeleteBlackListItemByID]
	@ItemID int
AS
BEGIN
	DELETE FROM [dbo].[CUST_BlackListItems]
	WHERE ItemID = @ItemID
END
GO

COMMIT
GO