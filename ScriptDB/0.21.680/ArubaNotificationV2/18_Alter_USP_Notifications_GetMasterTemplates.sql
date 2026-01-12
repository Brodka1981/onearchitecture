SET XACT_ABORT ON
BEGIN TRAN
  
USE [ArubaNotificationV2]
GO

IF EXISTS (SELECT TOP 1 1 FROM sys.objects WHERE type = 'P' AND name = 'USP_Notifications_GetMasterTemplates')
	DROP PROCEDURE [dbo].[USP_Notifications_GetMasterTemplates]
GO

CREATE PROCEDURE [dbo].[USP_Notifications_GetMasterTemplates]
	@Contains NVARCHAR(255) = NULL,
	@StatusID INT = NULL,
	@Wrong INT = 0,

	@SortBy NVARCHAR(50),
	@SortMode NVARCHAR(50),
	@CurrentPage INT,
	@PageSize INT,	
	@TotRec INT = NULL OUTPUT
AS
BEGIN
	
	DECLARE @temp TABLE (
			[RowNum] INT PRIMARY KEY,
			[MasterTemplateID] [INT] NOT NULL,
			[MasterTemplateName] [VARCHAR](50) NOT NULL,
			[Description] [NVARCHAR](255) NOT NULL,
			[StatusID] [INT] NOT NULL,
			[CreatedOnUtc] [DATETIME] NOT NULL,
			[CreatedBy] [NVARCHAR](50) NOT NULL,
			[ModifiedOnUtc] [DATETIME] NULL,
			[ModifiedBy] [NVARCHAR](50) NULL,
			[WrongResources] [BIT] NOT NULL,
			[WrongSnippets] [BIT] NOT NULL,
			[ActiveReleases] XML
		);


INSERT INTO    @temp (
			   [MasterTemplateID]
		    ,  [MasterTemplateName]
			,  [Description]
		    ,  [StatusID]
		    ,  [CreatedOnUtc]
		    ,  [CreatedBy]
		    ,  [ModifiedOnUtc]
		    ,  [ModifiedBy]
			,  [WrongResources]
			,  [WrongSnippets]
			,  [ActiveReleases]
			,  [RowNum]
			)
	  SELECT q.[MasterTemplateID]
			,q.[MasterTemplateName]
			,q.[Description]
			,q.[StatusID]
			,q.[CreatedOnUtc]
			,q.[CreatedBy]
			,q.[ModifiedOnUtc]
			,q.[ModifiedBy]
			,q.[WrongResources]
			,q.[WrongSnippets]
			,  [dbo].[FN_Notifications_GetMasterTemplateActiveReleasesXML](q.[MasterTemplateID]) As [ActiveReleases]
			,  ROW_NUMBER() OVER (ORDER BY
					CASE WHEN @SortBy = 'MasterTemplateID'		AND @SortMode = 'ASC'	THEN q.[MasterTemplateID]	END ASC,
					CASE WHEN @SortBy = 'MasterTemplateName'	AND @SortMode = 'ASC'	THEN q.[MasterTemplateName]	END ASC,
					CASE WHEN @SortBy = 'Description'			AND @SortMode = 'ASC'	THEN q.[Description]		END ASC,
					CASE WHEN @SortBy = 'StatusID'				AND @SortMode = 'ASC'	THEN q.[StatusID]			END ASC,
					CASE WHEN @SortBy = 'CreatedOnUtc'			AND @SortMode = 'ASC'	THEN q.[CreatedOnUtc]		END ASC,
					CASE WHEN @SortBy = 'CreatedBy'				AND @SortMode = 'ASC'	THEN q.[CreatedBy]			END ASC,
					CASE WHEN @SortBy = 'ModifiedOnUtc'			AND @SortMode = 'ASC'	THEN q.[ModifiedOnUtc]		END ASC,
					CASE WHEN @SortBy = 'ModifiedBy'			AND @SortMode = 'ASC'	THEN q.[ModifiedBy]			END ASC,
					CASE WHEN @SortBy = 'WrongResources'		AND @SortMode = 'ASC'	THEN q.[WrongResources]		END ASC,
					CASE WHEN @SortBy = 'WrongSnippets'			AND @SortMode = 'ASC'	THEN q.[WrongSnippets]		END ASC,
					
					CASE WHEN @SortBy = 'MasterTemplateID'		AND @SortMode = 'DESC'	THEN q.[MasterTemplateID]	END DESC,
					CASE WHEN @SortBy = 'MasterTemplateName'	AND @SortMode = 'DESC'	THEN q.[MasterTemplateName]	END DESC,
					CASE WHEN @SortBy = 'Description'			AND @SortMode = 'DESC'	THEN q.[Description]		END DESC,
					CASE WHEN @SortBy = 'StatusID'				AND @SortMode = 'DESC'	THEN q.[StatusID]			END DESC,
					CASE WHEN @SortBy = 'CreatedOnUtc'			AND @SortMode = 'DESC'	THEN q.[CreatedOnUtc]		END DESC,
					CASE WHEN @SortBy = 'CreatedBy'				AND @SortMode = 'DESC'	THEN q.[CreatedBy]			END DESC,
					CASE WHEN @SortBy = 'ModifiedOnUtc'			AND @SortMode = 'DESC'	THEN q.[ModifiedOnUtc]		END DESC,
					CASE WHEN @SortBy = 'ModifiedBy'			AND @SortMode = 'DESC'	THEN q.[ModifiedBy]			END DESC,
					CASE WHEN @SortBy = 'WrongResources'		AND @SortMode = 'DESC'	THEN q.[WrongResources]		END DESC,
					CASE WHEN @SortBy = 'WrongSnippets'			AND @SortMode = 'DESC'	THEN q.[WrongSnippets]		END DESC
		       ) AS [RowNum]
		FROM (
			SELECT m.[MasterTemplateID]
				  ,m.[MasterTemplateName]
				  ,m.[Description]
				  ,m.[StatusID]
				  ,m.[CreatedOnUtc]
				  ,m.[CreatedBy]
				  ,m.[ModifiedOnUtc]
				  ,m.[ModifiedBy]
				  ,  CAST(
				    	ISNULL(
				    		(SELECT TOP 1 1 FROM     [MasterTemplateUsedResources] mur
				    				   LEFT JOIN     [Resources] r 
				    						  ON   r.[ResourceName] = mur.[ResourceName]
				    					   WHERE mur.[MasterTemplateID] = m.[MasterTemplateID]
				    						 AND   r.[ResourceID] IS NULL)
				    	, 0) 
				  	 As BIT) As [WrongResources]
				  ,  CAST(
				    	ISNULL(
				    		(SELECT TOP 1 1 FROM     [MasterTemplateUsedSnippets] mus
				    				   LEFT JOIN     [Snippets] s 
				    						  ON   s.[SnippetName] = mus.[SnippetName]
				    					   WHERE mus.[MasterTemplateID] = m.[MasterTemplateID]
				    						 AND ( s.[SnippetID] IS NULL
											  OR   s.[Parameters] != mus.[Parameters])
							 )
				    	, 0) 
				  	 As BIT) As [WrongSnippets]
			  FROM   [MasterTemplates] m
			 WHERE ((@StatusID IS NULL AND m.[StatusID] != 4 /* Deleted */) OR m.[StatusID] = @StatusID)
			   AND  (@Contains IS NULL
						OR m.[MasterTemplateName] LIKE '%' + @Contains + '%'
						OR m.[Description] LIKE '%' + @Contains + '%'
						OR m.[CreatedBy] LIKE @Contains + '%'
						OR m.[ModifiedBy] LIKE @Contains + '%'
					)
			 ) q
	   WHERE 
			(@Wrong IS NULL OR @Wrong = 0 OR q.[WrongResources] = 1 OR q.[WrongSnippets] = 1)

	 SELECT  [MasterTemplateID]
		    ,[MasterTemplateName]
			,[Description]
		    ,[StatusID]
		    ,[CreatedOnUtc]
		    ,[CreatedBy]
		    ,[ModifiedOnUtc]
		    ,[ModifiedBy]
			,[WrongResources]
			,[WrongSnippets]
			,[ActiveReleases]
	   FROM  @temp
	  WHERE (@CurrentPage IS NULL OR (RowNum >= ((@CurrentPage - 1) * @PageSize) + 1))
	    AND (@CurrentPage IS NULL OR (RowNum <= ((@CurrentPage) * @PageSize)));

	 SELECT  @TotRec = COUNT(*) FROM @temp;

END
GO

COMMIT TRAN
GO
