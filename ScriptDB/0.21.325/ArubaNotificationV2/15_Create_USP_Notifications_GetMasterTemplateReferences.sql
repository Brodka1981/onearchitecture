SET XACT_ABORT ON
BEGIN TRAN
  
USE [ArubaNotificationV2]
GO

IF EXISTS (SELECT TOP 1 1 FROM sys.objects WHERE type = 'P' AND name = 'USP_Notifications_GetMasterTemplateReferences')
	DROP PROCEDURE [dbo].[USP_Notifications_GetMasterTemplateReferences]
GO

CREATE PROCEDURE [dbo].[USP_Notifications_GetMasterTemplateReferences]
	@MasterTemplateID INT,
	@Contains NVARCHAR(255) = NULL,
	@Type INT = NULL, /* 1 - NotificationTemplates, 2 - NotificationTemplatesDraft */

	@SortBy NVARCHAR(50),
	@SortMode NVARCHAR(50),
	@CurrentPage INT,
	@PageSize INT,	
	@TotRec INT = NULL OUTPUT
AS
BEGIN
	
	DECLARE @temp TABLE (
			[RowNum] INT PRIMARY KEY,
			[Type] [INT] NOT NULL,
			[NotificationTemplateDraftID] [INT] NULL,
			[NotificationID] [INT] NOT NULL,
			[LanguageID] [INT] NOT NULL,
			[ChannelID] [INT] NOT NULL,
			[ServiceTypeCode] [VARCHAR](50) NOT NULL,
			[NotificationTypeCode] [VARCHAR](50) NOT NULL,
			[StatusID] [INT] NOT NULL,
			[Description] [NVARCHAR](255) NOT NULL
		);


INSERT INTO    @temp (
			   [Type]
			,  [NotificationTemplateDraftID]
			,  [NotificationID]
			,  [LanguageID]
			,  [ChannelID]
			,  [ServiceTypeCode]
			,  [NotificationTypeCode]
			,  [StatusID]
			,  [Description]
			,  [RowNum]
			)
	  SELECT q.[Type]
			,q.[NotificationTemplateDraftID]
			,q.[NotificationID]
			,q.[LanguageID]
			,q.[ChannelID]
			,q.[ServiceTypeCode]
			,q.[NotificationTypeCode]
			,q.[StatusID]
			,q.[Description]
			,  ROW_NUMBER() OVER (ORDER BY
					CASE WHEN @SortBy = 'Type'							AND @SortMode = 'ASC'	THEN q.[Type]							END ASC,
					CASE WHEN @SortBy = 'NotificationTemplateDraftID'	AND @SortMode = 'ASC'	THEN q.[NotificationTemplateDraftID]	END ASC,
					CASE WHEN @SortBy = 'NotificationID'				AND @SortMode = 'ASC'	THEN q.[NotificationID]					END ASC,
					CASE WHEN @SortBy = 'LanguageID'					AND @SortMode = 'ASC'	THEN q.[LanguageID]						END ASC,
					CASE WHEN @SortBy = 'ChannelID'						AND @SortMode = 'ASC'	THEN q.[ChannelID]						END ASC,
					CASE WHEN @SortBy = 'ServiceTypeCode'				AND @SortMode = 'ASC'	THEN q.[ServiceTypeCode]				END ASC,
					CASE WHEN @SortBy = 'NotificationTypeCode'			AND @SortMode = 'ASC'	THEN q.[NotificationTypeCode]			END ASC,
					CASE WHEN @SortBy = 'StatusID'						AND @SortMode = 'ASC'	THEN q.[StatusID]						END ASC,
					CASE WHEN @SortBy = 'Description'					AND @SortMode = 'ASC'	THEN q.[Description]					END ASC,

					CASE WHEN @SortBy = 'Type'							AND @SortMode = 'DESC'	THEN q.[Type]							END DESC,
					CASE WHEN @SortBy = 'NotificationTemplateDraftID'	AND @SortMode = 'DESC'	THEN q.[NotificationTemplateDraftID]	END DESC,
					CASE WHEN @SortBy = 'NotificationID'				AND @SortMode = 'DESC'	THEN q.[NotificationID]					END DESC,
					CASE WHEN @SortBy = 'LanguageID'					AND @SortMode = 'DESC'	THEN q.[LanguageID]						END DESC,
					CASE WHEN @SortBy = 'ChannelID'						AND @SortMode = 'DESC'	THEN q.[ChannelID]						END DESC,
					CASE WHEN @SortBy = 'ServiceTypeCode'				AND @SortMode = 'DESC'	THEN q.[ServiceTypeCode]				END DESC,
					CASE WHEN @SortBy = 'NotificationTypeCode'			AND @SortMode = 'DESC'	THEN q.[NotificationTypeCode]			END DESC,
					CASE WHEN @SortBy = 'StatusID'						AND @SortMode = 'DESC'	THEN q.[StatusID]						END DESC,
					CASE WHEN @SortBy = 'Description'					AND @SortMode = 'DESC'	THEN q.[Description]					END DESC
		       ) AS [RowNum]
		FROM (
			   SELECT    1 As [Type]
					,    NULL As [NotificationTemplateDraftID]
					,  t.[NotificationID]
					,  t.[LanguageID]
					,  t.[ChannelID]
					,  s.[ServiceTypeCode]
					, nt.[NotificationTypeCode]
					,  t.[StatusID]
					,  n.[Description]
				 FROM    [NotificationTemplates] t
		   INNER JOIN    [Notifications] n
				   ON  t.[NotificationID] = n.[NotificationID]
		   INNER JOIN    [ServiceTypes] s 
				   ON  s.[ServiceTypeID] = n.[ServiceTypeID]
		   INNER JOIN    [NotificationTypes] nt
				   ON nt.[NotificationTypeID] = n.[NotificationTypeID]
				WHERE   (@Type IS NULL OR @Type = 1)
				  AND  t.[MasterTemplateID] = @MasterTemplateID
				  AND  t.[StatusID] != 4 /* Deleted */
				  AND   (@Contains IS NULL
							OR  s.[ServiceTypeCode] LIKE '%' + @Contains + '%'
							OR nt.[NotificationTypeCode] LIKE '%' + @Contains + '%'
							OR  n.[Description] LIKE '%' + @Contains + '%'
						)
					
					UNION ALL

			   SELECT    2 As [Type]
					,  d.[NotificationTemplateDraftID]
					,  d.[NotificationID]
					,  d.[LanguageID]
					,  d.[ChannelID]
					,  s.[ServiceTypeCode]
					, nt.[NotificationTypeCode]
					,  d.[StatusID]
					,  n.[Description]
				 FROM    [NotificationTemplateDrafts] d
		   INNER JOIN    [Notifications] n
				   ON  d.[NotificationID] = n.[NotificationID]
		   INNER JOIN    [ServiceTypes] s 
				   ON  s.[ServiceTypeID] = n.[ServiceTypeID]
		   INNER JOIN    [NotificationTypes] nt
				   ON nt.[NotificationTypeID] = n.[NotificationTypeID]
				WHERE   (@Type IS NULL OR @Type = 2)
				  AND  d.[MasterTemplateID] = @MasterTemplateID
				  AND   (@Contains IS NULL
							OR  s.[ServiceTypeCode] LIKE '%' + @Contains + '%'
							OR nt.[NotificationTypeCode] LIKE '%' + @Contains + '%'
							OR  n.[Description] LIKE '%' + @Contains + '%'
						)
			 ) q

	   
	 SELECT  [Type]
			,[NotificationTemplateDraftID]
			,[NotificationID]
			,[LanguageID]
			,[ChannelID]
			,[ServiceTypeCode]
			,[NotificationTypeCode]
			,[StatusID]
			,[Description]
	   FROM  @temp
	  WHERE (@CurrentPage IS NULL OR (RowNum >= ((@CurrentPage - 1) * @PageSize) + 1))
	    AND (@CurrentPage IS NULL OR (RowNum <= ((@CurrentPage) * @PageSize)));

	 SELECT  @TotRec = COUNT(*) FROM @temp;

END
GO

COMMIT TRAN
GO
