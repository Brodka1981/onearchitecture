SET XACT_ABORT ON
BEGIN TRAN

USE [ArubaNotificationV2]
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[MasterTemplates]') AND type = N'U')
BEGIN
	CREATE TABLE [dbo].[MasterTemplates] (
		[MasterTemplateID] [INT] IDENTITY(1,1) NOT NULL,
		[MasterTemplateName] [VARCHAR](50) NOT NULL,
		[Description] [NVARCHAR](255) NOT NULL,
		[StatusID] [INT] NOT NULL,
		[TemplateContent] [NVARCHAR](MAX) NOT NULL,
		[Note] [NVARCHAR](250) NULL,
		[CreatedOnUtc] [DATETIME] NOT NULL,
		[CreatedBy] [NVARCHAR](50) NOT NULL,
		[ModifiedOnUtc] [DATETIME] NULL,
		[ModifiedBy] [NVARCHAR](50) NULL,
		CONSTRAINT [PK_MasterTemplates] PRIMARY KEY CLUSTERED ([MasterTemplateID] ASC)
			  WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) 
				ON [PRIMARY],
		CONSTRAINT [UK_MasterTemplates] UNIQUE NONCLUSTERED ([MasterTemplateName] ASC)
			  WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) 
			    ON [PRIMARY]
	) ON [PRIMARY]

	ALTER TABLE [dbo].[MasterTemplates] WITH CHECK ADD CONSTRAINT [FK_MasterTemplates_TemplateStatuses] FOREIGN KEY ([StatusID])
	REFERENCES [dbo].[TemplateStatuses] ([StatusID])
	ALTER TABLE [dbo].[MasterTemplates] CHECK CONSTRAINT [FK_MasterTemplates_TemplateStatuses]

END
GO

COMMIT
GO
