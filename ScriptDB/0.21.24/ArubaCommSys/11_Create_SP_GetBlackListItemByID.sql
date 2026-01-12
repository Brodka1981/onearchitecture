USE [ArubaCommSys]

BEGIN TRAN

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetBlackListItemByID')
	DROP PROCEDURE [dbo].[GetBlackListItemByID]
GO

CREATE PROCEDURE [dbo].[GetBlackListItemByID]
	@ItemID int
AS
BEGIN
	SELECT
		 [ItemID]
		,[Item]
		,[ItemTypeID]
		,[CreatedOnUtc]
		,[CreatedBy]
		,[Description]
		,[StatusID]
		,[EntryTypeID]
	FROM [dbo].[CUST_BlackListItems]
	WHERE [ItemID] = @ItemID
END
GO

COMMIT TRAN
