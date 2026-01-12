SET XACT_ABORT ON
BEGIN TRAN

USE [ArubaNotificationV2]
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[SnippetHistory]') AND type = N'U')
BEGIN
	CREATE TABLE [dbo].[SnippetHistory] (
		[SnippetHistoryID] [INT] IDENTITY(1,1) NOT NULL,
		[SnippetID] [INT] NOT NULL,
		[SnippetName] [VARCHAR](50) NOT NULL,
		[Description] [NVARCHAR](255) NOT NULL,
		[Snippet] [NVARCHAR](MAX) NOT NULL,
		[Deleted] [BIT] NOT NULL,
		[Note] [NVARCHAR](250) NULL,
		[CreatedOnUtc] [DATETIME] NOT NULL,
		[CreatedBy] [NVARCHAR](50) NOT NULL,
		[ModifiedOnUtc] [DATETIME] NULL,
		[ModifiedBy] [NVARCHAR](50) NULL,
		CONSTRAINT [PK_SnippetHistory] PRIMARY KEY CLUSTERED ([SnippetHistoryID] ASC)
			  WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) 
				ON [PRIMARY]
	) ON [PRIMARY]

	ALTER TABLE [dbo].[SnippetHistory] WITH CHECK ADD CONSTRAINT [FK_SnippetHistory_Snippets] FOREIGN KEY ([SnippetID])
	REFERENCES [dbo].[Snippets] ([SnippetID])
	ALTER TABLE [dbo].[SnippetHistory] CHECK CONSTRAINT [FK_SnippetHistory_Snippets]

END
GO

COMMIT
GO
