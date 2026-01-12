USE [ArubaNotification]

BEGIN TRAN

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'USP_Infrastructure_GetDeliveryData')
	DROP PROCEDURE [dbo].USP_Infrastructure_GetDeliveryData
GO


CREATE PROCEDURE [dbo].[USP_Infrastructure_GetDeliveryData]
	@Contains NVARCHAR(255),
	@ChannelId INT,
	@StatusId INT,
	@LanguageId INT,
	@OrderId INT,
	@ServiceId INT,

	@SortBy NVARCHAR(50),
	@SortMode NVARCHAR(50),
	@CurrentPage INT,
	@PageSize INT,	
	@TotRec INT = NULL OUTPUT
AS
BEGIN
		--SET FMTONLY OFF

		IF OBJECT_ID(N'tempdb..#DeliveryDataTemp', N'U') IS NOT NULL 
			DROP TABLE #DeliveryDataTemp;

		CREATE TABLE #DeliveryDataTemp (
			[RowNum] INT PRIMARY KEY,
			[ID] [uniqueidentifier] NOT NULL,
			[NotificationEventID] [int] NOT NULL,
			[StatusID] [int] NOT NULL,
			[ChannelID] [int] NOT NULL,
			[Recipient] [varchar](254) NOT NULL,
			[Sender] [varchar](255) NULL,
			[CreatedOnUtc] [datetime] NULL,
			[ModifiedOnUtc] [datetime] NULL,
			[IsCopy] [bit] NULL,
			[LanguageID] [int] NOT NULL,
			[OrderID] [int] NULL,
			[ServiceID] [int] NULL
		)

		INSERT INTO #DeliveryDataTemp ([ID],[NotificationEventID],[StatusID],[ChannelID],[Recipient],[Sender],[CreatedOnUtc],[ModifiedOnUtc],[IsCopy],[LanguageID],[OrderID],[ServiceID],[RowNum])
		(SELECT
			[dd].[ID],
			[dd].[NotificationEventID],
			[dd].[StatusID],
			[dd].[ChannelID],
			[dd].[Recipient],
			[dd].[Sender],
			[dd].[CreatedOnUtc],
			[dd].[ModifiedOnUtc],
			[dd].[IsCopy],
			[dd].[LanguageID],
			[ne].[OrderID],
			[ne].[ServiceID],
			ROW_NUMBER() OVER (ORDER BY
				CASE WHEN @SortBy = 'ID'					AND @SortMode = 'ASC' THEN [dd].[ID]					END ASC,
				CASE WHEN @SortBy = 'NotificationEventID'	AND @SortMode = 'ASC' THEN [dd].[NotificationEventID]	END ASC,
				CASE WHEN @SortBy = 'StatusID'				AND @SortMode = 'ASC' THEN [dd].[StatusID]				END ASC,
				CASE WHEN @SortBy = 'ChannelID'				AND @SortMode = 'ASC' THEN [dd].[ChannelID]				END ASC,
				CASE WHEN @SortBy = 'Recipient'				AND @SortMode = 'ASC' THEN [dd].[Recipient]				END ASC,
				CASE WHEN @SortBy = 'Sender'				AND @SortMode = 'ASC' THEN [dd].[Sender]				END ASC,
				CASE WHEN @SortBy = 'CreatedOnUtc'			AND @SortMode = 'ASC' THEN [dd].[CreatedOnUtc]			END ASC,
				CASE WHEN @SortBy = 'ModifiedOnUtc'			AND @SortMode = 'ASC' THEN [dd].[ModifiedOnUtc]			END ASC,
				CASE WHEN @SortBy = 'IsCopy'				AND @SortMode = 'ASC' THEN [dd].[IsCopy]				END ASC,
				CASE WHEN @SortBy = 'LanguageID'			AND @SortMode = 'ASC' THEN [dd].[LanguageID]			END ASC,
				CASE WHEN @SortBy = 'OrderID'				AND @SortMode = 'ASC' THEN [ne].[OrderID]				END ASC,
				CASE WHEN @SortBy = 'ServiceID'				AND @SortMode = 'ASC' THEN [ne].[ServiceID]				END ASC,
				
				CASE WHEN @SortBy = 'ID'					AND @SortMode = 'DESC' THEN [dd].[ID]					END DESC,
				CASE WHEN @SortBy = 'NotificationEventID'	AND @SortMode = 'DESC' THEN [dd].[NotificationEventID]	END DESC,
				CASE WHEN @SortBy = 'StatusID'				AND @SortMode = 'DESC' THEN [dd].[StatusID]				END DESC,
				CASE WHEN @SortBy = 'ChannelID'				AND @SortMode = 'DESC' THEN [dd].[ChannelID]			END DESC,
				CASE WHEN @SortBy = 'Recipient'				AND @SortMode = 'DESC' THEN [dd].[Recipient]			END DESC,
				CASE WHEN @SortBy = 'Sender'				AND @SortMode = 'DESC' THEN [dd].[Sender]				END DESC,
				CASE WHEN @SortBy = 'CreatedOnUtc'			AND @SortMode = 'DESC' THEN [dd].[CreatedOnUtc]			END DESC,
				CASE WHEN @SortBy = 'ModifiedOnUtc'			AND @SortMode = 'DESC' THEN [dd].[ModifiedOnUtc]		END DESC,
				CASE WHEN @SortBy = 'IsCopy'				AND @SortMode = 'DESC' THEN [dd].[IsCopy]				END DESC,
				CASE WHEN @SortBy = 'LanguageID'			AND @SortMode = 'DESC' THEN [dd].[LanguageID]			END DESC,
				CASE WHEN @SortBy = 'OrderID'				AND @SortMode = 'DESC' THEN [ne].[OrderID]				END DESC,
				CASE WHEN @SortBy = 'ServiceID'				AND @SortMode = 'DESC' THEN [ne].[ServiceID]			END DESC
			) AS RowNum
		FROM [DeliverData] dd WITH(NOLOCK) JOIN [NotificationEvent] ne WITH(NOLOCK) 
				ON ([dd].[NotificationEventID] = [ne].[NotificationEventID])
		WHERE
			(@StatusId IS NULL 
					OR @StatusId = [dd].[StatusID]) AND
	        (@LanguageId IS NULL 
					OR @LanguageId = [dd].[LanguageID]) AND
			(@ChannelId IS NULL 
					OR @ChannelId = [dd].[ChannelID]) AND
			(@ServiceId IS NULL 
					OR @ServiceId = [ne].[ServiceID]) AND
			(@OrderId IS NULL 
					OR @OrderId = [ne].[OrderID]) AND
			(@Contains IS NULL 
					OR [dd].[Recipient] LIKE '%' + @Contains + '%' 
			        OR [dd].[Sender] LIKE '%' + @Contains + '%'
					OR [dd].[Title] LIKE @Contains + '%')
		)


	SELECT [ID],[NotificationEventID],[StatusID],[ChannelID],[Recipient],[Sender],[CreatedOnUtc],
			[ModifiedOnUtc],[IsCopy],[LanguageID],[OrderID],[ServiceID]
	FROM #DeliveryDataTemp
	WHERE (@CurrentPage IS NULL OR (RowNum >= ((@CurrentPage - 1) * @PageSize) + 1))
		AND (@CurrentPage IS NULL OR (RowNum <= ((@CurrentPage) * @PageSize)));

	SELECT @TotRec = COUNT(*) FROM #DeliveryDataTemp;

	DROP TABLE #DeliveryDataTemp;
END
GO

COMMIT TRAN
