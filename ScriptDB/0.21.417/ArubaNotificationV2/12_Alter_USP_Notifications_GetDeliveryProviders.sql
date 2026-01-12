SET XACT_ABORT ON
BEGIN TRAN
  
USE [ArubaNotificationV2]
GO

IF EXISTS (SELECT TOP 1 1 FROM sys.objects WHERE type = 'P' AND name = 'USP_Notifications_GetDeliveryProviders')
	DROP PROCEDURE [dbo].[USP_Notifications_GetDeliveryProviders]
GO

CREATE PROCEDURE [dbo].[USP_Notifications_GetDeliveryProviders]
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
		[ProviderID] INT NOT NULL,
		[ProviderTypeID] INT NOT NULL,
		[Name] VARCHAR(50) NOT NULL,
		[Description] NVARCHAR(255) NOT NULL,
		[CertificationTypeID] INT NOT NULL,
		[CreatedOnUtc] DATETIME NOT NULL,
		[CreatedBy] NVARCHAR(50) NOT NULL,
		[ModifiedOnUtc] DATETIME NULL,
		[ModifiedBy] NVARCHAR(50) NULL
	)

	INSERT INTO @temp ([ProviderID],[ProviderTypeID],[Name],[Description],[CertificationTypeID],[CreatedOnUtc],[CreatedBy],[ModifiedOnUtc],[ModifiedBy],[RowNum])
		SELECT
			[ProviderID],
			[ProviderTypeID],
			[Name],
			[Description],
			[CertificationTypeID],
			[CreatedOnUtc],
			[CreatedBy],
			[ModifiedOnUtc],
			[ModifiedBy],
			ROW_NUMBER() OVER (ORDER BY
			CASE WHEN @SortBy = 'ProviderID'			AND @SortMode = 'ASC' THEN [ProviderID]				END ASC,
			CASE WHEN @SortBy = 'ProviderTypeID'		AND @SortMode = 'ASC' THEN [ProviderTypeID]			END ASC,
			CASE WHEN @SortBy = 'Name'					AND @SortMode = 'ASC' THEN [Name]					END ASC,
			CASE WHEN @SortBy = 'Description'			AND @SortMode = 'ASC' THEN [Description]			END ASC,
			CASE WHEN @SortBy = 'CertificationTypeID'	AND @SortMode = 'ASC' THEN [CertificationTypeID]	END ASC,
			CASE WHEN @SortBy = 'CreatedOnUtc'			AND @SortMode = 'ASC' THEN [CreatedOnUtc]			END ASC,
			CASE WHEN @SortBy = 'CreatedBy'				AND @SortMode = 'ASC' THEN [CreatedBy]				END ASC,
			CASE WHEN @SortBy = 'ModifiedOnUtc'			AND @SortMode = 'ASC' THEN [ModifiedOnUtc]			END ASC,
			CASE WHEN @SortBy = 'ModifiedBy'			AND @SortMode = 'ASC' THEN [ModifiedBy]				END ASC,

			CASE WHEN @SortBy = 'ProviderID'			AND @SortMode = 'DESC' THEN [ProviderID]			END DESC,
			CASE WHEN @SortBy = 'ProviderTypeID'		AND @SortMode = 'DESC' THEN [ProviderTypeID]		END DESC,
			CASE WHEN @SortBy = 'Name'					AND @SortMode = 'DESC' THEN [Name]					END DESC,
			CASE WHEN @SortBy = 'Description'			AND @SortMode = 'DESC' THEN [Description]			END DESC,
			CASE WHEN @SortBy = 'CertificationTypeID'	AND @SortMode = 'DESC' THEN [CertificationTypeID]	END DESC,
			CASE WHEN @SortBy = 'CreatedOnUtc'			AND @SortMode = 'DESC' THEN [CreatedOnUtc]			END DESC,
			CASE WHEN @SortBy = 'CreatedBy'				AND @SortMode = 'DESC' THEN [CreatedBy]				END DESC,
			CASE WHEN @SortBy = 'ModifiedOnUtc'			AND @SortMode = 'DESC' THEN [ModifiedOnUtc]			END DESC,
			CASE WHEN @SortBy = 'ModifiedBy'			AND @SortMode = 'DESC' THEN [ModifiedBy]			END DESC
			) AS RowNum
		FROM [DeliveryProviders]
		WHERE @Contains IS NULL OR [Name] LIKE '%' + @Contains + '%' OR [Description] LIKE '%' + @Contains + '%'


	SELECT [ProviderID], [ProviderTypeID], [Name], [Description],[CertificationTypeID], [CreatedOnUtc], [CreatedBy], [ModifiedOnUtc], [ModifiedBy]
	  FROM @temp
	  WHERE (@CurrentPage IS NULL OR (RowNum >= ((@CurrentPage - 1) * @PageSize) + 1))
		AND (@CurrentPage IS NULL OR (RowNum <= ((@CurrentPage) * @PageSize)));

	SELECT @TotRec = COUNT(*) FROM @temp;

END
GO

COMMIT TRAN
GO
