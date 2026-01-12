SET XACT_ABORT ON
BEGIN TRAN
  
USE [ArubaRegistry]
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'Infrastructure_GetUsers')
	DROP PROCEDURE [dbo].[Infrastructure_GetUsers]
GO

CREATE PROCEDURE [dbo].[Infrastructure_GetUsers] (
	@SubjectIDs NVARCHAR(MAX),
	@Contains NVARCHAR(255),
	@UserId INT,
	@StatusId INT,
	@RoleId INT,
	@SortBy NVARCHAR(50),
	@SortMode NVARCHAR(50),
	@CurrentPage INT,
	@PageSize INT,	
	@TotRec INT = NULL OUTPUT
)
AS
BEGIN
	DECLARE @ids TABLE(ID varchar(max))
	INSERT @ids SELECT * FROM fnSplitter(@SubjectIDs, '|')

	DECLARE @temp TABLE (
		[RowNum] [BIGINT] PRIMARY KEY,
		[UserId] [INT] NOT NULL,
		[Username] [NVARCHAR](50) NOT NULL,
		[SubjectId] [INT] NULL,
		[StatusId] [INT] NOT NULL,
		[CompanyId] [INT] NOT NULL,
		[CreatedOnUtc] [DATETIME] NOT NULL,
		[CreatedBy] [VARCHAR](64) NOT NULL,
		[ModifyOnUtc] [DATETIME] NOT NULL,
		[ModifiedBy] [VARCHAR](64) NOT NULL,
		[UserDefined] [BIT] NOT NULL
	)


	INSERT INTO @temp (
		     [UserId]
		  ,  [Username]
		  ,  [SubjectId]
		  ,  [StatusId]
		  ,  [CompanyId]
		  ,  [CreatedOnUtc]
		  ,  [CreatedBy]
		  ,  [ModifyOnUtc]
		  ,  [ModifiedBy]
		  ,  [UserDefined]
		  ,  [RowNum])
	SELECT u.[UserId]
		  ,u.[Username]
		  ,u.[SubjectId]
		  ,u.[StatusId]
		  ,u.[CompanyId]
		  ,u.[CreatedOnUtc]
		  ,u.[CreatedBy]
		  ,u.[ModifyOnUtc]
		  ,u.[ModifiedBy]
		  ,u.[UserDefined]	
		  ,  ROW_NUMBER() OVER (ORDER BY
				CASE WHEN @SortBy = 'UserId'		 AND @SortMode = 'ASC' THEN u.[UserId]		 END ASC,
				CASE WHEN @SortBy = 'Username'		 AND @SortMode = 'ASC' THEN u.[Username]	 END ASC,
				CASE WHEN @SortBy = 'SubjectId'		 AND @SortMode = 'ASC' THEN u.[SubjectId]	 END ASC,
				CASE WHEN @SortBy = 'StatusId'		 AND @SortMode = 'ASC' THEN u.[StatusId]	 END ASC,
				CASE WHEN @SortBy = 'CompanyId'		 AND @SortMode = 'ASC' THEN u.[CompanyId]	 END ASC,
				CASE WHEN @SortBy = 'CreatedOnUtc'   AND @SortMode = 'ASC' THEN u.[CreatedOnUtc] END ASC,
				CASE WHEN @SortBy = 'CreatedBy' 	 AND @SortMode = 'ASC' THEN u.[CreatedBy]	 END ASC,
				CASE WHEN @SortBy = 'ModifyOnUtc'	 AND @SortMode = 'ASC' THEN u.[ModifyOnUtc]	 END ASC,
				CASE WHEN @SortBy = 'ModifiedBy'	 AND @SortMode = 'ASC' THEN u.[ModifiedBy]	 END ASC,
				CASE WHEN @SortBy = 'UserDefined'	 AND @SortMode = 'ASC' THEN u.[UserDefined]	 END ASC,

				CASE WHEN @SortBy = 'UserId'		 AND @SortMode = 'DESC' THEN u.[UserId]		  END DESC,
				CASE WHEN @SortBy = 'Username'		 AND @SortMode = 'DESC' THEN u.[Username]	  END DESC,
				CASE WHEN @SortBy = 'SubjectId'		 AND @SortMode = 'DESC' THEN u.[SubjectId]	  END DESC,
				CASE WHEN @SortBy = 'StatusId'		 AND @SortMode = 'DESC' THEN u.[StatusId]	  END DESC,
				CASE WHEN @SortBy = 'CompanyId'		 AND @SortMode = 'DESC' THEN u.[CompanyId]	  END DESC,
				CASE WHEN @SortBy = 'CreatedOnUtc'   AND @SortMode = 'DESC' THEN u.[CreatedOnUtc] END DESC,
				CASE WHEN @SortBy = 'CreatedBy' 	 AND @SortMode = 'DESC' THEN u.[CreatedBy]	  END DESC,
				CASE WHEN @SortBy = 'ModifyOnUtc'	 AND @SortMode = 'DESC' THEN u.[ModifyOnUtc]  END DESC,
				CASE WHEN @SortBy = 'ModifiedBy'	 AND @SortMode = 'DESC' THEN u.[ModifiedBy]	  END DESC,
				CASE WHEN @SortBy = 'UserDefined'	 AND @SortMode = 'DESC' THEN u.[UserDefined]  END DESC
			 ) AS RowNum
	  FROM   [Users] u
	 WHERE u.[SubjectId] IN (SELECT ID FROM @ids)
	   AND   (@Contains IS NULL OR (u.[Username] LIKE '%' + @Contains + '%'))
	   AND   (@UserId IS NULL OR u.[UserId] = @UserId)
	   AND   (@StatusId IS NULL OR u.[StatusId] = @StatusId)
	   AND   (@RoleId IS NULL OR u.[UserId] IN (SELECT [UserId] FROM [UserRoles] WHERE [RoleID] = @RoleId))
	   AND u.[StatusId] != 99 /* Deleted */


	SELECT [UserId]
		  ,[Username]
		  ,[SubjectId]
		  ,[StatusId]
		  ,[CompanyId]
		  ,[CreatedOnUtc]
		  ,[CreatedBy]
		  ,[ModifyOnUtc]
		  ,[ModifiedBy]
		  ,[UserDefined]
	  FROM @temp
	 WHERE (@CurrentPage IS NULL OR (RowNum >= ((@CurrentPage - 1) * @PageSize) + 1))
	   AND (@CurrentPage IS NULL OR (RowNum <= ((@CurrentPage) * @PageSize)));

	SELECT @TotRec = COUNT(*) FROM @temp;
END
GO

COMMIT TRAN
GO
