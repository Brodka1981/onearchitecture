USE [ArubaCommSys]

BEGIN TRAN

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[CUST_BlackListItemStatuses]') AND type in (N'U'))
BEGIN
	CREATE TABLE [dbo].[CUST_BlackListItemStatuses](
		[StatusID] [int] NOT NULL,
		[Description] [nvarchar](50) NULL
	 CONSTRAINT [PK_CUST_BlackListItemStatuses] PRIMARY KEY CLUSTERED 
	(
		[StatusID] ASC
	)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
	) ON [PRIMARY]

	INSERT INTO [dbo].[CUST_BlackListItemStatuses] VALUES
		(1, 'Enabled'),
		(2, 'Disabled'),
		(3, 'Deleted')
END

COMMIT TRAN
