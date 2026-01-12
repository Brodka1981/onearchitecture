SET XACT_ABORT ON
BEGIN TRAN

USE [ArubaNotificationV2]
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[MasterTemplateUsedResources]') AND type = N'U')
BEGIN
	CREATE TABLE [dbo].[MasterTemplateUsedResources] (
		[MasterTemplateID] [INT] NOT NULL,
		[ResourceName] [VARCHAR] (50) NOT NULL,
		CONSTRAINT [PK_MasterTemplateUsedResources] PRIMARY KEY CLUSTERED ([MasterTemplateID] ASC, [ResourceName] ASC)
			  WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) 
				ON [PRIMARY]
	) ON [PRIMARY]

	ALTER TABLE [dbo].[MasterTemplateUsedResources] WITH CHECK ADD CONSTRAINT [FK_MasterTemplateUsedResources_MasterTemplates] FOREIGN KEY ([MasterTemplateID])
	REFERENCES [dbo].[MasterTemplates] ([MasterTemplateID])
	ALTER TABLE [dbo].[MasterTemplateUsedResources] CHECK CONSTRAINT [FK_MasterTemplateUsedResources_MasterTemplates]

END
GO

COMMIT
GO
