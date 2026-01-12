SET XACT_ABORT ON
BEGIN TRAN
  
USE [ArubaRegistry]
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'Infrastructure_GetRoles')
	DROP PROCEDURE [dbo].[Infrastructure_GetRoles]
GO

CREATE PROCEDURE [dbo].[Infrastructure_GetRoles] (
	@Contains NVARCHAR(255),
	@RoleId INT,
	@PermissionId INT,

	@SortBy NVARCHAR(50),
	@SortMode NVARCHAR(50),
	@CurrentPage INT,
	@PageSize INT,	
	@TotRec INT = NULL OUTPUT
)
AS
BEGIN
	
	DECLARE @temp TABLE (
		[RowNum] [BIGINT] PRIMARY KEY,
		[RoleID] [INT] NOT NULL,
		[Description] [VARCHAR](64) NOT NULL,
		[UserDefined] [BIT] NOT NULL
	)

	INSERT INTO @temp (
		      [RoleID]
		   ,  [Description]
		   ,  [UserDefined]
		   ,  [RowNum])
	SELECT  r.[RoleID]
		   ,r.[Description]
		   ,r.[UserDefined]
		   ,  ROW_NUMBER() OVER (ORDER BY
				CASE WHEN @SortBy = 'RoleID'		AND @SortMode = 'ASC' THEN r.[RoleID]		 END ASC,
				CASE WHEN @SortBy = 'Description'	AND @SortMode = 'ASC' THEN r.[Description]	 END ASC,
				CASE WHEN @SortBy = 'UserDefined'	AND @SortMode = 'ASC' THEN r.[UserDefined]	 END ASC,

				CASE WHEN @SortBy = 'RoleID'		AND @SortMode = 'DESC' THEN r.[RoleID]		 END DESC,
				CASE WHEN @SortBy = 'Description'	AND @SortMode = 'DESC' THEN r.[Description]	 END DESC,
				CASE WHEN @SortBy = 'UserDefined'	AND @SortMode = 'DESC' THEN r.[UserDefined]	 END DESC
			  ) AS RowNum
	  FROM    [Roles] r
	 WHERE    (@Contains IS NULL OR (r.[Description] LIKE '%' + @Contains + '%'))
	   AND    (@RoleId IS NULL OR r.[RoleID] = @RoleId)
	   AND    (@PermissionId IS NULL OR r.[RoleID] IN (SELECT [RoleID] FROM [RolePermissions] WHERE [PermissionID] = @PermissionId))


	SELECT [RoleID]
		  ,[Description]
		  ,[UserDefined]
	  FROM @temp
	 WHERE (@CurrentPage IS NULL OR (RowNum >= ((@CurrentPage - 1) * @PageSize) + 1))
	   AND (@CurrentPage IS NULL OR (RowNum <= ((@CurrentPage) * @PageSize)));

	SELECT @TotRec = COUNT(*) FROM @temp;
END
GO

COMMIT TRAN
GO
