USE [ArubaCommSys]

BEGIN TRAN

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetBlackListItems')
	DROP PROCEDURE [dbo].[GetBlackListItems]
GO

CREATE PROCEDURE [dbo].[GetBlackListItems] (
	@Contains nvarchar(255),
	@ItemTypeID int,
	@StatusID int = null,
	@EntryTypeID int = null,

	@SortBy nvarchar(50),
	@SortMode nvarchar(50),
	@CurrentPage int,
	@PageSize int,	
	@TotRec int = NULL OUTPUT
)
AS
BEGIN
  SELECT @TotRec = COUNT(*)	FROM CUST_BlackListItems blis
		WHERE (@Contains IS NULL OR (
			blis.[Item] LIKE '%' + @Contains + '%' OR
			blis.[CreatedBy] LIKE '%' + @Contains + '%' OR
			blis.[Description] LIKE '%' + @Contains + '%'
			))
		AND (@ItemTypeID IS NULL OR blis.ItemTypeID = @ItemTypeID)
		AND ((@StatusID IS NULL AND blis.StatusID != 3 /* Deleted */) OR blis.StatusID = @StatusID)
		AND (@EntryTypeID IS NULL OR blis.EntryTypeID = @EntryTypeID);
 
  SELECT A.* FROM (
	  SELECT blis.[ItemID], blis.[Item], blis.[ItemTypeID], blis.[CreatedOnUtc], blis.[CreatedBy], blis.[Description], blis.[StatusID], blis.[EntryTypeID],
	  ROW_NUMBER() OVER ( ORDER BY
		CASE WHEN @SortBy = 'ItemID' AND @SortMode = 'ASC' THEN [ItemID] END ASC,
		CASE WHEN @SortBy = 'ItemID' AND @SortMode = 'DESC' THEN [ItemID] END DESC,
		CASE WHEN @SortBy = 'Item' AND @SortMode = 'ASC' THEN [Item] END ASC,
		CASE WHEN @SortBy = 'Item' AND @SortMode = 'DESC' THEN [Item] END DESC,
		CASE WHEN @SortBy = 'ItemTypeID' AND @SortMode = 'ASC' THEN [ItemTypeID] END ASC,
		CASE WHEN @SortBy = 'ItemTypeID' AND @SortMode = 'DESC' THEN [ItemTypeID] END DESC,
		CASE WHEN @SortBy = 'CreatedOnUtc' AND @SortMode = 'ASC' THEN [CreatedOnUtc] END ASC,
		CASE WHEN @SortBy = 'CreatedOnUtc' AND @SortMode = 'DESC' THEN [CreatedOnUtc] END DESC,
		CASE WHEN @SortBy = 'CreatedBy' AND @SortMode = 'ASC' THEN [CreatedBy] END ASC,
		CASE WHEN @SortBy = 'CreatedBy' AND @SortMode = 'DESC' THEN [CreatedBy] END DESC,
		CASE WHEN @SortBy = 'Description' AND @SortMode = 'ASC' THEN [Description] END ASC,
		CASE WHEN @SortBy = 'Description' AND @SortMode = 'DESC' THEN [Description] END DESC,
		CASE WHEN @SortBy = 'StatusID' AND @SortMode = 'ASC' THEN [StatusID] END ASC,
		CASE WHEN @SortBy = 'StatusID' AND @SortMode = 'DESC' THEN [StatusID] END DESC,
		CASE WHEN @SortBy = 'EntryTypeID' AND @SortMode = 'ASC' THEN [EntryTypeID] END ASC,
		CASE WHEN @SortBy = 'EntryTypeID' AND @SortMode = 'DESC' THEN [EntryTypeID] END DESC
		) AS RowNum
	  FROM [ArubaCommSys].[dbo].[CUST_BlackListItems] blis
	  WHERE (@Contains IS NULL OR (
			blis.[Item] LIKE '%' + @Contains + '%' OR
			blis.[CreatedBy] LIKE '%' + @Contains + '%' OR
			blis.[Description] LIKE '%' + @Contains + '%'
			))
		AND (@ItemTypeID IS NULL OR blis.ItemTypeID = @ItemTypeID)
		AND ((@StatusID IS NULL AND blis.StatusID != 3 /* Deleted */) OR blis.StatusID = @StatusID)
		AND (@EntryTypeID IS NULL OR blis.EntryTypeID = @EntryTypeID)
	  ) AS A
	 WHERE (@CurrentPage IS NULL OR (RowNum >= ((@CurrentPage) * @PageSize) + 1))
		AND (@CurrentPage IS NULL OR (RowNum <= ((@CurrentPage + 1) * @PageSize)))
END
GO

COMMIT TRAN
