SET XACT_ABORT ON
BEGIN TRAN

USE [ArubaRegistry]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'Infrastructure_GetUsers')
	DROP PROCEDURE dbo.[Infrastructure_GetUsers]
GO

CREATE PROCEDURE [dbo].[Infrastructure_GetUsers] (
	@SubjectIDs nvarchar(MAX),
	@Contains nvarchar(255),
	@UserId int,
	@StatusId int,
	@SortBy nvarchar(50),
	@SortMode nvarchar(50),
	@CurrentPage int,
	@PageSize int,	
	@TotRec int = NULL OUTPUT
)
AS
BEGIN
	DECLARE @ids TABLE(ID varchar(max))
	INSERT @ids SELECT * FROM fnSplitter(@SubjectIDs, '|')

	SELECT @TotRec = COUNT(*)	FROM Users users
	WHERE SubjectId IN (SELECT ID FROM @ids) 
		AND (@Contains IS NULL OR (users.[Username] LIKE '%' + @Contains + '%'))
		AND (@UserId IS NULL OR users.UserId = @UserId)
		AND (@StatusId IS NULL OR users.StatusId = @StatusId)
		AND users.StatusId != 99 /* Deleted */;
 
	SELECT A.* FROM (
		SELECT users.[UserId], users.[Username], users.[SubjectId], users.[StatusId], users.[CompanyId], users.[CreatedOnUtc], users.[CreatedBy], users.[ModifyOnUtc], users.[ModifiedBy], users.[UserDefined],
		ROW_NUMBER() OVER ( ORDER BY
			CASE WHEN @SortBy = 'UserId' AND @SortMode = 'ASC' THEN [UserId] END ASC,
			CASE WHEN @SortBy = 'UserId' AND @SortMode = 'DESC' THEN [UserId] END DESC,
			CASE WHEN @SortBy = 'Username' AND @SortMode = 'ASC' THEN [Username] END ASC,
			CASE WHEN @SortBy = 'Username' AND @SortMode = 'DESC' THEN [Username] END DESC,
			CASE WHEN @SortBy = 'SubjectId' AND @SortMode = 'ASC' THEN [SubjectId] END ASC,
			CASE WHEN @SortBy = 'SubjectId' AND @SortMode = 'DESC' THEN [SubjectId] END DESC,
			CASE WHEN @SortBy = 'StatusId' AND @SortMode = 'ASC' THEN [StatusId] END ASC,
			CASE WHEN @SortBy = 'StatusId' AND @SortMode = 'DESC' THEN [StatusId] END DESC,
			CASE WHEN @SortBy = 'CompanyId' AND @SortMode = 'ASC' THEN [CompanyId] END ASC,
			CASE WHEN @SortBy = 'CompanyId' AND @SortMode = 'DESC' THEN [CompanyId] END DESC,
			CASE WHEN @SortBy = 'CreatedOnUtc' AND @SortMode = 'ASC' THEN [CreatedOnUtc] END ASC,
			CASE WHEN @SortBy = 'CreatedOnUtc' AND @SortMode = 'DESC' THEN [CreatedOnUtc] END DESC,
			CASE WHEN @SortBy = 'CreatedBy' AND @SortMode = 'ASC' THEN [CreatedBy] END ASC,
			CASE WHEN @SortBy = 'CreatedBy' AND @SortMode = 'DESC' THEN [CreatedBy] END DESC,
			CASE WHEN @SortBy = 'ModifyOnUtc' AND @SortMode = 'ASC' THEN [ModifyOnUtc] END ASC,
			CASE WHEN @SortBy = 'ModifyOnUtc' AND @SortMode = 'DESC' THEN [ModifyOnUtc] END DESC,
			CASE WHEN @SortBy = 'ModifiedBy' AND @SortMode = 'ASC' THEN [ModifiedBy] END ASC,
			CASE WHEN @SortBy = 'ModifiedBy' AND @SortMode = 'DESC' THEN [ModifiedBy] END DESC,
			CASE WHEN @SortBy = 'UserDefined' AND @SortMode = 'ASC' THEN [UserDefined] END ASC,
			CASE WHEN @SortBy = 'UserDefined' AND @SortMode = 'DESC' THEN [UserDefined] END DESC
		) AS RowNum
		FROM [ArubaRegistry].[dbo].[Users] users
		WHERE SubjectId IN (SELECT ID FROM @ids)
			AND (@Contains IS NULL OR (users.[Username] LIKE '%' + @Contains + '%'))
			AND (@UserId IS NULL OR users.UserId = @UserId)
			AND (@StatusId IS NULL OR users.StatusId = @StatusId)
			AND users.StatusId != 99 /* Deleted */
	) AS A
	WHERE (@CurrentPage IS NULL OR (RowNum >= ((@CurrentPage - 1) * @PageSize) + 1))
		AND (@CurrentPage IS NULL OR (RowNum <= ((@CurrentPage) * @PageSize)))
END
GO

COMMIT
GO