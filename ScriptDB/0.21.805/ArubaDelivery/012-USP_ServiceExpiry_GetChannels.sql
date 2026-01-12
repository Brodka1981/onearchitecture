USE [ArubaDelivery]
GO

/****** Object:  StoredProcedure [dbo].[USP_ServiceExpiry_GetChannels]    Script Date: 09/03/2021 12:40:42 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT TOP 1 1 FROM sys.objects WHERE type = 'P' AND name = 'USP_ServiceExpiry_GetChannels')
    DROP PROCEDURE [dbo].[USP_ServiceExpiry_GetChannels]
GO

 
CREATE PROCEDURE [dbo].[USP_ServiceExpiry_GetChannels]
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
		 [ChannelType] NVARCHAR(50) NOT NULL
		,[ProductCode] NVARCHAR(50) NOT NULL
		,[AN2CompanyId] NVARCHAR(150) NOT NULL
		,[AN2ServiceType] NVARCHAR(150) NOT NULL
		,[AN2NotificationTypeSingle] NVARCHAR(150) NOT NULL
		,[AN2NotificationTypeMultiple] NVARCHAR(150)
		,[SendOnWeekDays] NVARCHAR(150) NOT NULL
		,[SendBetweenHours] NVARCHAR(50) NOT NULL
		,[IsEnabled] BIT NOT NULL
    )
 
    INSERT INTO @temp ([ChannelType],[ProductCode],[AN2CompanyId],[AN2ServiceType],[AN2NotificationTypeSingle],[AN2NotificationTypeMultiple],[SendOnWeekDays],[SendBetweenHours],[IsEnabled],[RowNum])
        SELECT
			[ChannelType]
		  ,[ProductCode]
		  ,[AN2CompanyId]
		  ,[AN2ServiceType]
		  ,[AN2NotificationTypeSingle]
		  ,[AN2NotificationTypeMultiple]
		  ,[SendOnWeekDays]
		  ,[SendBetweenHours]
		  ,[IsEnabled]
          , ROW_NUMBER() OVER (ORDER BY
            CASE WHEN @SortBy = 'ChannelType'        AND @SortMode = 'ASC' THEN [ChannelType]          END ASC,
            CASE WHEN @SortBy = 'ProductCode'		AND @SortMode = 'ASC' THEN [ProductCode]      END ASC,
            CASE WHEN @SortBy = 'AN2CompanyId'       AND @SortMode = 'ASC' THEN [AN2CompanyId]         END ASC,
            CASE WHEN @SortBy = 'AN2ServiceType'      AND @SortMode = 'ASC' THEN [AN2ServiceType]        END ASC,
			CASE WHEN @SortBy = 'AN2NotificationTypeSingle'      AND @SortMode = 'ASC' THEN [AN2NotificationTypeSingle]        END ASC,
            CASE WHEN @SortBy = 'AN2NotificationTypeMultiple'         AND @SortMode = 'ASC' THEN [AN2NotificationTypeMultiple]           END ASC,
            CASE WHEN @SortBy = 'SendOnWeekDays'     AND @SortMode = 'ASC' THEN [SendOnWeekDays]       END ASC,
            CASE WHEN @SortBy = 'SendBetweenHours'        AND @SortMode = 'ASC' THEN [SendBetweenHours]          END ASC,
            CASE WHEN @SortBy = 'IsEnabled'        AND @SortMode = 'ASC' THEN [IsEnabled]          END ASC,

            CASE WHEN @SortBy = 'ChannelType'        AND @SortMode = 'DESC' THEN [ChannelType]         END DESC,
            CASE WHEN @SortBy = 'ProductCode'		AND @SortMode = 'DESC' THEN [ProductCode]     END DESC,
            CASE WHEN @SortBy = 'AN2CompanyId'       AND @SortMode = 'DESC' THEN [AN2CompanyId]        END DESC,
            CASE WHEN @SortBy = 'AN2ServiceType'      AND @SortMode = 'DESC' THEN [AN2ServiceType]       END DESC,
            CASE WHEN @SortBy = 'AN2NotificationTypeSingle'      AND @SortMode = 'DESC' THEN [AN2NotificationTypeSingle]        END ASC,
			CASE WHEN @SortBy = 'AN2NotificationTypeMultiple'         AND @SortMode = 'DESC' THEN [AN2NotificationTypeMultiple]          END DESC,
            CASE WHEN @SortBy = 'SendOnWeekDays'     AND @SortMode = 'DESC' THEN [SendOnWeekDays]      END DESC,
            CASE WHEN @SortBy = 'SendBetweenHours'        AND @SortMode = 'DESC' THEN [SendBetweenHours]         END DESC,
			CASE WHEN @SortBy = 'IsEnabled'        AND @SortMode = 'DESC' THEN [IsEnabled]         END DESC
            ) AS RowNum
        FROM [ServiceExpiryNotificationChannel]
        WHERE @Contains IS NULL OR [ProductCode] LIKE '%' + @Contains + '%'
 
	SELECT [ChannelType],[ProductCode],[AN2CompanyId],[AN2ServiceType],[AN2NotificationTypeSingle],[AN2NotificationTypeMultiple],[SendOnWeekDays],[SendBetweenHours],[IsEnabled]
      FROM @temp
      WHERE (@CurrentPage IS NULL OR (RowNum >= ((@CurrentPage - 1) * @PageSize) + 1))
        AND (@CurrentPage IS NULL OR (RowNum <= ((@CurrentPage) * @PageSize)));
 
    SELECT @TotRec = COUNT(*) FROM @temp;
 
END
GO


