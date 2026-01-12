USE [ArubaCommSys]

BEGIN TRAN

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'CreateBlackListItem')
	DROP PROCEDURE [dbo].[CreateBlackListItem]
GO

CREATE PROCEDURE [dbo].[CreateBlackListItem]
	@Item nvarchar(255),
	@ItemTypeID int,
	@CreatedBy nvarchar(64),
	@Description nvarchar(1024),
	@StatusID INT = 1,
	@EntryTypeID INT = 1
AS
BEGIN
	

	DECLARE @ExistsResult TABLE (ItemExist BIT);
	/* Store Result of SP [GetBlackListItemExist] in @ExistsResult variable */
	INSERT @ExistsResult EXECUTE [GetBlackListItemExist] @Item, @ItemTypeID; 
	IF EXISTS (SELECT ItemExist FROM @ExistsResult WHERE ItemExist = 1)
	BEGIN
		RAISERROR('VLD_BLACKLIST_ITEM_ALREADY_EXISTS|Item already exists.', 16, 1);
	END


	IF EXISTS (SELECT ItemID FROM [dbo].[CUST_BlackListItems] WHERE Item = @Item AND ItemTypeID = @ItemTypeID)
	BEGIN
		UPDATE [dbo].[CUST_BlackListItems]
		SET 
			 [CreatedOnUtc] = GETUTCDATE()
			,[CreatedBy] = @CreatedBy
			,[Description] = @Description
			,[StatusID] = @StatusID
			,[EntryTypeID] = @EntryTypeID
		WHERE
			 [Item] = @Item AND
			 [ItemTypeID] = @ItemTypeID
	END
	ELSE
	BEGIN
		INSERT INTO [dbo].[CUST_BlackListItems]
			([Item]
			,[ItemTypeID]
			,[CreatedOnUtc]
			,[CreatedBy]
			,[Description]
			,[StatusID]
			,[EntryTypeID])
		VALUES
			(@Item
			,@ItemTypeID
			,GETUTCDATE()
			,@CreatedBy
			,@Description
			,@StatusID
			,@EntryTypeID)
	END
END
GO

COMMIT TRAN
