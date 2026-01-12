USE [ArubaDelivery]
GO

/****** Object:  StoredProcedure [dbo].[USP_ServiceExpiry_GetWindows]    Script Date: 09/03/2021 12:40:42 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT TOP 1 1 FROM sys.objects WHERE type = 'P' AND name = 'USP_ServiceExpiry_GetWindows')
    DROP PROCEDURE [dbo].[USP_ServiceExpiry_GetWindows]
GO

 
CREATE PROCEDURE [dbo].[USP_ServiceExpiry_GetWindows]
    @Contains NVARCHAR(MAX),
	@ProductCode NVARCHAR(50),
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
		,[WindowID] UNIQUEIDENTIFIER NOT NULL
		,[Threshold] INT NOT NULL
		,[Duration] INT NOT NULL
    )
 
    INSERT INTO @temp ([ChannelType],[ProductCode],[WindowID],[Threshold],[Duration],[RowNum])
        SELECT
			[ChannelType]
		  ,[ProductCode]
		  ,[WindowID]
		  ,[Threshold]
		  ,[Duration]
          , ROW_NUMBER() OVER (ORDER BY
            CASE WHEN @SortBy = 'ChannelType'        AND @SortMode = 'ASC' THEN [ChannelType]          END ASC,
            CASE WHEN @SortBy = 'ProductCode'		AND @SortMode = 'ASC' THEN [ProductCode]      END ASC,
            CASE WHEN @SortBy = 'Threshold'       AND @SortMode = 'ASC' THEN [Threshold]         END ASC,
            CASE WHEN @SortBy = 'Duration'      AND @SortMode = 'ASC' THEN [Duration]        END ASC,

            CASE WHEN @SortBy = 'ChannelType'        AND @SortMode = 'DESC' THEN [ChannelType]         END DESC,
            CASE WHEN @SortBy = 'ProductCode'		AND @SortMode = 'DESC' THEN [ProductCode]     END DESC,
            CASE WHEN @SortBy = 'Threshold'       AND @SortMode = 'DESC' THEN [Threshold]        END DESC,
            CASE WHEN @SortBy = 'Duration'      AND @SortMode = 'DESC' THEN [Duration]       END DESC
            ) AS RowNum
        FROM [ServiceExpiryNotificationWindow]
        WHERE ( @Contains IS NULL OR [ProductCode] LIKE '%' + @Contains + '%' OR [ChannelType] LIKE '%' + @Contains + '%')
		AND   (@ProductCode IS NULL OR [ProductCode] = @ProductCode)
 
	SELECT [ChannelType],[ProductCode],[WindowID],[Threshold],[Duration]
      FROM @temp
      WHERE (@CurrentPage IS NULL OR (RowNum >= ((@CurrentPage - 1) * @PageSize) + 1))
        AND (@CurrentPage IS NULL OR (RowNum <= ((@CurrentPage) * @PageSize)));
 
    SELECT @TotRec = COUNT(*) FROM @temp;
 
END
GO


