USE [ArubaCommSys]

BEGIN TRAN

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[CUST_BlackListItemsHistory]') AND type in (N'U'))
BEGIN
	CREATE TABLE [dbo].[CUST_BlackListItemsHistory](
		[HistoryID] [int] IDENTITY(1,1) NOT NULL,
		[ItemID] [int] NOT NULL,
		[Item] [nvarchar](255) NULL,
		[ItemTypeID] [int] NOT NULL,
		[CreatedOnUtc] [datetime] NOT NULL,
		[CreatedBy] [nvarchar](64) NOT NULL,
		[Description] [nvarchar](1024) NULL,
		[StatusID] [int] NOT NULL,
		[EntryTypeID] [int] NOT NULL,
	 CONSTRAINT [PK_CUST_BlackListItemsHistory] PRIMARY KEY CLUSTERED 
	(
		[HistoryID] ASC
	)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
	) ON [PRIMARY]

	ALTER TABLE [dbo].[CUST_BlackListItemsHistory]  WITH CHECK ADD  CONSTRAINT [FK_CUST_BlackListItemsHistory_CUST_BlackListItems] FOREIGN KEY([ItemID])
	REFERENCES [dbo].[CUST_BlackListItems] ([ItemID])

	ALTER TABLE [dbo].[CUST_BlackListItemsHistory] CHECK CONSTRAINT [FK_CUST_BlackListItemsHistory_CUST_BlackListItems]

	--Pre populate table with current values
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
	FROM [dbo].[CUST_BlackListItems] ORDER BY [ItemID]
END

COMMIT TRAN
