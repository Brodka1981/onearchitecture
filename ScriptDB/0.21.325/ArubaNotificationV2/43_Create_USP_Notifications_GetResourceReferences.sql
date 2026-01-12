SET XACT_ABORT ON
BEGIN TRAN
  
USE [ArubaNotificationV2]
GO

IF EXISTS (SELECT TOP 1 1 FROM sys.objects WHERE type = 'P' AND name = 'USP_Notifications_GetResourceReferences')
	DROP PROCEDURE [dbo].[USP_Notifications_GetResourceReferences]
GO

CREATE PROCEDURE [dbo].[USP_Notifications_GetResourceReferences]
	@ResourceID INT,
	@Contains NVARCHAR(255) = NULL,
	@Type INT = NULL, /* 0 - MasterTemplates, 1 - NotificationTemplates */

	@SortBy NVARCHAR(50),
	@SortMode NVARCHAR(50),
	@CurrentPage INT,
	@PageSize INT,	
	@TotRec INT = NULL OUTPUT
AS
BEGIN
	
	DECLARE @ResourceName VARCHAR(50) = NULL
	SELECT @ResourceName = [ResourceName]
	  FROM [Resources]
	 WHERE [ResourceID] = @ResourceID

	IF (@ResourceName IS NULL)
	BEGIN
		RAISERROR('VLD_NOTIFICATION_NON_EXISTING_RESOURCE|Resource does not exist.', 16, 1);
		RETURN;
	END
	
	DECLARE @temp TABLE (
			[RowNum] INT PRIMARY KEY,
			[Type] [INT] NOT NULL,
			[MasterTemplateID] [INT] NULL,
			[NotificationID] [INT] NULL,
			[LanguageID] [INT] NULL,
			[ChannelID] [INT] NULL,
			[MasterTemplateName] [VARCHAR](50) NULL,
			[ServiceTypeCode] [VARCHAR](50) NULL,
			[NotificationTypeCode] [VARCHAR](50) NULL,
			[StatusID] [INT] NOT NULL,
			[Description] [NVARCHAR](255) NOT NULL
		);


 INSERT INTO     @temp (
				 [Type]
			,    [MasterTemplateID]
			,    [NotificationID]
			,    [LanguageID]
			,    [ChannelID]
			,    [MasterTemplateName]
			,    [ServiceTypeCode]
			,    [NotificationTypeCode]
			,    [StatusID]
			,    [Description]
			,    [RowNum]
			)
	  SELECT   q.[Type]
			,  q.[MasterTemplateID]
			,  q.[NotificationID]
			,  q.[LanguageID]
			,  q.[ChannelID]
			,  q.[MasterTemplateName]
			,  q.[ServiceTypeCode]
			,  q.[NotificationTypeCode]
			,  q.[StatusID]
			,  q.[Description]
			,    ROW_NUMBER() OVER (ORDER BY
					CASE WHEN @SortBy = 'Type'							AND @SortMode = 'ASC'	THEN  q.[Type]					END ASC,
					CASE WHEN @SortBy = 'MasterTemplateID'				AND @SortMode = 'ASC'	THEN  q.[MasterTemplateID]		END ASC,
					CASE WHEN @SortBy = 'NotificationID'				AND @SortMode = 'ASC'	THEN  q.[NotificationID]		END ASC,
					CASE WHEN @SortBy = 'LanguageID'					AND @SortMode = 'ASC'	THEN  q.[LanguageID]			END ASC,
					CASE WHEN @SortBy = 'ChannelID'						AND @SortMode = 'ASC'	THEN  q.[ChannelID]				END ASC,
					CASE WHEN @SortBy = 'MasterTemplateName'			AND @SortMode = 'ASC'	THEN  q.[MasterTemplateName]	END ASC,
					CASE WHEN @SortBy = 'ServiceTypeCode'				AND @SortMode = 'ASC'	THEN  q.[ServiceTypeCode]		END ASC,
					CASE WHEN @SortBy = 'NotificationTypeCode'			AND @SortMode = 'ASC'	THEN  q.[NotificationTypeCode]	END ASC,
					CASE WHEN @SortBy = 'StatusID'						AND @SortMode = 'ASC'	THEN  q.[StatusID]				END ASC,
					CASE WHEN @SortBy = 'Description'					AND @SortMode = 'ASC'	THEN  q.[Description]			END ASC,
					
					CASE WHEN @SortBy = 'Type'							AND @SortMode = 'DESC'	THEN  q.[Type]					END DESC,
					CASE WHEN @SortBy = 'MasterTemplateID'				AND @SortMode = 'DESC'	THEN  q.[MasterTemplateID]		END DESC,
					CASE WHEN @SortBy = 'NotificationID'				AND @SortMode = 'DESC'	THEN  q.[NotificationID]		END DESC,
					CASE WHEN @SortBy = 'LanguageID'					AND @SortMode = 'DESC'	THEN  q.[LanguageID]			END DESC,
					CASE WHEN @SortBy = 'ChannelID'						AND @SortMode = 'DESC'	THEN  q.[ChannelID]				END DESC,
					CASE WHEN @SortBy = 'MasterTemplateName'			AND @SortMode = 'DESC'	THEN  q.[MasterTemplateName]	END DESC,
					CASE WHEN @SortBy = 'ServiceTypeCode'				AND @SortMode = 'DESC'	THEN  q.[ServiceTypeCode]		END DESC,
					CASE WHEN @SortBy = 'NotificationTypeCode'			AND @SortMode = 'DESC'	THEN  q.[NotificationTypeCode]	END DESC,
					CASE WHEN @SortBy = 'StatusID'						AND @SortMode = 'DESC'	THEN  q.[StatusID]				END DESC,
					CASE WHEN @SortBy = 'Description'					AND @SortMode = 'DESC'	THEN  q.[Description]			END DESC
		         ) AS [RowNum]
		FROM (
			
			  SELECT     0 As [Type]
					, mt.[MasterTemplateID]
					,    NULL As [NotificationID]
					,    NULL As [LanguageID]
					,    NULL As [ChannelID]
					, mt.[MasterTemplateName]
					,    NULL As [ServiceTypeCode]
					,    NULL As [NotificationTypeCode]
					, mt.[StatusID]
					, mt.[Description]
				FROM     [MasterTemplates] mt
		  INNER JOIN     [MasterTemplateUsedResources] mur
				  ON mur.[MasterTemplateID] = mt.[MasterTemplateID]
			   WHERE    (@Type IS NULL OR @Type = 0)
			     AND mur.[ResourceName] = @ResourceName
				 AND  mt.[StatusID] != 4 /* Deleted */
				 AND    (@Contains IS NULL
							OR mt.[MasterTemplateName] LIKE '%' + @Contains + '%'
							OR mt.[Description] LIKE '%' + @Contains + '%'
						)

					UNION ALL

			  SELECT     1 As [Type]
					,    NULL As [MasterTemplateID]
					,  t.[NotificationID]
					,  t.[LanguageID]
					,  t.[ChannelID]
					,    NULL As [MasterTemplateName]
					,  s.[ServiceTypeCode]
					, nt.[NotificationTypeCode]
					,  t.[StatusID]
					,  n.[Description]
				FROM     [NotificationTemplates] t
		  INNER JOIN     [UsedResources] ur
				  ON  ur.[NotificationID] = t.[NotificationID]
				 AND  ur.[LanguageID] = t.[LanguageID]
				 AND  ur.[ChannelID] = t.[ChannelID]
		  INNER JOIN     [Notifications] n
				  ON   t.[NotificationID] = n.[NotificationID]
		  INNER JOIN     [ServiceTypes] s 
				  ON   s.[ServiceTypeID] = n.[ServiceTypeID]
		  INNER JOIN     [NotificationTypes] nt
				  ON  nt.[NotificationTypeID] = n.[NotificationTypeID]
			   WHERE    (@Type IS NULL OR @Type = 1)
			     AND  ur.[ResourceName] = @ResourceName
				 AND   t.[StatusID] != 4 /* Deleted */
				 AND    (@Contains IS NULL
							OR  s.[ServiceTypeCode] LIKE '%' + @Contains + '%'
							OR nt.[NotificationTypeCode] LIKE '%' + @Contains + '%'
							OR  n.[Description] LIKE '%' + @Contains + '%'
						)
			 ) q


	 SELECT  [Type]
			,[MasterTemplateID]
			,[NotificationID]
			,[LanguageID]
			,[ChannelID]
			,[MasterTemplateName]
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
