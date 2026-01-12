USE [ArubaCommSys]

BEGIN TRAN

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[CUST_BlackListItemEntryTypes]') AND type in (N'U'))
BEGIN
	CREATE TABLE [dbo].[CUST_BlackListItemEntryTypes](
		[EntryTypeID] [int] NOT NULL,
		[Description] [nvarchar](50) NULL
	 CONSTRAINT [PK_CUST_BlackListItemEntryTypes] PRIMARY KEY CLUSTERED 
	(
		[EntryTypeID] ASC
	)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
	) ON [PRIMARY]

	INSERT INTO [dbo].[CUST_BlackListItemEntryTypes] VALUES
		(1, 'Manual'),
		(2, 'Auto')
END

COMMIT TRAN
