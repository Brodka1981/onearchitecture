SET XACT_ABORT ON
BEGIN TRAN

USE [ArubaRegistry]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'Infrastructure_GetRoles')
	DROP PROCEDURE dbo.[Infrastructure_GetRoles]
GO

CREATE PROCEDURE [dbo].[Infrastructure_GetRoles] (
	@Contains nvarchar(255),
	@RoleId int,

	@SortBy nvarchar(50),
	@SortMode nvarchar(50),
	@CurrentPage int,
	@PageSize int,	
	@TotRec int = NULL OUTPUT
)
AS
BEGIN
	SELECT @TotRec = COUNT(*)	FROM Roles roles
	WHERE (@Contains IS NULL OR (roles.[Description] LIKE '%' + @Contains + '%'))
		AND (@RoleId IS NULL OR roles.RoleID = @RoleId);	
 
	SELECT A.* FROM (
		SELECT roles.[RoleID], roles.[Description], roles.[UserDefined],
		ROW_NUMBER() OVER ( ORDER BY
			CASE WHEN @SortBy = 'RoleID' AND @SortMode = 'ASC' THEN [RoleID] END ASC,
			CASE WHEN @SortBy = 'RoleID' AND @SortMode = 'DESC' THEN [RoleID] END DESC,
			CASE WHEN @SortBy = 'Description' AND @SortMode = 'ASC' THEN [Description] END ASC,
			CASE WHEN @SortBy = 'Description' AND @SortMode = 'DESC' THEN [Description] END DESC,
			CASE WHEN @SortBy = 'UserDefined' AND @SortMode = 'ASC' THEN [UserDefined] END ASC,
			CASE WHEN @SortBy = 'UserDefined' AND @SortMode = 'DESC' THEN [UserDefined] END DESC
		) AS RowNum
	FROM [ArubaRegistry].[dbo].[Roles] roles
	WHERE (@Contains IS NULL OR (roles.[Description] LIKE '%' + @Contains + '%'))
		AND (@RoleId IS NULL OR roles.RoleID = @RoleId)
	) AS A
	WHERE (@CurrentPage IS NULL OR (RowNum >= ((@CurrentPage - 1) * @PageSize) + 1))
		AND (@CurrentPage IS NULL OR (RowNum <= ((@CurrentPage) * @PageSize)))
END
GO

COMMIT
GO