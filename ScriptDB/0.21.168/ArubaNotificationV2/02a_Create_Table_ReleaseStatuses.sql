SET XACT_ABORT ON
BEGIN TRAN

USE [ArubaNotificationV2]
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[ReleaseStatuses]') AND type = N'U')
BEGIN
	CREATE TABLE [dbo].[ReleaseStatuses] (
		[StatusID] [INT] NOT NULL,
		[Name] [varchar](100) NOT NULL,
		CONSTRAINT [PK_ReleaseStatuses] PRIMARY KEY CLUSTERED ([StatusID] ASC)
			  WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) 
				ON [PRIMARY]
	) ON [PRIMARY]


	INSERT INTO [ReleaseStatuses] VALUES
		(1, 'Developing'),
		(2, 'ToRelease'),
		(3, 'Released');

END
GO

COMMIT
GO
