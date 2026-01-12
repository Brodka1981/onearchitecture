USE [ArubaCommSys]

BEGIN TRAN

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetBlackListItemHistory')
	DROP PROCEDURE [dbo].[GetBlackListItemHistory]
GO

CREATE PROCEDURE [dbo].[GetBlackListItemHistory]
	@ItemID int
AS
BEGIN
	SELECT
		 [HistoryID]
		,[ItemID]
		,[Item]
		,[ItemTypeID]
		,[CreatedOnUtc]
		,[CreatedBy]
		,[Description]
		,[StatusID]
		,[EntryTypeID]
	FROM [dbo].[CUST_BlackListItemsHistory]
	WHERE [ItemID] = @ItemID
END
GO

COMMIT TRAN
