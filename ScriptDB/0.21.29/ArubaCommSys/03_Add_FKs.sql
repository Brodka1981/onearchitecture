USE [ArubaCommSys]

BEGIN TRANSACTION
GO

IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_CUST_BlackListItems_CUST_BlackListItemStatuses]') AND parent_object_id = OBJECT_ID(N'[dbo].[CUST_BlackListItems]'))
	ALTER TABLE [dbo].[CUST_BlackListItems]  WITH CHECK ADD  CONSTRAINT [FK_CUST_BlackListItems_CUST_BlackListItemStatuses] FOREIGN KEY ([StatusID]) REFERENCES [dbo].[CUST_BlackListItemStatuses] ([StatusID])
GO

IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_CUST_BlackListItems_CUST_BlackListItemEntryTypes]') AND parent_object_id = OBJECT_ID(N'[dbo].[CUST_BlackListItems]'))
	ALTER TABLE [dbo].[CUST_BlackListItems]  WITH CHECK ADD  CONSTRAINT [FK_CUST_BlackListItems_CUST_BlackListItemEntryTypes] FOREIGN KEY ([EntryTypeID]) REFERENCES [dbo].[CUST_BlackListItemEntryTypes] ([EntryTypeID])
GO

COMMIT
