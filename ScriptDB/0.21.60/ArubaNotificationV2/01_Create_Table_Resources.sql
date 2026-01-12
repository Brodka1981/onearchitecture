SET XACT_ABORT ON
BEGIN TRAN

USE [ArubaNotificationV2]
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Resources]') AND type = N'U')
BEGIN
	CREATE TABLE [dbo].[Resources] (
		[ResourceID] [INT] IDENTITY(1,1) NOT NULL,
        [ResourceName] [VARCHAR] (50) NOT NULL UNIQUE, 
        [ResourceUrl] [NVARCHAR] (1000) NOT NULL, 
        [CreatedOnUtc] [DATETIME] NOT NULL, 
        [CreatedBy] [NVARCHAR] (50) NOT NULL, 
        [ModifiedOnUtc] [DATETIME] NULL, 
        [ModifiedBy] [NVARCHAR] (50) NULL,
		CONSTRAINT [PK_Resources] PRIMARY KEY CLUSTERED ([ResourceID] ASC)
			  WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) 
				ON [PRIMARY]
	) ON [PRIMARY]
END
GO

COMMIT
GO