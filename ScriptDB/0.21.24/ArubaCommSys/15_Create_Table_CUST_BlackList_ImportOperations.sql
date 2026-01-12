USE [ArubaCommSys]

BEGIN TRAN

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[CUST_BlackList_ImportOperations]') AND type in (N'U'))
BEGIN
	CREATE TABLE [dbo].[CUST_BlackList_ImportOperations](
		[OperationID] [int] IDENTITY(1,1) NOT NULL,
		[ServiceUrl] [nvarchar](255) NOT NULL,
		[ServiceUser] [nvarchar](50) NOT NULL,
		[IsRunning] [bit] NOT NULL,
		[StartDate] [datetime] NULL,
		[EndDate] [datetime] NULL,
		[UpdateDate] [datetime] NULL,
		[Progress] [int] NOT NULL,
		[ErrorMessage] [nvarchar](max) NULL,
	 CONSTRAINT [PK_CUST_BlackList_ImportOperations] PRIMARY KEY CLUSTERED 
	(
		[OperationID] ASC
	)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY],
	 CONSTRAINT [IX_CUST_BlackList_ImportOperations] UNIQUE NONCLUSTERED 
	(
		[ServiceUrl] ASC
	)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
	) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
END

COMMIT TRAN
