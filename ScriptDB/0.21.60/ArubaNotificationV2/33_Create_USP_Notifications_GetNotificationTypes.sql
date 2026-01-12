SET XACT_ABORT ON
BEGIN TRAN

USE [ArubaNotificationV2]
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'USP_Notifications_GetNotificationTypes')
	DROP PROCEDURE [dbo].[USP_Notifications_GetNotificationTypes]
GO

CREATE PROCEDURE [dbo].[USP_Notifications_GetNotificationTypes]
	@Contains NVARCHAR(MAX),
	@SortBy NVARCHAR(50),
	@SortMode NVARCHAR(50),
	@CurrentPage INT,
	@PageSize INT,	
	@TotRec INT = NULL OUTPUT
AS
BEGIN
	DECLARE @temp TABLE (
		[RowNum] INT PRIMARY KEY,
		[NotificationTypeID] [int] NOT NULL,
		[NotificationTypeCode] [varchar](50) NOT NULL,
		[Description] [nvarchar](255) NULL,
		[CreatedOnUtc] [datetime] NOT NULL,
		[CreatedBy] [nvarchar](50) NOT NULL,
		[ModifiedOnUtc] [datetime] NULL,
		[ModifiedBy] [nvarchar](50) NULL
	)

	INSERT INTO @temp ([NotificationTypeID],[NotificationTypeCode],[Description],[CreatedOnUtc],[CreatedBy],[ModifiedOnUtc],[ModifiedBy],[RowNum])
		SELECT
			[NotificationTypeID],
			[NotificationTypeCode],
			[Description],
			[CreatedOnUtc],
			[CreatedBy],
			[ModifiedOnUtc],
			[ModifiedBy],
			ROW_NUMBER() OVER (ORDER BY
			CASE WHEN @SortBy = 'NotificationTypeID'	AND @SortMode = 'ASC' THEN [NotificationTypeID]		END ASC,
			CASE WHEN @SortBy = 'NotificationTypeCode'	AND @SortMode = 'ASC' THEN [NotificationTypeCode]	END ASC,
			CASE WHEN @SortBy = 'Description'		AND @SortMode = 'ASC' THEN [Description]		 END ASC,
			CASE WHEN @SortBy = 'CreatedOnUtc'		AND @SortMode = 'ASC' THEN [CreatedOnUtc]		 END ASC,
			CASE WHEN @SortBy = 'CreatedBy'			AND @SortMode = 'ASC' THEN [CreatedBy]			 END ASC,
			CASE WHEN @SortBy = 'ModifiedOnUtc'		AND @SortMode = 'ASC' THEN [ModifiedOnUtc]		 END ASC,
			CASE WHEN @SortBy = 'ModifiedBy'		AND @SortMode = 'ASC' THEN [ModifiedBy]			 END ASC,

			CASE WHEN @SortBy = 'NotificationTypeID'	AND @SortMode = 'DESC' THEN [NotificationTypeID]	END DESC,
			CASE WHEN @SortBy = 'NotificationTypeCode'	AND @SortMode = 'DESC' THEN [NotificationTypeCode]	END DESC,
			CASE WHEN @SortBy = 'Description'		AND @SortMode = 'DESC' THEN [Description]		 END DESC,
			CASE WHEN @SortBy = 'CreatedOnUtc'		AND @SortMode = 'DESC' THEN [CreatedOnUtc]		 END DESC,
			CASE WHEN @SortBy = 'CreatedBy'			AND @SortMode = 'DESC' THEN [CreatedBy]			 END DESC,
			CASE WHEN @SortBy = 'ModifiedOnUtc'		AND @SortMode = 'DESC' THEN [ModifiedOnUtc]		 END DESC,
			CASE WHEN @SortBy = 'ModifiedBy'		AND @SortMode = 'DESC' THEN [ModifiedBy]		 END DESC
			) AS RowNum
		FROM [NotificationTypes]
		WHERE @Contains IS NULL OR [Description] LIKE '%' + @Contains + '%'


	SELECT [NotificationTypeID], [NotificationTypeCode], [Description], [CreatedOnUtc], [CreatedBy], [ModifiedOnUtc], [ModifiedBy]
	  FROM @temp
	  WHERE (@CurrentPage IS NULL OR (RowNum >= ((@CurrentPage - 1) * @PageSize) + 1))
		AND (@CurrentPage IS NULL OR (RowNum <= ((@CurrentPage) * @PageSize)));

	SELECT @TotRec = COUNT(*) FROM @temp;

END
GO

COMMIT TRAN
GO
