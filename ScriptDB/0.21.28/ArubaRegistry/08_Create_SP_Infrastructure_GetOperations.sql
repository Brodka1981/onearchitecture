SET XACT_ABORT ON
BEGIN TRAN

USE [ArubaRegistry]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'Infrastructure_GetOperations')
	DROP PROCEDURE dbo.[Infrastructure_GetOperations]
GO

CREATE PROCEDURE [dbo].[Infrastructure_GetOperations] (
	@Contains nvarchar(255),
	@OperationId int,
	@PermissionId int,

	@SortBy nvarchar(50),
	@SortMode nvarchar(50),
	@CurrentPage int,
	@PageSize int,	
	@TotRec int = NULL OUTPUT
)
AS
BEGIN
	SELECT @TotRec = COUNT(*)
	FROM [ArubaRegistry].[dbo].[Operations] operations
	WHERE (@Contains IS NULL OR (operations.[OperationName] LIKE '%' + @Contains + '%') OR (operations.[ServiceName] LIKE '%' + @Contains + '%'))
		AND (@OperationId IS NULL OR operations.OperationID = @OperationId)
		AND (
			@PermissionId IS NULL 
			OR operations.OperationID IN (
				SELECT OperationID FROM [ArubaRegistry].[dbo].[OperationPermissions] opperms 
				WHERE opperms.PermissionId = @PermissionId
				AND (@OperationId IS NULL OR opperms.OperationID = @OperationId) 
			)
		);	
 
	SELECT A.* FROM (
		SELECT operations.[OperationID], operations.[ServiceName], operations.[OperationName],
		ROW_NUMBER() OVER ( ORDER BY
			CASE WHEN @SortBy = 'OperationID' AND @SortMode = 'ASC' THEN operations.[OperationID] END ASC,
			CASE WHEN @SortBy = 'OperationID' AND @SortMode = 'DESC' THEN operations.[OperationID] END DESC,
			CASE WHEN @SortBy = 'ServiceName' AND @SortMode = 'ASC' THEN operations.[ServiceName] END ASC,
			CASE WHEN @SortBy = 'ServiceName' AND @SortMode = 'DESC' THEN operations.[ServiceName] END DESC,
			CASE WHEN @SortBy = 'OperationName' AND @SortMode = 'ASC' THEN operations.[OperationName] END ASC,
			CASE WHEN @SortBy = 'OperationName' AND @SortMode = 'DESC' THEN operations.[OperationName] END DESC
		) AS RowNum
		FROM [ArubaRegistry].[dbo].[Operations] operations
		WHERE (@Contains IS NULL OR (operations.[OperationName] LIKE '%' + @Contains + '%') OR (operations.[ServiceName] LIKE '%' + @Contains + '%'))
			AND (@OperationId IS NULL OR operations.OperationID = @OperationId)
			AND (
			@PermissionId IS NULL 
			OR operations.OperationID IN (
				SELECT OperationID FROM [ArubaRegistry].[dbo].[OperationPermissions] opperms 
				WHERE opperms.PermissionId = @PermissionId
				AND (@OperationId IS NULL OR opperms.OperationID = @OperationId) 
			)
		)	
	) AS A
	WHERE (@CurrentPage IS NULL OR (RowNum >= ((@CurrentPage - 1) * @PageSize) + 1))
		AND (@CurrentPage IS NULL OR (RowNum <= ((@CurrentPage) * @PageSize)))
END
GO

COMMIT
GO