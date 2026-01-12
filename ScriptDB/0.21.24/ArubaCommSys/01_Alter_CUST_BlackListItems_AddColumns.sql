USE [ArubaCommSys]

BEGIN TRAN

IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[CUST_BlackListItems]') AND Name = N'StatusID')
BEGIN
	ALTER TABLE [dbo].[CUST_BlackListItems] ADD
		StatusID int NOT NULL CONSTRAINT DF_CUST_BlackListItems_StatusID DEFAULT 1
END

IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[CUST_BlackListItems]') AND Name = N'EntryTypeID')
BEGIN
	ALTER TABLE [dbo].[CUST_BlackListItems] ADD
		EntryTypeID int NOT NULL CONSTRAINT DF_CUST_BlackListItems_EntryTypeID DEFAULT 1
END

COMMIT TRAN
