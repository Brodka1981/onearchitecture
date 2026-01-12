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
	UPDATE [dbo].[CUST_BlackListItems]
	SET [StatusID] = CASE @Enabled WHEN 1 THEN 1 /* Enabled */ ELSE 2 /* Disabled */ END,
		[Description] = @Description,
		[CreatedOnUtc] = GETUTCDATE(),
		[CreatedBy] = @CreatedBy
	WHERE [ItemID] = @ItemID
END
GO

COMMIT TRAN
