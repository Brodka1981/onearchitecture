SET XACT_ABORT ON
BEGIN TRAN

USE [ArubaRegistry]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'Infrastructure_GetPermissions')
	DROP PROCEDURE dbo.[Infrastructure_GetPermissions]
GO

CREATE PROCEDURE [dbo].[Infrastructure_GetPermissions] (
	@Contains nvarchar(255),
	@PermissionId int,
	@OperationId int,
	@RoleId int,

	@SortBy nvarchar(50),
	@SortMode nvarchar(50),
	@CurrentPage int,
	@PageSize int,	
	@TotRec int = NULL OUTPUT
)
AS
BEGIN
	SELECT @TotRec = COUNT(*)	
	FROM [ArubaRegistry].[dbo].[Permissions] permissions
	WHERE (@Contains IS NULL OR (permissions.[Description] LIKE '%' + @Contains + '%'))
		AND (@PermissionId IS NULL OR permissions.PermissionID = @PermissionId)
		AND (
			@OperationId IS NULL 
			OR permissions.PermissionID IN (
				SELECT PermissionID FROM [ArubaRegistry].[dbo].[OperationPermissions] opperms 
				WHERE opperms.OperationID = @OperationId 
				AND (@PermissionId IS NULL OR opperms.PermissionID = @PermissionId)
			)
		)
		AND (
			@RoleId IS NULL 
			OR permissions.PermissionID IN (
				SELECT PermissionID FROM [ArubaRegistry].[dbo].RolePermissions roleperms 
				WHERE roleperms.RoleID = @RoleId 
				AND (@PermissionId IS NULL OR roleperms.PermissionID = @PermissionId)
			)
		);
 
	SELECT A.* FROM (
		SELECT permissions.[PermissionID], permissions.[Description], permissions.[UserDefined],
		ROW_NUMBER() OVER ( ORDER BY
			CASE WHEN @SortBy = 'PermissionID' AND @SortMode = 'ASC' THEN permissions.[PermissionID] END ASC,
			CASE WHEN @SortBy = 'PermissionID' AND @SortMode = 'DESC' THEN permissions.[PermissionID] END DESC,
			CASE WHEN @SortBy = 'Description' AND @SortMode = 'ASC' THEN permissions.[Description] END ASC,
			CASE WHEN @SortBy = 'Description' AND @SortMode = 'DESC' THEN permissions.[Description] END DESC,
			CASE WHEN @SortBy = 'UserDefined' AND @SortMode = 'ASC' THEN permissions.[UserDefined] END ASC,
			CASE WHEN @SortBy = 'UserDefined' AND @SortMode = 'DESC' THEN permissions.[UserDefined] END DESC
		) AS RowNum
	FROM [ArubaRegistry].[dbo].[Permissions] permissions
	WHERE (@Contains IS NULL OR (permissions.[Description] LIKE '%' + @Contains + '%'))
		AND (@PermissionId IS NULL OR permissions.PermissionID = @PermissionId)
		AND (
			@OperationId IS NULL 
			OR permissions.PermissionID IN (
				SELECT PermissionID FROM [ArubaRegistry].[dbo].[OperationPermissions] opperms 
				WHERE opperms.OperationID = @OperationId 
				AND (@PermissionId IS NULL OR opperms.PermissionID = @PermissionId)
			)
		)
		AND (
			@RoleId IS NULL 
			OR permissions.PermissionID IN (
				SELECT PermissionID FROM [ArubaRegistry].[dbo].RolePermissions roleperms 
				WHERE roleperms.RoleID = @RoleId 
				AND (@PermissionId IS NULL OR roleperms.PermissionID = @PermissionId)
			)
		)
	) AS A
	WHERE (@CurrentPage IS NULL OR (RowNum >= ((@CurrentPage - 1) * @PageSize) + 1))
		AND (@CurrentPage IS NULL OR (RowNum <= ((@CurrentPage) * @PageSize)))
END
GO

COMMIT
GO