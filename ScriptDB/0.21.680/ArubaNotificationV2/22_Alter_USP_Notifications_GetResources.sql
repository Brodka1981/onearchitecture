SET XACT_ABORT ON
BEGIN TRAN
  
USE [ArubaNotificationV2]
GO

IF EXISTS (SELECT TOP 1 1 FROM sys.objects WHERE type = 'P' AND name = 'USP_Notifications_GetResources')
	DROP PROCEDURE [dbo].[USP_Notifications_GetResources]
GO

CREATE PROCEDURE [dbo].[USP_Notifications_GetResources]
	@ResourceName VARCHAR(50) = NULL,
	@ResourceUrl NVARCHAR(1000) = NULL,

	@SortBy NVARCHAR(50),
	@SortMode NVARCHAR(50),
	@CurrentPage INT,
	@PageSize INT,	
	@TotRec INT = NULL OUTPUT
AS
BEGIN
	
	DECLARE @temp TABLE (
		[RowNum] INT PRIMARY KEY,
		[ResourceID] INT NOT NULL,
		[ResourceName] VARCHAR(50) NOT NULL,
		[ResourceUrl] NVARCHAR(1000) NOT NULL,
		[ActiveReleases] XML
	)

	INSERT INTO @temp ([ResourceID], [ResourceName], [ResourceUrl], [ActiveReleases], [RowNum])
		SELECT
			 [ResourceID]
			,[ResourceName]
			,[ResourceUrl]
			,[dbo].[FN_Notifications_GetResourceActiveReleasesXML]([ResourceName]) As [ActiveReleases]
			,ROW_NUMBER() OVER (ORDER BY
				CASE WHEN @SortBy = 'ResourceID'	AND @SortMode = 'ASC' THEN [ResourceID]		END ASC,
				CASE WHEN @SortBy = 'ResourceName'	AND @SortMode = 'ASC' THEN [ResourceName]	END ASC,
				CASE WHEN @SortBy = 'ResourceUrl'	AND @SortMode = 'ASC' THEN [ResourceUrl]	END ASC,

				CASE WHEN @SortBy = 'ResourceID'	AND @SortMode = 'DESC' THEN [ResourceID]	END DESC,
				CASE WHEN @SortBy = 'ResourceName'	AND @SortMode = 'DESC' THEN [ResourceName]	END DESC,
				CASE WHEN @SortBy = 'ResourceUrl'	AND @SortMode = 'DESC' THEN [ResourceUrl]	END DESC
			 ) AS RowNum
		FROM [Resources]
		WHERE
			(@ResourceName IS NULL OR [ResourceName] LIKE '%' + @ResourceName + '%')
			AND (@ResourceUrl IS NULL OR [ResourceUrl] LIKE '%' + @ResourceUrl + '%')


	SELECT [ResourceID], [ResourceName], [ResourceUrl], [ActiveReleases]
	  FROM @temp
	 WHERE (@CurrentPage IS NULL OR (RowNum >= ((@CurrentPage - 1) * @PageSize) + 1))
	   AND (@CurrentPage IS NULL OR (RowNum <= ((@CurrentPage) * @PageSize)));

	SELECT @TotRec = COUNT(*) FROM @temp;

END
GO

COMMIT TRAN
GO
