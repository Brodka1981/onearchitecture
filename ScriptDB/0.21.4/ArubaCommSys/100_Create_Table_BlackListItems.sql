SET XACT_ABORT ON
BEGIN TRAN

USE [ArubaCommSys]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
SET ANSI_PADDING ON
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[CUST_BlackListItems]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[CUST_BlackListItems](
        [ItemID] [int] IDENTITY(1,1) NOT NULL,
        [Item] [nvarchar](255),
        [ItemTypeID] [int] NOT NULL,
        [CreatedOnUtc] DATETIME NOT NULL CONSTRAINT DF_CUST_BlackListItems_CreatedOnUtc_GETDATE DEFAULT GETUTCDATE(),
        [CreatedBy] [nvarchar](64) NOT NULL,
        [Description] [nvarchar](1024) NULL
     CONSTRAINT [PK_CUST_BlackListItems] PRIMARY KEY CLUSTERED 
    (
        [ItemID] ASC
    )WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
    ) ON [PRIMARY]
END
GO

--IF EXISTS (SELECT name from sys.indexes WHERE name = N'AK_CUST_BlackListItems_Item_ItemTypeID')
--BEGIN
	--DROP INDEX AK_BlackListItems_Item_ItemTypeID ON dbo.BlackListItems;
--END

IF NOT EXISTS (SELECT name from sys.indexes WHERE name = N'AK_CUST_BlackListItems_Item_ItemTypeID')
    CREATE UNIQUE INDEX AK_CUST_BlackListItems_Item_ItemTypeID ON dbo.CUST_BlackListItems(Item, ItemTypeID);
GO

COMMIT
GO