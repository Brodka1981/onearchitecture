USE [ArubaCommSys]

BEGIN TRAN

IF OBJECT_ID ('[dbo].[TRG_CUST_BlackListItems_CUST_BlackListItemsHistory]', 'TR') IS NOT NULL
    DROP TRIGGER [dbo].[TRG_CUST_BlackListItems_CUST_BlackListItemsHistory];
GO

CREATE TRIGGER [dbo].[TRG_CUST_BlackListItems_CUST_BlackListItemsHistory] 
	ON [dbo].[CUST_BlackListItems]
AFTER INSERT, UPDATE
AS
	SET NOCOUNT ON
	INSERT INTO [dbo].[CUST_BlackListItemsHistory]
        ([ItemID]
        ,[Item]
        ,[ItemTypeID]
        ,[CreatedOnUtc]
        ,[CreatedBy]
        ,[Description]
        ,[StatusID]
        ,[EntryTypeID])
	SELECT
		[ItemID]
        ,[Item]
        ,[ItemTypeID]
        ,[CreatedOnUtc]
        ,[CreatedBy]
        ,[Description]
        ,[StatusID]
        ,[EntryTypeID]
	FROM inserted
GO

COMMIT TRAN
