SET XACT_ABORT ON
BEGIN TRAN
  
USE [ArubaNotificationV2]
GO

IF EXISTS (SELECT TOP 1 1 FROM sys.objects WHERE type = 'P' AND name = 'USP_Notifications_GetSnippets')
	DROP PROCEDURE [dbo].[USP_Notifications_GetSnippets]
GO

CREATE PROCEDURE [dbo].[USP_Notifications_GetSnippets]
	@Contains NVARCHAR(255) = NULL,
	@Deleted BIT = NULL,

	@SortBy NVARCHAR(50),
	@SortMode NVARCHAR(50),
	@CurrentPage INT,
	@PageSize INT,	
	@TotRec INT = NULL OUTPUT
AS
BEGIN
	
	DECLARE @temp TABLE (
			[RowNum] INT PRIMARY KEY,
			[SnippetID] [INT] NOT NULL,
			[SnippetName] [VARCHAR](50) NOT NULL,
			[Description] [NVARCHAR](255) NOT NULL,
			[Parameters] [INT] NOT NULL,
			[Deleted] [BIT] NOT NULL,
			[CreatedOnUtc] [DATETIME] NOT NULL,
			[CreatedBy] [NVARCHAR](50) NOT NULL,
			[ModifiedOnUtc] [DATETIME] NULL,
			[ModifiedBy] [NVARCHAR](50) NULL,
			[ActiveReleases] XML
		);


 INSERT INTO   @temp (
			   [SnippetID]
			,  [SnippetName]
			,  [Description]
			,  [Parameters]
			,  [Deleted]
			,  [CreatedOnUtc]
			,  [CreatedBy]
			,  [ModifiedOnUtc]
			,  [ModifiedBy]
			,  [ActiveReleases]
			,  [RowNum]
			)
	  SELECT s.[SnippetID]
			,s.[SnippetName]
			,s.[Description]
			,s.[Parameters]
			,s.[Deleted]
			,s.[CreatedOnUtc]
			,s.[CreatedBy]
			,s.[ModifiedOnUtc]
			,s.[ModifiedBy]
			,  [dbo].[FN_Notifications_GetSnippetActiveReleasesXML](s.[SnippetName]) As [ActiveReleases]
			,  ROW_NUMBER() OVER (ORDER BY
					CASE WHEN @SortBy = 'SnippetID'		AND @SortMode = 'ASC'	THEN s.[SnippetID]		END ASC,
					CASE WHEN @SortBy = 'SnippetName'	AND @SortMode = 'ASC'	THEN s.[SnippetName]	END ASC,
					CASE WHEN @SortBy = 'Description'	AND @SortMode = 'ASC'	THEN s.[Description]	END ASC,
					CASE WHEN @SortBy = 'Parameters'	AND @SortMode = 'ASC'	THEN s.[Parameters]		END ASC,
					CASE WHEN @SortBy = 'Deleted'		AND @SortMode = 'ASC'	THEN s.[Deleted]		END ASC,
					CASE WHEN @SortBy = 'CreatedOnUtc'	AND @SortMode = 'ASC'	THEN s.[CreatedOnUtc]	END ASC,
					CASE WHEN @SortBy = 'CreatedBy'		AND @SortMode = 'ASC'	THEN s.[CreatedBy]		END ASC,
					CASE WHEN @SortBy = 'ModifiedOnUtc'	AND @SortMode = 'ASC'	THEN s.[ModifiedOnUtc]	END ASC,
					CASE WHEN @SortBy = 'ModifiedBy'	AND @SortMode = 'ASC'	THEN s.[ModifiedBy]		END ASC,

					CASE WHEN @SortBy = 'SnippetID'		AND @SortMode = 'DESC'	THEN s.[SnippetID]		END DESC,
					CASE WHEN @SortBy = 'SnippetName'	AND @SortMode = 'DESC'	THEN s.[SnippetName]	END DESC,
					CASE WHEN @SortBy = 'Description'	AND @SortMode = 'DESC'	THEN s.[Description]	END DESC,
					CASE WHEN @SortBy = 'Parameters'	AND @SortMode = 'DESC'	THEN s.[Parameters]		END DESC,
					CASE WHEN @SortBy = 'Deleted'		AND @SortMode = 'DESC'	THEN s.[Deleted]		END DESC,
					CASE WHEN @SortBy = 'CreatedOnUtc'	AND @SortMode = 'DESC'	THEN s.[CreatedOnUtc]	END DESC,
					CASE WHEN @SortBy = 'CreatedBy'		AND @SortMode = 'DESC'	THEN s.[CreatedBy]		END DESC,
					CASE WHEN @SortBy = 'ModifiedOnUtc'	AND @SortMode = 'DESC'	THEN s.[ModifiedOnUtc]	END DESC,
					CASE WHEN @SortBy = 'ModifiedBy'	AND @SortMode = 'DESC'	THEN s.[ModifiedBy]		END DESC
		       ) AS [RowNum]
		FROM   [Snippets] s
	   WHERE  (@Deleted IS NULL OR s.[Deleted] = @Deleted)
	     AND  (@Contains IS NULL
					OR s.[SnippetName] LIKE '%' + @Contains + '%'
					OR s.[Description] LIKE '%' + @Contains + '%'
					OR s.[CreatedBy] LIKE @Contains + '%'
					OR s.[ModifiedBy] LIKE @Contains + '%'
			   )

	 SELECT  [SnippetID]
			,[SnippetName]
			,[Description]
			,[Parameters]
			,[Deleted]
			,[CreatedOnUtc]
			,[CreatedBy]
			,[ModifiedOnUtc]
			,[ModifiedBy]
			,[ActiveReleases]
	   FROM  @temp
	  WHERE (@CurrentPage IS NULL OR (RowNum >= ((@CurrentPage - 1) * @PageSize) + 1))
	    AND (@CurrentPage IS NULL OR (RowNum <= ((@CurrentPage) * @PageSize)));

	 SELECT  @TotRec = COUNT(*) FROM @temp;

END
GO

COMMIT TRAN
GO
