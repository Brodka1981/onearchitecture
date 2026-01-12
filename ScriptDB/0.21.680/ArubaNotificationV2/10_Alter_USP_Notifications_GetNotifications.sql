SET XACT_ABORT ON
BEGIN TRAN
  
USE [ArubaNotificationV2]
GO

IF EXISTS (SELECT TOP 1 1 FROM sys.objects WHERE type = 'P' AND name = 'USP_Notifications_GetNotifications')
	DROP PROCEDURE [dbo].[USP_Notifications_GetNotifications]
GO

CREATE PROCEDURE [dbo].[USP_Notifications_GetNotifications]
	@ServiceTypeID INT = NULL,
	@NotificationTypeID INT = NULL,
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
		[NotificationID] INT NOT NULL,
		[ServiceTypeID] INT NOT NULL,
		[ServiceTypeCode] NVARCHAR(50) NOT NULL,
		[NotificationTypeID] INT NOT NULL,
		[NotificationTypeCode] NVARCHAR(50) NOT NULL,
		[Description] NVARCHAR(255) NOT NULL,
		[Priority] INT NOT NULL,
		[MaxRetries] INT NOT NULL,
		[CertificationTypeID] INT NOT NULL,
		[ActiveReleases] XML,
		[CreatedOnUtc] DATETIME NOT NULL,
		[CreatedBy] NVARCHAR(50) NOT NULL,
		[ModifiedOnUtc] DATETIME NULL,
		[ModifiedBy] NVARCHAR(50) NULL
	)

	INSERT INTO @temp ([NotificationID],[ServiceTypeID],[ServiceTypeCode],[NotificationTypeID],[NotificationTypeCode],[Description],[Priority],[MaxRetries],[CertificationTypeID],[ActiveReleases],[CreatedOnUtc],[CreatedBy],[ModifiedOnUtc],[ModifiedBy],[RowNum])
	  SELECT  n.[NotificationID]
			, n.[ServiceTypeID]
			,st.[ServiceTypeCode]
			, n.[NotificationTypeID]
			,nt.[NotificationTypeCode]
			, n.[Description]
			, n.[Priority]
			, n.[MaxRetries]
			, n.[CertificationTypeID]
		    ,   [dbo].[FN_Notifications_GetActiveReleasesXML]([st].[ServiceTypeCode], [nt].[NotificationTypeCode]) As [ActiveReleases]
			, n.[CreatedOnUtc]
			, n.[CreatedBy]
			, n.[ModifiedOnUtc]
			, n.[ModifiedBy]
			,   ROW_NUMBER() OVER (ORDER BY
					CASE WHEN @SortBy = 'NotificationID'		AND @SortMode = 'ASC' THEN [n].[NotificationID]			 END ASC,
					CASE WHEN @SortBy = 'ServiceTypeID'			AND @SortMode = 'ASC' THEN [n].[ServiceTypeID]			 END ASC,
					CASE WHEN @SortBy = 'ServiceTypeCode'		AND @SortMode = 'ASC' THEN [st].[ServiceTypeCode]		 END ASC,
					CASE WHEN @SortBy = 'NotificationTypeID'	AND @SortMode = 'ASC' THEN [n].[NotificationTypeID]		 END ASC,
					CASE WHEN @SortBy = 'NotificationTypeCode'	AND @SortMode = 'ASC' THEN [nt].[NotificationTypeCode]	 END ASC,
					CASE WHEN @SortBy = 'Description'			AND @SortMode = 'ASC' THEN [n].[Description]			 END ASC,
					CASE WHEN @SortBy = 'Priority'				AND @SortMode = 'ASC' THEN [n].[Priority]				 END ASC,
					CASE WHEN @SortBy = 'MaxRetries'			AND @SortMode = 'ASC' THEN [n].[MaxRetries]				 END ASC,
					CASE WHEN @SortBy = 'CertificationTypeID'	AND @SortMode = 'ASC' THEN [n].[CertificationTypeID]	 END ASC,
					CASE WHEN @SortBy = 'CreatedOnUtc'			AND @SortMode = 'ASC' THEN [n].[CreatedOnUtc]			 END ASC,
					CASE WHEN @SortBy = 'CreatedBy'				AND @SortMode = 'ASC' THEN [n].[CreatedBy]				 END ASC,
					CASE WHEN @SortBy = 'ModifiedOnUtc'			AND @SortMode = 'ASC' THEN [n].[ModifiedOnUtc]			 END ASC,
					CASE WHEN @SortBy = 'ModifiedBy'			AND @SortMode = 'ASC' THEN [n].[ModifiedBy]				 END ASC,

					CASE WHEN @SortBy = 'NotificationID'		AND @SortMode = 'DESC' THEN [n].[NotificationID]		 END DESC,
					CASE WHEN @SortBy = 'ServiceTypeID'			AND @SortMode = 'DESC' THEN [n].[ServiceTypeID]			 END DESC,
					CASE WHEN @SortBy = 'ServiceTypeCode'		AND @SortMode = 'DESC' THEN [st].[ServiceTypeCode]		 END DESC,
					CASE WHEN @SortBy = 'NotificationTypeID'	AND @SortMode = 'DESC' THEN [n].[NotificationTypeID]	 END DESC,
					CASE WHEN @SortBy = 'NotificationTypeCode'	AND @SortMode = 'DESC' THEN [nt].[NotificationTypeCode]	 END DESC,
					CASE WHEN @SortBy = 'Description'			AND @SortMode = 'DESC' THEN [n].[Description]			 END DESC,
					CASE WHEN @SortBy = 'Priority'				AND @SortMode = 'DESC' THEN [n].[Priority]				 END DESC,
					CASE WHEN @SortBy = 'MaxRetries'			AND @SortMode = 'DESC' THEN [n].[MaxRetries]			 END DESC,
					CASE WHEN @SortBy = 'CertificationTypeID'	AND @SortMode = 'DESC' THEN [n].[CertificationTypeID]	 END DESC,
					CASE WHEN @SortBy = 'CreatedOnUtc'			AND @SortMode = 'DESC' THEN [n].[CreatedOnUtc]			 END DESC,
					CASE WHEN @SortBy = 'CreatedBy'				AND @SortMode = 'DESC' THEN [n].[CreatedBy]				 END DESC,
					CASE WHEN @SortBy = 'ModifiedOnUtc'			AND @SortMode = 'DESC' THEN [n].[ModifiedOnUtc]			 END DESC,
					CASE WHEN @SortBy = 'ModifiedBy'			AND @SortMode = 'DESC' THEN [n].[ModifiedBy]			 END DESC
			    ) AS RowNum
		FROM     [Notifications] n 
  INNER JOIN     [ServiceTypes] st 
		  ON   n.[ServiceTypeID] = st.[ServiceTypeID]
  INNER JOIN     [NotificationTypes] nt 
		  ON   n.[NotificationTypeID] = nt.[NotificationTypeID]
		WHERE
				 (@ServiceTypeID IS NULL OR [n].[ServiceTypeID] = @ServiceTypeID)
		  AND    (@NotificationTypeID IS NULL OR [n].[NotificationTypeID] = @NotificationTypeID)
		  AND    (@Contains IS NULL OR [n].[Description] LIKE '%' + @Contains + '%')
		  AND    (@CheckScope = 0 OR n.[ServiceTypeID] IN (SELECT [ServiceTypeID] FROM [ServiceTypeUsers] WHERE [Username] = @UserName))


	SELECT [NotificationID], [ServiceTypeID], [ServiceTypeCode], [NotificationTypeID], [NotificationTypeCode], [Description], 
			[Priority], [MaxRetries], [CertificationTypeID], [ActiveReleases], [CreatedOnUtc], [CreatedBy], [ModifiedOnUtc], [ModifiedBy]
	  FROM @temp
	 WHERE (@CurrentPage IS NULL OR (RowNum >= ((@CurrentPage - 1) * @PageSize) + 1))
	   AND (@CurrentPage IS NULL OR (RowNum <= ((@CurrentPage) * @PageSize)));

	SELECT @TotRec = COUNT(*) FROM @temp;

END
GO

COMMIT TRAN
GO
