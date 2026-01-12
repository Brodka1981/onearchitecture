SET XACT_ABORT ON
BEGIN TRAN
  
USE [ArubaNotificationV2]
GO

IF EXISTS (SELECT TOP 1 1 FROM sys.objects WHERE type = 'P' AND name = 'USP_Notifications_GetSnippetVersions')
	DROP PROCEDURE [dbo].[USP_Notifications_GetSnippetVersions]
GO

CREATE PROCEDURE [dbo].[USP_Notifications_GetSnippetVersions]
	@SnippetID INT,
	@CurrentPage INT,
	@PageSize INT,	
	@TotRec INT = NULL OUTPUT
AS
BEGIN
	
	DECLARE @temp TABLE (
			[RowNum] INT PRIMARY KEY,
			[SnippetHistoryID] [INT] NOT NULL,
			[SnippetID] [INT] NOT NULL,
			[SnippetName] [VARCHAR](50) NOT NULL,
			[Description] [NVARCHAR](255) NOT NULL,
			[Deleted] [BIT] NOT NULL,
			[Note] [NVARCHAR](255) NULL,
			[CreatedOnUtc] [DATETIME] NOT NULL,
			[CreatedBy] [NVARCHAR](50) NOT NULL,
			[ModifiedOnUtc] [DATETIME] NULL,
			[ModifiedBy] [NVARCHAR](50) NULL
		);


 INSERT INTO   @temp (
			   [SnippetHistoryID]
			,  [SnippetID]
			,  [SnippetName]
			,  [Description]
			,  [Deleted]
			,  [Note]
			,  [CreatedOnUtc]
			,  [CreatedBy]
			,  [ModifiedOnUtc]
			,  [ModifiedBy]
			,  [RowNum]
			)
	  SELECT s.[SnippetHistoryID]
			,s.[SnippetID]
			,s.[SnippetName]
			,s.[Description]
			,s.[Deleted]
			,s.[Note]
			,s.[CreatedOnUtc]
			,s.[CreatedBy]
			,s.[ModifiedOnUtc]
			,s.[ModifiedBy]
			,  ROW_NUMBER() OVER (ORDER BY s.[SnippetHistoryID] DESC) AS [RowNum]
		FROM   [SnippetHistory] s
	   WHERE s.[SnippetID] = @SnippetID

	 SELECT  [SnippetHistoryID]
			,[SnippetID]
			,[SnippetName]
			,[Description]
			,[Deleted]
			,[Note]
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
