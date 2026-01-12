USE [ArubaCommSys]

BEGIN TRAN

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'DeleteBlackListItemByID')
	DROP PROCEDURE [dbo].[DeleteBlackListItemByID]
GO

CREATE PROCEDURE [dbo].[DeleteBlackListItemByID]
	@ItemID int,
	@Description nvarchar(1024) = NULL,
	@CreatedBy nvarchar(64) = NULL
AS
BEGIN
	UPDATE [dbo].[CUST_BlackListItems]
	SET [StatusID] = 3 /* Deleted */,
	[Description] = @Description,
	[CreatedOnUtc] = GETUTCDATE(),
	[CreatedBy] = @CreatedBy
	WHERE [ItemID] = @ItemID
END
GO

COMMIT TRAN
