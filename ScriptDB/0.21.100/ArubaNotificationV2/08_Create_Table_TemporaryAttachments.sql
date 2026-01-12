SET XACT_ABORT ON
BEGIN TRAN

USE [ArubaNotificationV2]
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[TemporaryAttachments]') AND type = N'U')
BEGIN
	CREATE TABLE [dbo].[TemporaryAttachments](
		[TempAttachmentID] [int] IDENTITY(1,1) NOT NULL,
		[FileID] [uniqueidentifier] NOT NULL UNIQUE,
		[FilePath] [nvarchar] (1000) NOT NULL,
		[FileName] [nvarchar] (1000) NOT NULL,
		[FileSize] [int] NOT NULL,
		[NotificationEventID] [int] NULL,
		[CreatedOnUtc] [datetime] NOT NULL,
		[CreatedBy] [nvarchar](50) NOT NULL,
	 CONSTRAINT [PK_TemporaryAttachments] PRIMARY KEY CLUSTERED ([TempAttachmentID] ASC)
	 	  WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) 
				ON [PRIMARY]
	) ON [PRIMARY]

END
GO

COMMIT
GO
