USE [ArubaNotification]

BEGIN TRAN

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'USP_Infrastructure_GetTemplates')
	DROP PROCEDURE [dbo].[USP_Infrastructure_GetTemplates]
GO


CREATE PROCEDURE [dbo].[USP_Infrastructure_GetTemplates]
	@Contains NVARCHAR(255),
	@CompanyId INT,
	@ProductId INT,
	@LanguageId INT,
	@ChannelId INT,

	@SortBy NVARCHAR(50),
	@SortMode NVARCHAR(50),
	@CurrentPage INT,
	@PageSize INT,	
	@TotRec INT = NULL OUTPUT
AS
BEGIN

	DECLARE @NOW DATETIME = GETDATE()

	DECLARE @temp TABLE (
		[RowNum] INT PRIMARY KEY,
		[NotificationID] [int] NOT NULL,
		[Description] [nvarchar](250) NOT NULL,
		[CompanyID] [int] NULL,
		[NotificationTypeID] [int] NOT NULL,
		[ProductFamilyID] [int] NULL,
		[ProductID] [int] NULL,
		[CreatedOnUtc] [datetime] NULL,
		[CreatedBy] [nvarchar](64) NULL,
		[ModifiedOnUtc] [datetime] NULL,
		[ModifiedBy] [nvarchar](64) NULL,
		[ServiceTypeID] [int] NULL,
		[ServiceTypeName] [nvarchar](50) NULL,
		[BrandID] [int] NOT NULL,
		[DefaultSender] [nvarchar](255) NULL,
		[LanguageID] [int] NOT NULL,
		[ChannelID] [int] NOT NULL
	)

	INSERT INTO @temp ([NotificationID],[Description],[CompanyID],[NotificationTypeID],[ProductFamilyID],
						[ProductID],[CreatedOnUtc],[CreatedBy],[ModifiedOnUtc],[ModifiedBy],
						[ServiceTypeID],[ServiceTypeName],[BrandID],[DefaultSender],[LanguageID],[ChannelID],[RowNum])
		SELECT
			[n].[NotificationID],
			[n].[Description],
			[n].[CompanyID],
			[n].[NotificationTypeID],
			[n].[ProductFamilyID],
			[n].[ProductID],
			[nt].[CreatedOnUtc],
			[nt].[CreatedBy],
			[nt].[ModifiedOnUtc],
			[nt].[ModifiedBy],
			[n].[ServiceTypeID],
			[st].[ServiceTypeName],
			[n].[BrandID],
			[n].[DefaultSender],
			[nt].[LanguageID],
			[nt].[ChannelID],
			ROW_NUMBER() OVER (ORDER BY
				CASE WHEN @SortBy = 'NotificationID'		AND @SortMode = 'ASC' THEN [n].[NotificationID]		 END ASC,
				CASE WHEN @SortBy = 'Description'		    AND @SortMode = 'ASC' THEN [n].[Description]		 END ASC,
				CASE WHEN @SortBy = 'CompanyID'				AND @SortMode = 'ASC' THEN [n].[CompanyID]			 END ASC,
				CASE WHEN @SortBy = 'NotificationTypeID'	AND @SortMode = 'ASC' THEN [n].[NotificationTypeID]	 END ASC,
				CASE WHEN @SortBy = 'ProductFamilyID'		AND @SortMode = 'ASC' THEN [n].[ProductFamilyID]	 END ASC,
				CASE WHEN @SortBy = 'ProductID'				AND @SortMode = 'ASC' THEN [n].[ProductID]			 END ASC,
				CASE WHEN @SortBy = 'CreatedOnUtc'			AND @SortMode = 'ASC' THEN [nt].[CreatedOnUtc]		 END ASC,
				CASE WHEN @SortBy = 'CreatedBy'				AND @SortMode = 'ASC' THEN [nt].[CreatedBy]			 END ASC,
				CASE WHEN @SortBy = 'ModifiedOnUtc'			AND @SortMode = 'ASC' THEN [nt].[ModifiedOnUtc]		 END ASC,
				CASE WHEN @SortBy = 'ModifiedBy'			AND @SortMode = 'ASC' THEN [nt].[ModifiedBy]		 END ASC,
				CASE WHEN @SortBy = 'ServiceTypeID'			AND @SortMode = 'ASC' THEN [n].[ServiceTypeID]		 END ASC,
				CASE WHEN @SortBy = 'ServiceTypeName'		AND @SortMode = 'ASC' THEN [st].[ServiceTypeName]	 END ASC,
				CASE WHEN @SortBy = 'BrandID'				AND @SortMode = 'ASC' THEN [n].[BrandID]			 END ASC,
				CASE WHEN @SortBy = 'LanguageID'			AND @SortMode = 'ASC' THEN [nt].[LanguageID]		 END ASC,
				CASE WHEN @SortBy = 'ChannelID'				AND @SortMode = 'ASC' THEN [nt].[ChannelID]			 END ASC,

				CASE WHEN @SortBy = 'NotificationID'		AND @SortMode = 'DESC' THEN [n].[NotificationID]	 END DESC,
				CASE WHEN @SortBy = 'Description'		    AND @SortMode = 'DESC' THEN [n].[Description]		 END DESC,
				CASE WHEN @SortBy = 'CompanyID'				AND @SortMode = 'DESC' THEN [n].[CompanyID]			 END DESC,
				CASE WHEN @SortBy = 'NotificationTypeID'	AND @SortMode = 'DESC' THEN [n].[NotificationTypeID] END DESC,
				CASE WHEN @SortBy = 'ProductFamilyID'		AND @SortMode = 'DESC' THEN [n].[ProductFamilyID]	 END DESC,
				CASE WHEN @SortBy = 'ProductID'				AND @SortMode = 'DESC' THEN [n].[ProductID]			 END DESC,
				CASE WHEN @SortBy = 'CreatedOnUtc'			AND @SortMode = 'DESC' THEN [nt].[CreatedOnUtc]		 END DESC,
				CASE WHEN @SortBy = 'CreatedBy'				AND @SortMode = 'DESC' THEN [nt].[CreatedBy]		 END DESC,
				CASE WHEN @SortBy = 'ModifiedOnUtc'			AND @SortMode = 'DESC' THEN [nt].[ModifiedOnUtc]	 END DESC,
				CASE WHEN @SortBy = 'ModifiedBy'			AND @SortMode = 'DESC' THEN [nt].[ModifiedBy]		 END DESC,
				CASE WHEN @SortBy = 'ServiceTypeID'			AND @SortMode = 'DESC' THEN [n].[ServiceTypeID]		 END DESC,
				CASE WHEN @SortBy = 'ServiceTypeName'		AND @SortMode = 'DESC' THEN [st].[ServiceTypeName]	 END DESC,
				CASE WHEN @SortBy = 'BrandID'				AND @SortMode = 'DESC' THEN [n].[BrandID]			 END DESC,
				CASE WHEN @SortBy = 'LanguageID'			AND @SortMode = 'DESC' THEN [nt].[LanguageID]		 END DESC,
				CASE WHEN @SortBy = 'ChannelID'				AND @SortMode = 'DESC' THEN [nt].[ChannelID]		 END DESC
			) AS RowNum

		FROM [Notification] n
			JOIN [NotificationTemplate] nt
				ON [n].[NotificationID] = [nt].[NotificationID]
			LEFT OUTER JOIN [ServiceTypes] st
				ON [n].[ServiceTypeID] = [st].[ServiceTypeID] 

		WHERE
			(@CompanyId IS NULL 
					OR @CompanyId = [n].[CompanyID]) AND
			(@ProductId IS NULL 
					OR @ProductId = [n].[ProductID]) AND 
	        (@LanguageId IS NULL 
					OR @LanguageId = [nt].[LanguageID]) AND
			(@ChannelId IS NULL 
					OR @ChannelId = [nt].[ChannelID]) AND
			(@Contains IS NULL 
					OR [n].[Description] LIKE @Contains + '%' 
			        OR [nt].[CreatedBy] LIKE '%' + @Contains + '%'
					OR [nt].[ModifiedBy] LIKE '%' + @Contains + '%'
					OR [st].[ServiceTypeName] LIKE '%' + @Contains + '%')


	SELECT [NotificationID],[Description],[CompanyID],[NotificationTypeID],[ProductFamilyID],[ProductID],
			[CreatedOnUtc],[CreatedBy],[ModifiedOnUtc],[ModifiedBy],[ServiceTypeID],[ServiceTypeName],
			[BrandID],[DefaultSender],[LanguageID],[ChannelID]
	FROM @temp
	 WHERE (@CurrentPage IS NULL OR (RowNum >= ((@CurrentPage - 1) * @PageSize) + 1))
		AND (@CurrentPage IS NULL OR (RowNum <= ((@CurrentPage) * @PageSize)));

	SELECT @TotRec = COUNT(*) FROM @temp;

END
GO

COMMIT TRAN
