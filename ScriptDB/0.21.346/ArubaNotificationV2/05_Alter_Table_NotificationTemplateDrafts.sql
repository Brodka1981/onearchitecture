SET XACT_ABORT ON
BEGIN TRAN

USE [ArubaNotificationV2]
GO

IF EXISTS(SELECT TOP 1 1 FROM INFORMATION_SCHEMA.COLUMNS 
	WHERE TABLE_NAME = 'NotificationTemplateDrafts'
	AND COLUMN_NAME = 'UsedSnippets'
	AND DATA_TYPE = 'varchar')
BEGIN
	
	ALTER TABLE [dbo].[NotificationTemplateDrafts]
		ALTER COLUMN [UsedSnippets] [NVARCHAR] (MAX) NULL;

	UPDATE [dbo].[NotificationTemplateDrafts]
	SET [UsedSnippets] = (
			SELECT TOP 1 (
				SELECT  [SnippetName]
					   ,[Parameters]
				  FROM (
							SELECT  [ID] AS [SnippetName]
								   ,0 AS [Parameters]
							  FROM fnSplitter([UsedSnippets], '|')
					  ) AS snipts
				FOR XML PATH('UsedSnippet'), TYPE
			) FOR XML PATH('Items'), ROOT('UsedSnippetsCollection')
		);

END
GO

COMMIT
GO
