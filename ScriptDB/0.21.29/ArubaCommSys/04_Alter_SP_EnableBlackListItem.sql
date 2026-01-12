USE [ArubaCommSys]

BEGIN TRAN

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'EnableBlackListItem')
	DROP PROCEDURE [dbo].[EnableBlackListItem]
GO

CREATE PROCEDURE [dbo].[EnableBlackListItem]
	@ItemID int,
	@Enabled bit,
	@Description nvarchar(1024),
	@CreatedBy nvarchar(64)
AS
BEGIN
	
	DECLARE @statusID INT, @statusDesc VARCHAR(50) 
	SELECT @statusID = bl.[StatusID], @statusDesc = s.[Description]
		FROM [dbo].[CUST_BlackListItems] bl
		JOIN [dbo].[CUST_BlackListItemStatuses] s ON s.StatusID = bl.StatusID
		WHERE [ItemID] = @ItemID

	IF((@Enabled = 1 AND @statusID = 1 /* Enabled */) OR
	   (@Enabled = 0 AND @statusID = 2 /* Disabled */) OR
	    @statusID = 3 /* Deleted */)
	BEGIN
		DECLARE @ErrDesc NVARCHAR(2047) = 'VLD_BLACKLIST_STATUS_NOT_ALLOWED|Specified status is not allowed.|' + @statusDesc;
		RAISERROR(@ErrDesc, 16, 1);
	END


	UPDATE [dbo].[CUST_BlackListItems]
	SET [StatusID] = CASE @Enabled WHEN 1 THEN 1 /* Enabled */ ELSE 2 /* Disabled */ END,
		[Description] = @Description,
		[CreatedOnUtc] = GETUTCDATE(),
		[CreatedBy] = @CreatedBy
	WHERE [ItemID] = @ItemID
END
GO

COMMIT TRAN
