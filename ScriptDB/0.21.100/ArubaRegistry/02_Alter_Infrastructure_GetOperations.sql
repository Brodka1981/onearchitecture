SET XACT_ABORT ON
BEGIN TRAN
  
USE [ArubaRegistry]
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'Infrastructure_GetOperations')
	DROP PROCEDURE [dbo].[Infrastructure_GetOperations]
GO

CREATE PROCEDURE [dbo].[Infrastructure_GetOperations] (
	@Contains nvarchar(255),
	@OperationId int,
	@PermissionId int,
	@UserId int,
	@RoleId int,

	@SortBy nvarchar(50),
	@SortMode nvarchar(50),
	@CurrentPage int,
	@PageSize int,	
	@TotRec int = NULL OUTPUT
)
AS
BEGIN
	
	DECLARE @temp TABLE (
		[RowNum] INT PRIMARY KEY,
		[OperationID] INT NOT NULL,
		[ServiceName] VARCHAR(64) NOT NULL,
		[OperationName] VARCHAR(64) NOT NULL
	)


	INSERT INTO @temp ([OperationID], [ServiceName], [OperationName], [RowNum])
	SELECT 
		o.[OperationID],
		o.[ServiceName],
		o.[OperationName],
		ROW_NUMBER() OVER ( ORDER BY
			CASE WHEN @SortBy = 'OperationID' AND @SortMode = 'ASC' THEN o.[OperationID] END ASC,
			CASE WHEN @SortBy = 'OperationID' AND @SortMode = 'DESC' THEN o.[OperationID] END DESC,
			CASE WHEN @SortBy = 'ServiceName' AND @SortMode = 'ASC' THEN o.[ServiceName] END ASC,
			CASE WHEN @SortBy = 'ServiceName' AND @SortMode = 'DESC' THEN o.[ServiceName] END DESC,
			CASE WHEN @SortBy = 'OperationName' AND @SortMode = 'ASC' THEN o.[OperationName] END ASC,
			CASE WHEN @SortBy = 'OperationName' AND @SortMode = 'DESC' THEN o.[OperationName] END DESC
		) AS RowNum
		FROM [Operations] o
		WHERE (@Contains IS NULL OR (o.[OperationName] LIKE '%' + @Contains + '%') OR (o.[ServiceName] LIKE '%' + @Contains + '%'))
			AND (@OperationId IS NULL OR o.[OperationID] = @OperationId)
			AND (@PermissionId IS NULL OR o.[OperationID] IN (
					SELECT [OperationID] FROM [OperationPermissions] op
					WHERE op.[PermissionId] = @PermissionId
					AND (@OperationId IS NULL OR op.[OperationID] = @OperationId)
				)
			)
			AND (@UserId IS NULL OR o.[OperationID] IN (
					SELECT DISTINCT op.[OperationID] FROM [UserRoles] ur
					INNER JOIN [RolePermissions] rp ON rp.[RoleID] = ur.[RoleID]
					INNER JOIN [OperationPermissions] op ON op.[PermissionID] = rp.[PermissionID]
					WHERE ur.[UserId] = @UserId
					AND (@RoleId IS NULL OR ur.[RoleID] = @RoleId)
					AND (@PermissionId IS NULL OR rp.[PermissionID] = @PermissionId)
					AND (@OperationId IS NULL OR op.[OperationID] = @OperationId)
				)
			)
			AND (@RoleId IS NULL OR o.[OperationID] IN (
					SELECT DISTINCT op.[OperationID] FROM [RolePermissions] rp
					INNER JOIN [OperationPermissions] op ON op.[PermissionID] = rp.[PermissionID]
					WHERE rp.[RoleID] = @RoleId
					AND (@PermissionId IS NULL OR rp.[PermissionID] = @PermissionId)
					AND (@OperationId IS NULL OR op.[OperationID] = @OperationId)
				)
			)


	SELECT [OperationID], [ServiceName], [OperationName]
	  FROM @temp
	 WHERE (@CurrentPage IS NULL OR (RowNum >= ((@CurrentPage - 1) * @PageSize) + 1))
	   AND (@CurrentPage IS NULL OR (RowNum <= ((@CurrentPage) * @PageSize)));

	SELECT @TotRec = COUNT(*) FROM @temp;

END
GO

COMMIT TRAN
GO
