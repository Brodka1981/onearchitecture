SET XACT_ABORT ON
BEGIN TRAN
  
USE [ArubaNotificationV2]
GO

IF EXISTS (SELECT TOP 1 1 FROM sys.objects WHERE type = 'P' AND name = 'USP_Notifications_GetReleases')
	DROP PROCEDURE [dbo].[USP_Notifications_GetReleases]
GO

CREATE PROCEDURE [dbo].[USP_Notifications_GetReleases]
	@Contains NVARCHAR(255) = NULL,
	@ServiceTypeCode VARCHAR(50) = NULL,
	@NotificationTypeCode VARCHAR(50) = NULL,
	@StatusID INT = NULL,
	@ReleasedFrom DATETIME = NULL,

	@SortBy NVARCHAR(50),
	@SortMode NVARCHAR(50),
	@CurrentPage INT,
	@PageSize INT,	
	@TotRec INT = NULL OUTPUT
AS
BEGIN
	
	DECLARE @temp TABLE (
			[RowNum] INT PRIMARY KEY,
			[ReleaseID] [INT] NOT NULL,
			[ReleaseName] [VARCHAR](100) NOT NULL,
			[StatusID] [INT] NOT NULL,
			[ReleaseNumber] [VARCHAR](50) NULL,
			[Description] [NVARCHAR](255) NULL,
			[TestQueue] [INT] NULL,
			[ExternalUrl] [NVARCHAR](1000) NULL,
			[ScriptVersion] [INT] NOT NULL,
			[ReleasedOnUtc] [DATETIME] NULL,
			[CreatedOnUtc] [DATETIME] NOT NULL,
			[CreatedBy] [NVARCHAR](50) NOT NULL,
			[ModifiedOnUtc] [DATETIME] NULL,
			[ModifiedBy] [NVARCHAR](50) NULL
		);


INSERT INTO    @temp (
			   [ReleaseID]
			,  [ReleaseName]
			,  [StatusID]
			,  [ReleaseNumber]
			,  [Description]
			,  [TestQueue]
			,  [ExternalUrl]
			,  [ScriptVersion]
			,  [ReleasedOnUtc]
			,  [CreatedOnUtc]
			,  [CreatedBy]
			,  [ModifiedOnUtc]
			,  [ModifiedBy]
			,  [RowNum]
			)
     SELECT  r.[ReleaseID]
			,r.[ReleaseName]
			,r.[StatusID]
			,r.[ReleaseNumber]
			,r.[Description]
			,r.[TestQueue]
			,r.[ExternalUrl]
			,r.[ScriptVersion]
			,r.[ReleasedOnUtc]
			,r.[CreatedOnUtc]
			,r.[CreatedBy]
			,r.[ModifiedOnUtc]
			,r.[ModifiedBy]
			,  ROW_NUMBER() OVER (ORDER BY
					CASE WHEN @SortBy = 'ReleaseID'			AND @SortMode = 'ASC'	THEN r.[ReleaseID]		END ASC,
					CASE WHEN @SortBy = 'ReleaseName'		AND @SortMode = 'ASC'	THEN r.[ReleaseName]	END ASC,
					CASE WHEN @SortBy = 'StatusID'			AND @SortMode = 'ASC'	THEN r.[StatusID]		END ASC,
					CASE WHEN @SortBy = 'ReleaseNumber'		AND @SortMode = 'ASC'	THEN r.[ReleaseNumber]	END ASC,
					CASE WHEN @SortBy = 'Description'		AND @SortMode = 'ASC'	THEN r.[Description]	END ASC,
					CASE WHEN @SortBy = 'TestQueue'			AND @SortMode = 'ASC'	THEN r.[TestQueue]		END ASC,
					CASE WHEN @SortBy = 'ExternalUrl'		AND @SortMode = 'ASC'	THEN r.[ExternalUrl]	END ASC,
					CASE WHEN @SortBy = 'ScriptVersion'		AND @SortMode = 'ASC'	THEN r.[ScriptVersion]	END ASC,
					CASE WHEN @SortBy = 'ReleasedOnUtc'		AND @SortMode = 'ASC'	THEN r.[ReleasedOnUtc]	END ASC,
					CASE WHEN @SortBy = 'CreatedOnUtc'		AND @SortMode = 'ASC'	THEN r.[CreatedOnUtc]	END ASC,
					CASE WHEN @SortBy = 'CreatedBy'			AND @SortMode = 'ASC'	THEN r.[CreatedBy]		END ASC,
					CASE WHEN @SortBy = 'ModifiedOnUtc'		AND @SortMode = 'ASC'	THEN r.[ModifiedOnUtc]	END ASC,
					CASE WHEN @SortBy = 'ModifiedBy'		AND @SortMode = 'ASC'	THEN r.[ModifiedBy]		END ASC,
					
					CASE WHEN @SortBy = 'ReleaseID'			AND @SortMode = 'DESC'	THEN r.[ReleaseID]		END DESC,
					CASE WHEN @SortBy = 'ReleaseName'		AND @SortMode = 'DESC'	THEN r.[ReleaseName]	END DESC,
					CASE WHEN @SortBy = 'StatusID'			AND @SortMode = 'DESC'	THEN r.[StatusID]		END DESC,
					CASE WHEN @SortBy = 'ReleaseNumber'		AND @SortMode = 'DESC'	THEN r.[ReleaseNumber]	END DESC,
					CASE WHEN @SortBy = 'Description'		AND @SortMode = 'DESC'	THEN r.[Description]	END DESC,
					CASE WHEN @SortBy = 'TestQueue'			AND @SortMode = 'DESC'	THEN r.[TestQueue]		END DESC,
					CASE WHEN @SortBy = 'ExternalUrl'		AND @SortMode = 'DESC'	THEN r.[ExternalUrl]	END DESC,
					CASE WHEN @SortBy = 'ScriptVersion'		AND @SortMode = 'DESC'	THEN r.[ScriptVersion]	END DESC,
					CASE WHEN @SortBy = 'ReleasedOnUtc'		AND @SortMode = 'DESC'	THEN r.[ReleasedOnUtc]	END DESC,
					CASE WHEN @SortBy = 'CreatedOnUtc'		AND @SortMode = 'DESC'	THEN r.[CreatedOnUtc]	END DESC,
					CASE WHEN @SortBy = 'CreatedBy'			AND @SortMode = 'DESC'	THEN r.[CreatedBy]		END DESC,
					CASE WHEN @SortBy = 'ModifiedOnUtc'		AND @SortMode = 'DESC'	THEN r.[ModifiedOnUtc]	END DESC,
					CASE WHEN @SortBy = 'ModifiedBy'		AND @SortMode = 'DESC'	THEN r.[ModifiedBy]		END DESC
		       ) AS [RowNum]
	   FROM    [Releases] r
	  WHERE   (@StatusID IS NULL OR r.[StatusID] = @StatusID)
	    AND   (@Contains IS NULL 
					OR r.[ReleaseName] LIKE '%' + @Contains + '%'
					OR r.[ReleaseNumber] LIKE '%' + @Contains + '%'
					OR r.[Description] LIKE '%' + @Contains + '%'
			  )
		AND   (@ServiceTypeCode IS NULL OR EXISTS (
					SELECT TOP 1 1 
					  FROM [ReleaseNotifications] 
					 WHERE [ReleaseID] = r.[ReleaseID] 
					   AND [ServiceTypeCode] = @ServiceTypeCode
					)
			  )
		AND   (@NotificationTypeCode IS NULL OR EXISTS (
					SELECT TOP 1 1 
					  FROM [ReleaseNotifications] 
					 WHERE [ReleaseID] = r.[ReleaseID] 
					   AND [NotificationTypeCode] = @NotificationTypeCode
					)
			  )
		AND   (@ReleasedFrom IS NULL OR r.[ReleasedOnUtc] >= @ReleasedFrom)



	 SELECT  [ReleaseID]
			,[ReleaseName]
			,[StatusID]
			,[ReleaseNumber]
			,[Description]
			,[TestQueue]
			,[ExternalUrl]
			,[ScriptVersion]
			,[ReleasedOnUtc]
			,[CreatedOnUtc]
			,[CreatedBy]
			,[ModifiedOnUtc]
			,[ModifiedBy]
	   FROM  @temp
	  WHERE (@CurrentPage IS NULL OR (RowNum >= ((@CurrentPage - 1) * @PageSize) + 1))
	    AND (@CurrentPage IS NULL OR (RowNum <= ((@CurrentPage) * @PageSize)));

	 SELECT  @TotRec = COUNT(*) FROM @temp;

END
GO

COMMIT TRAN
GO
