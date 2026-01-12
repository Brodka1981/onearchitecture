SET XACT_ABORT ON
BEGIN TRAN

USE [ArubaNotificationV2]
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[MasterTemplateHistory]') AND type = N'U')
BEGIN
	CREATE TABLE [dbo].[MasterTemplateHistory] (
		[MasterTemplateHistoryID] [INT] IDENTITY(1,1) NOT NULL,
		[MasterTemplateID] [INT] NOT NULL,
		[MasterTemplateName] [VARCHAR](50) NOT NULL,
		[Description] [NVARCHAR](255) NOT NULL,
		[StatusID] [INT] NOT NULL,
		[TemplateContent] [NVARCHAR](MAX) NOT NULL,
		[Note] [NVARCHAR](250) NULL,
		[CreatedOnUtc] [DATETIME] NOT NULL,
		[CreatedBy] [NVARCHAR](50) NOT NULL,
		[ModifiedOnUtc] [DATETIME] NULL,
		[ModifiedBy] [NVARCHAR](50) NULL,
		CONSTRAINT [PK_MasterTemplateHistory] PRIMARY KEY CLUSTERED ([MasterTemplateHistoryID] ASC)
			  WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) 
				ON [PRIMARY]
	) ON [PRIMARY]

	ALTER TABLE [dbo].[MasterTemplateHistory] WITH CHECK ADD CONSTRAINT [FK_MasterTemplateHistory_MasterTemplates] FOREIGN KEY ([MasterTemplateID])
	REFERENCES [dbo].[MasterTemplates] ([MasterTemplateID])
	ALTER TABLE [dbo].[MasterTemplateHistory] CHECK CONSTRAINT [FK_MasterTemplateHistory_MasterTemplates]

	ALTER TABLE [dbo].[MasterTemplateHistory] WITH CHECK ADD CONSTRAINT [FK_MasterTemplateHistory_TemplateStatuses] FOREIGN KEY ([StatusID])
	REFERENCES [dbo].[TemplateStatuses] ([StatusID])
	ALTER TABLE [dbo].[MasterTemplateHistory] CHECK CONSTRAINT [FK_MasterTemplateHistory_TemplateStatuses]

END
GO

COMMIT
GO
