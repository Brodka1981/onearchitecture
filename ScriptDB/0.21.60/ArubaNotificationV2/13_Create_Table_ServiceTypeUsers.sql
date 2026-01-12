SET XACT_ABORT ON
BEGIN TRAN

USE [ArubaNotificationV2]
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[ServiceTypeUsers]') AND type = N'U')
BEGIN
	CREATE TABLE [dbo].[ServiceTypeUsers] (
		[ServiceTypeUserID] [INT] IDENTITY(1,1) NOT NULL,
		[ServiceTypeID] [INT] NOT NULL,
		[Username] [NVARCHAR](50) NOT NULL,
		[CreatedOnUtc] [DATETIME] NOT NULL,
		[CreatedBy] [NVARCHAR](50) NOT NULL,
		CONSTRAINT [PK_ServiceTypeUsers] PRIMARY KEY CLUSTERED ([ServiceTypeUserID] ASC)
			  WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) 
				ON [PRIMARY],
		CONSTRAINT [UK_ServiceTypeUsers] UNIQUE NONCLUSTERED ([ServiceTypeID] ASC, [Username] ASC)
			  WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) 
			    ON [PRIMARY]
	) ON [PRIMARY]


	   ALTER TABLE [dbo].[ServiceTypeUsers] WITH CHECK 
	ADD CONSTRAINT [FK_ServiceTypeUsers_ServiceTypes] 
	   FOREIGN KEY ([ServiceTypeID])
		REFERENCES [dbo].[ServiceTypes] ([ServiceTypeID])

	   ALTER TABLE [dbo].[ServiceTypeUsers]
  CHECK CONSTRAINT [FK_ServiceTypeUsers_ServiceTypes] 

END
GO

COMMIT
GO
