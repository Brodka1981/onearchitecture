SET XACT_ABORT ON
BEGIN TRAN
  
USE [ArubaNotificationV2]
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'USP_Notifications_GetResourceNotificationTemplates')
	DROP PROCEDURE [dbo].[USP_Notifications_GetResourceNotificationTemplates]
GO

CREATE PROCEDURE [dbo].[USP_Notifications_GetResourceNotificationTemplates]
	@ResourceName NVARCHAR(50),

	@SortBy NVARCHAR(50),
	@SortMode NVARCHAR(50),
	@CurrentPage INT,
	@PageSize INT,	
	@TotRec INT = NULL OUTPUT
AS
BEGIN
	
	IF (NOT EXISTS (SELECT * FROM [Resources] where [ResourceName] = @ResourceName))
	BEGIN
		RAISERROR('VLD_NOTIFICATION_NON_EXISTING_RESOURCE|Resource does not exist.', 16, 1);
		RETURN;
	END

	DECLARE @temp TABLE (
		[RowNum] INT PRIMARY KEY,
		[NotificationID] INT NOT NULL,
		[LanguageID] INT NOT NULL,
		[ChannelID] INT NOT NULL,
		[ServiceTypeCode] VARCHAR(50),
		[NotificationTypeCode] VARCHAR(50)
	)
	
	INSERT INTO @temp ([NotificationID], [LanguageID], [ChannelID], [ServiceTypeCode], [NotificationTypeCode], [RowNum])
	  SELECT  t.[NotificationID]
			, t.[LanguageID]
			, t.[ChannelID]
			, s.[ServiceTypeCode]
			,nt.[NotificationTypeCode]
			,   ROW_NUMBER() OVER (ORDER BY 
					CASE WHEN @SortBy = 'NotificationID'	   AND @SortMode = 'ASC'	THEN  t.[NotificationID]	   END ASC,
					CASE WHEN @SortBy = 'LanguageID'		   AND @SortMode = 'ASC'	THEN  t.[LanguageID]		   END ASC,
					CASE WHEN @SortBy = 'ChannelID'			   AND @SortMode = 'ASC'	THEN  t.[ChannelID]			   END ASC,
					CASE WHEN @SortBy = 'ServiceTypeCode'	   AND @SortMode = 'ASC'	THEN  s.[ServiceTypeCode]	   END ASC,
					CASE WHEN @SortBy = 'NotificationTypeCode' AND @SortMode = 'ASC'	THEN nt.[NotificationTypeCode] END ASC,

					CASE WHEN @SortBy = 'NotificationID'	   AND @SortMode = 'DESC'	THEN  t.[NotificationID]	   END DESC,
					CASE WHEN @SortBy = 'LanguageID'		   AND @SortMode = 'DESC'	THEN  t.[LanguageID]		   END DESC,
					CASE WHEN @SortBy = 'ChannelID'			   AND @SortMode = 'DESC'	THEN  t.[ChannelID]			   END DESC,
					CASE WHEN @SortBy = 'ServiceTypeCode'	   AND @SortMode = 'DESC'	THEN  s.[ServiceTypeCode]	   END DESC,
					CASE WHEN @SortBy = 'NotificationTypeCode' AND @SortMode = 'DESC'	THEN nt.[NotificationTypeCode] END DESC
			    ) AS RowNum
		FROM    [UsedResources] ur
  INNER JOIN    [NotificationTemplates] t
		  ON ur.[NotificationID] = t.[NotificationID] 
		 AND ur.[LanguageID] = t.[LanguageID] 
		 AND ur.[ChannelID] = t.[ChannelID]
  INNER JOIN    [Notifications] n
		  ON  n.[NotificationID] = t.[NotificationID]
  INNER JOIN    [ServiceTypes] s
		  ON  s.[ServiceTypeID] = n.[ServiceTypeID]
  INNER JOIN    [NotificationTypes] nt
		  ON nt.[NotificationTypeID] = n.[NotificationTypeID]
	   WHERE ur.[ResourceName] = @ResourceName


	SELECT [NotificationID], [LanguageID], [ChannelID], [ServiceTypeCode], [NotificationTypeCode]
	  FROM @temp
	 WHERE (@CurrentPage IS NULL OR (RowNum >= ((@CurrentPage - 1) * @PageSize) + 1))
	   AND (@CurrentPage IS NULL OR (RowNum <= ((@CurrentPage) * @PageSize)));

	SELECT @TotRec = COUNT(*) FROM @temp;

END
GO

COMMIT TRAN
GO
