USE [ArubaDelivery]
GO

/****** Object:  StoredProcedure [dbo].[USP_ServiceExpiry_GetChannelRecipients]    Script Date: 09/03/2021 12:40:42 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT TOP 1 1 FROM sys.objects WHERE type = 'P' AND name = 'USP_ServiceExpiry_GetChannelRecipients')
    DROP PROCEDURE [dbo].[USP_ServiceExpiry_GetChannelRecipients]
GO

 
CREATE PROCEDURE [dbo].[USP_ServiceExpiry_GetChannelRecipients]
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
		,[RecipientCode] NVARCHAR(150) NOT NULL
		,[Index] INT NOT NULL
    )
 
    INSERT INTO @temp ([ChannelType],[ProductCode],[RecipientCode],[Index],[RowNum])
        SELECT
			[ChannelType]
		  ,[ProductCode]
		  ,[RecipientCode]
		  ,[Index]
          , ROW_NUMBER() OVER (ORDER BY
            CASE WHEN @SortBy = 'ChannelType'        AND @SortMode = 'ASC' THEN [ChannelType]          END ASC,
            CASE WHEN @SortBy = 'ProductCode'		AND @SortMode = 'ASC' THEN [ProductCode]      END ASC,
            CASE WHEN @SortBy = 'RecipientCode'       AND @SortMode = 'ASC' THEN [RecipientCode]         END ASC,
            CASE WHEN @SortBy = 'Index'      AND @SortMode = 'ASC' THEN [Index]        END ASC,

            CASE WHEN @SortBy = 'ChannelType'        AND @SortMode = 'DESC' THEN [ChannelType]         END DESC,
            CASE WHEN @SortBy = 'ProductCode'		AND @SortMode = 'DESC' THEN [ProductCode]     END DESC,
            CASE WHEN @SortBy = 'RecipientCode'       AND @SortMode = 'DESC' THEN [RecipientCode]        END DESC,
            CASE WHEN @SortBy = 'Index'      AND @SortMode = 'DESC' THEN [Index]       END DESC
            ) AS RowNum
        FROM [ServiceExpiryNotificationChannelRecipient]
        WHERE (@Contains IS NULL OR [ProductCode] LIKE '%' + @Contains + '%')
		AND   (@ProductCode IS NULL OR [ProductCode] = @ProductCode)
 
	SELECT [ChannelType],[ProductCode],[RecipientCode],[Index]
      FROM @temp
      WHERE (@CurrentPage IS NULL OR (RowNum >= ((@CurrentPage - 1) * @PageSize) + 1))
        AND (@CurrentPage IS NULL OR (RowNum <= ((@CurrentPage) * @PageSize)));
 
    SELECT @TotRec = COUNT(*) FROM @temp;
 
END
GO


