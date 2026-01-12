SET XACT_ABORT ON
BEGIN TRAN

USE [ArubaNotificationV2]
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[TemplateStatuses]') AND type = N'U')
BEGIN
	CREATE TABLE [dbo].[TemplateStatuses](
		[StatusID] [INT] NOT NULL,
		[Name] [VARCHAR] (100) NOT NULL,
		CONSTRAINT [PK_TemplateStatuses] PRIMARY KEY CLUSTERED ([StatusID] ASC)
			  WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) 
			    ON [PRIMARY]
	) ON [PRIMARY]

	INSERT INTO [TemplateStatuses] VALUES 
		(1, 'Active'),
		(2, 'ApprovedFromDraft'),
		(3, 'PostponedApprovedFromDraft'),
		(4, 'Deleted');
END
GO

COMMIT
GO
