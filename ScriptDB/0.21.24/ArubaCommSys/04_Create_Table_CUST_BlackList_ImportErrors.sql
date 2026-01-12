USE [ArubaCommSys]

BEGIN TRAN

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[CUST_BlackList_ImportErrors]') AND type in (N'U'))
BEGIN
	CREATE TABLE [dbo].[CUST_BlackList_ImportErrors](
		[ErrorID] [int] IDENTITY(1,1) NOT NULL,
		[OperationID] [int] NOT NULL,
		[Item] [nvarchar](255) NULL,
		[ItemTypeID] [int] NOT NULL,
		[Description] [nvarchar](1024) NULL,
		[Message] [nvarchar](MAX) NULL,
		[ImportBy] [nvarchar](64) NOT NULL,
		[ImportOnUtc] [datetime] NOT NULL,
	 CONSTRAINT [PK_CUST_BlackList_ImportErrors] PRIMARY KEY CLUSTERED 
	(
		[ErrorID] ASC
	)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
	) ON [PRIMARY]
END

COMMIT TRAN
