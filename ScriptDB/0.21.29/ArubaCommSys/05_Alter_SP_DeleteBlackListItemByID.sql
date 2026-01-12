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
	
	DECLARE @statusID INT, @statusDesc VARCHAR(50) 
	SELECT @statusID = bl.[StatusID], @statusDesc = s.[Description]
		FROM [dbo].[CUST_BlackListItems] bl
		JOIN [dbo].[CUST_BlackListItemStatuses] s ON s.StatusID = bl.StatusID
		WHERE [ItemID] = @ItemID

	IF(@statusID = 3 /* Deleted */)
	BEGIN
		DECLARE @ErrDesc NVARCHAR(2047) = 'VLD_BLACKLIST_STATUS_NOT_ALLOWED|Specified status is not allowed.|' + @statusDesc;
		RAISERROR(@ErrDesc, 16, 1);
	END

	UPDATE [dbo].[CUST_BlackListItems]
	SET [StatusID] = 3 /* Deleted */,
	[Description] = @Description,
	[CreatedOnUtc] = GETUTCDATE(),
	[CreatedBy] = @CreatedBy
	WHERE [ItemID] = @ItemID
END
GO

COMMIT TRAN
