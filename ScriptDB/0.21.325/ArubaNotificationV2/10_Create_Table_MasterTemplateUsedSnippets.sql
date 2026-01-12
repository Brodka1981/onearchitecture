SET XACT_ABORT ON
BEGIN TRAN

USE [ArubaNotificationV2]
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[MasterTemplateUsedSnippets]') AND type = N'U')
BEGIN
	CREATE TABLE [dbo].[MasterTemplateUsedSnippets] (
		[MasterTemplateID] [INT] NOT NULL,
		[SnippetName] [VARCHAR](50) NOT NULL,
		CONSTRAINT [PK_MasterTemplateUsedSnippets] PRIMARY KEY CLUSTERED ([MasterTemplateID] ASC, [SnippetName] ASC)
			  WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) 
				ON [PRIMARY]
	) ON [PRIMARY]

	ALTER TABLE [dbo].[MasterTemplateUsedSnippets] WITH CHECK ADD CONSTRAINT [FK_MasterTemplateUsedSnippets_MasterTemplates] FOREIGN KEY ([MasterTemplateID])
	REFERENCES [dbo].[MasterTemplates] ([MasterTemplateID])
	ALTER TABLE [dbo].[MasterTemplateUsedSnippets] CHECK CONSTRAINT [FK_MasterTemplateUsedSnippets_MasterTemplates]

END
GO

COMMIT
GO
