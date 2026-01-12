USE [ArubaDelivery]
GO

/****** Object:  StoredProcedure [dbo].[USP_ServiceExpiry_GetNotificationsSent]    Script Date: 09/04/2021 12:40:42 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT TOP 1 1 FROM sys.objects WHERE type = 'P' AND name = 'USP_ServiceExpiry_GetNotificationsSent')
    DROP PROCEDURE [dbo].[USP_ServiceExpiry_GetNotificationsSent]
GO

 
CREATE PROCEDURE [dbo].[USP_ServiceExpiry_GetNotificationsSent]
    @ServiceId INT,
	@ServiceTypeCode INT,
	@StartDateExpire DATETIME,
	@EndDateExpire DATETIME,
	@StartDateSent DATETIME,
	@EndDateSent DATETIME,
    @SortBy NVARCHAR(50),
    @SortMode NVARCHAR(50),
    @CurrentPage INT,
    @PageSize INT,  
    @TotRec INT = NULL OUTPUT
AS
BEGIN
 
    DECLARE @temp TABLE (
         [RowNum] INT PRIMARY KEY,
		 [ServiceExpiryNotificationHistoryDetailID] INT NOT NULL
		,[ServiceExpiryNotificationHistoryID] INT
		,[ServiceId] INT NOT NULL
		,[ServiceType] INT NOT NULL
		,[ExpireDate] DATETIME NOT NULL
		,[SentToNotification] BIT NOT NULL
		,[Address] NVARCHAR(150) NOT NULL
		,[SentDate] DATETIME NOT NULL
		,[ServiceExpiryNotificationHistoryExecutionID] INT
    )

    INSERT INTO @temp ([ServiceExpiryNotificationHistoryDetailID],[ServiceExpiryNotificationHistoryID],[ServiceId],[ServiceType],[ExpireDate],[SentToNotification],[Address],[SentDate],[ServiceExpiryNotificationHistoryExecutionID],[RowNum])
        SELECT
			[ServiceExpiryNotificationHistoryDetailID]
		  ,[ServiceExpiryNotificationHistoryID]
		  ,[ServiceId]
		  ,[ServiceType]
		  ,[ExpireDate]
		  ,[SentToNotification]
		  ,[Address]
		  ,[SentDate]
		  ,[ServiceExpiryNotificationHistoryExecutionID]
          , ROW_NUMBER() OVER (ORDER BY
            CASE WHEN @SortBy = 'ServiceId'        AND @SortMode = 'ASC' THEN [ServiceId]          END ASC,
            CASE WHEN @SortBy = 'ServiceType'		AND @SortMode = 'ASC' THEN [ServiceType]      END ASC,
            CASE WHEN @SortBy = 'ExpireDate'       AND @SortMode = 'ASC' THEN [ExpireDate]         END ASC,
            CASE WHEN @SortBy = 'Address'      AND @SortMode = 'ASC' THEN [Address]        END ASC,
			CASE WHEN @SortBy = 'SentDate'      AND @SortMode = 'ASC' THEN [SentDate]        END ASC,

            CASE WHEN @SortBy = 'ServiceId'        AND @SortMode = 'DESC' THEN [ServiceId]         END DESC,
            CASE WHEN @SortBy = 'ServiceType'		AND @SortMode = 'DESC' THEN [ServiceType]     END DESC,
            CASE WHEN @SortBy = 'ExpireDate'       AND @SortMode = 'DESC' THEN [ExpireDate]        END DESC,
            CASE WHEN @SortBy = 'Address'      AND @SortMode = 'DESC' THEN [Address]       END DESC,
			CASE WHEN @SortBy = 'SentDate'      AND @SortMode = 'DESC' THEN [SentDate]       END DESC
            ) AS RowNum
        FROM [ServiceExpiryNotificationHistoryDetail]
        WHERE ( @ServiceId IS NULL OR [ServiceId] = @ServiceId)
		AND   (@ServiceTypeCode IS NULL OR [ServiceType] = @ServiceTypeCode)
		AND   (@StartDateExpire IS NULL OR [ExpireDate] >= @StartDateExpire)
		AND   (@EndDateExpire IS NULL OR [ExpireDate] <= @EndDateExpire)
		AND   (@StartDateSent IS NULL OR [SentDate] >= @StartDateSent)
		AND   (@EndDateSent IS NULL OR [SentDate] <= @EndDateSent)

	SELECT [ServiceExpiryNotificationHistoryDetailID],[ServiceExpiryNotificationHistoryID],[ServiceId],[ServiceType],[ExpireDate],[SentToNotification],[Address],[SentDate],[ServiceExpiryNotificationHistoryExecutionID]
      FROM @temp
      WHERE (@CurrentPage IS NULL OR (RowNum >= ((@CurrentPage - 1) * @PageSize) + 1))
        AND (@CurrentPage IS NULL OR (RowNum <= ((@CurrentPage) * @PageSize)));
 
    SELECT @TotRec = COUNT(*) FROM @temp;
 
END
GO


