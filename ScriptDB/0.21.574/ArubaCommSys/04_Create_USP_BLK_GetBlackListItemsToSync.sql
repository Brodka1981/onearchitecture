SET XACT_ABORT ON
BEGIN TRAN
  
USE [ArubaCommSys]
GO

IF EXISTS (SELECT TOP 1 1 FROM sys.objects WHERE type = 'P' AND name = 'USP_BLK_GetBlackListItemsToSync')
	DROP PROCEDURE [dbo].[USP_BLK_GetBlackListItemsToSync]
GO

CREATE PROCEDURE [dbo].[USP_BLK_GetBlackListItemsToSync] (
	@FromDate DATETIME = NULL,
	@ItemTypeID INT = NULL,
	
	@CurrentPage INT,
	@PageSize INT,	
	@TotRec int = NULL OUTPUT	
)
AS
BEGIN

	DECLARE @temp TABLE (
		[RowNum] INT PRIMARY KEY,
		[ItemID] [INT] NOT NULL,
		[Item] [NVARCHAR](255) NULL,
		[ItemTypeID] [INT] NOT NULL,
		[CreatedOnUtc] [DATETIME] NOT NULL,
		[CreatedBy] [NVARCHAR](64) NOT NULL,
		[Description] [NVARCHAR](1024) NULL,
		[StatusID] [INT] NOT NULL,
		[EntryTypeID] [INT] NOT NULL
	);

	DECLARE @filters NVARCHAR(MAX) = N'',
			@parameters NVARCHAR(MAX) = N'
				@_FromDate DATETIME = NULL,
				@_ItemTypeID INT = NULL
				';

	DECLARE @query NVARCHAR(MAX) = N'
	  SELECT 
			 b.[ItemID]
			,b.[Item]
			,b.[ItemTypeID]
			,b.[CreatedOnUtc]
			,b.[CreatedBy]
			,b.[Description]
			,b.[StatusID]
			,b.[EntryTypeID]
			,  ROW_NUMBER() OVER (ORDER BY [ItemID] ASC) AS [RowNum]
	    FROM   [CUST_BlackListItems] b
	   WHERE   1 = 1
	   {FILTERS}
	   ;';


	/* Set filters */
	IF(@FromDate IS NOT NULL)	 SET @filters = @filters + N'  AND b.[CreatedOnUtc] >= @_FromDate';
	IF(@ItemTypeID IS NOT NULL)  SET @filters = @filters + N'  AND b.[ItemTypeID] = @_ItemTypeID';

	SELECT @query = REPLACE(@query, N'{FILTERS}', @filters);

	INSERT INTO @temp (
		 [ItemID]
		,[Item]
		,[ItemTypeID]
		,[CreatedOnUtc]
		,[CreatedBy]
		,[Description]
		,[StatusID]
		,[EntryTypeID]
		,[RowNum]
	) EXEC sp_executesql @query
		,@parameters
		,@_FromDate		= @FromDate
		,@_ItemTypeID 	= @ItemTypeID 
		;

	SELECT   [ItemID]
			,[Item]
			,[ItemTypeID]
			,[CreatedOnUtc]
			,[CreatedBy]
			,[Description]
			,[StatusID]
			,[EntryTypeID]
	   FROM  @temp
	  WHERE (@CurrentPage IS NULL OR (RowNum >= ((@CurrentPage - 1) * @PageSize) + 1))
	    AND (@CurrentPage IS NULL OR (RowNum <= ((@CurrentPage) * @PageSize)));

	 SELECT  @TotRec = COUNT(*) FROM @temp;
END
GO

COMMIT TRAN
GO
