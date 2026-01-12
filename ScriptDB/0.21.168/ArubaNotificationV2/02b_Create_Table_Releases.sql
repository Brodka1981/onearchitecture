SET XACT_ABORT ON
BEGIN TRAN

USE [ArubaNotificationV2]
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Releases]') AND type = N'U')
BEGIN
	CREATE TABLE [dbo].[Releases] (
		[ReleaseID] [INT] IDENTITY(1,1) NOT NULL,
		[ReleaseName] [VARCHAR](100) NOT NULL,
		[StatusID] [INT] NOT NULL,
		[ReleaseNumber] [VARCHAR](50) NULL,
		[Description] [NVARCHAR](255) NULL,
		[TestQueue] [INT] NULL,
		[ExternalUrl] [NVARCHAR](1000) NULL,
		[ReleasedOnUtc] [DATETIME] NULL,
		[CreatedOnUtc] [DATETIME] NOT NULL,
		[CreatedBy] [NVARCHAR](50) NOT NULL,
		[ModifiedOnUtc] [DATETIME] NULL,
		[ModifiedBy] [NVARCHAR](50) NULL,
		CONSTRAINT [PK_Releases] PRIMARY KEY CLUSTERED ([ReleaseID] ASC)
			  WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) 
				ON [PRIMARY],
		CONSTRAINT [UK_Releases] UNIQUE NONCLUSTERED ([ReleaseName] ASC)
			  WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) 
			    ON [PRIMARY]
	) ON [PRIMARY]

	ALTER TABLE [dbo].[Releases] WITH CHECK ADD CONSTRAINT [FK_Releases_ReleaseStatuses] FOREIGN KEY ([StatusID])
	REFERENCES [dbo].[ReleaseStatuses] ([StatusID])
	ALTER TABLE [dbo].[Releases] CHECK CONSTRAINT [FK_Releases_ReleaseStatuses]
END
GO

COMMIT
GO
