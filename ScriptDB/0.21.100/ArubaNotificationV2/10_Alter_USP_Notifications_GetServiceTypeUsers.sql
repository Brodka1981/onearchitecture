SET XACT_ABORT ON
BEGIN TRAN
  
USE [ArubaNotificationV2]
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'USP_Notifications_GetServiceTypeUsers')
	DROP PROCEDURE [dbo].[USP_Notifications_GetServiceTypeUsers]
GO

CREATE PROCEDURE [dbo].[USP_Notifications_GetServiceTypeUsers]
	@ServiceTypeID INT = NULL,
	@Contains NVARCHAR(MAX) = NULL,

	@UserName NVARCHAR(50) = NULL,
	@CheckScope BIT = 0,

	@SortBy NVARCHAR(50),
	@SortMode NVARCHAR(50),
	@CurrentPage INT,
	@PageSize INT,	
	@TotRec INT = NULL OUTPUT
AS
BEGIN

	DECLARE @temp TABLE (
		[RowNum] INT PRIMARY KEY,
		[ServiceTypeUserID] INT NOT NULL,
		[ServiceTypeCode] NVARCHAR(50) NOT NULL,
		[Username] NVARCHAR(50) NOT NULL,
		[CreatedOnUtc] DATETIME NOT NULL,
		[CreatedBy] NVARCHAR(50) NOT NULL
	)

	INSERT INTO @temp ([ServiceTypeUserID],[ServiceTypeCode],[Username],[CreatedOnUtc],[CreatedBy],[RowNum])
		SELECT
			[stu].[ServiceTypeUserID],
			[st].[ServiceTypeCode],
			[stu].[Username],
			[stu].[CreatedOnUtc],
			[stu].[CreatedBy],
			ROW_NUMBER() OVER (ORDER BY
			CASE WHEN @SortBy = 'ServiceTypeUserID'	AND @SortMode = 'ASC' THEN [stu].[ServiceTypeUserID]	 END ASC,
			CASE WHEN @SortBy = 'ServiceTypeCode'	AND @SortMode = 'ASC' THEN [st].[ServiceTypeCode]		 END ASC,
			CASE WHEN @SortBy = 'Username'			AND @SortMode = 'ASC' THEN [stu].[Username]				 END ASC,
			CASE WHEN @SortBy = 'CreatedOnUtc'		AND @SortMode = 'ASC' THEN [stu].[CreatedOnUtc]			 END ASC,
			CASE WHEN @SortBy = 'CreatedBy'			AND @SortMode = 'ASC' THEN [stu].[CreatedBy]			 END ASC,

			CASE WHEN @SortBy = 'ServiceTypeUserID'	AND @SortMode = 'DESC' THEN [stu].[ServiceTypeUserID]	 END DESC,
			CASE WHEN @SortBy = 'ServiceTypeCode'	AND @SortMode = 'DESC' THEN [st].[ServiceTypeCode]		 END DESC,
			CASE WHEN @SortBy = 'Username'			AND @SortMode = 'DESC' THEN [stu].[Username]			 END DESC,
			CASE WHEN @SortBy = 'CreatedOnUtc'		AND @SortMode = 'DESC' THEN [stu].[CreatedOnUtc]		 END DESC,
			CASE WHEN @SortBy = 'CreatedBy'			AND @SortMode = 'DESC' THEN [stu].[CreatedBy]			 END DESC
			) AS RowNum
		FROM [ServiceTypeUsers] stu JOIN [ServiceTypes] st ON ([stu].[ServiceTypeID] = [st].[ServiceTypeID])
	   WHERE 
			(@ServiceTypeID IS NULL OR [stu].[ServiceTypeID] = @ServiceTypeID)
		AND (@Contains IS NULL OR [stu].[Username] LIKE '%' + @Contains + '%')  
	    AND (@CheckScope = 0 OR [stu].[ServiceTypeID] IN (SELECT [ServiceTypeID] FROM [ServiceTypeUsers] WHERE [Username] = @UserName))


    SELECT [ServiceTypeUserID], [ServiceTypeCode], [Username], [CreatedOnUtc], [CreatedBy]	
	  FROM @temp
	 WHERE (@CurrentPage IS NULL OR (RowNum >= ((@CurrentPage - 1) * @PageSize) + 1))
	   AND (@CurrentPage IS NULL OR (RowNum <= ((@CurrentPage) * @PageSize)));

	  
	SELECT @TotRec = COUNT(*) FROM @temp;

END
GO

COMMIT TRAN
GO
