USE [ArubaDelivery]
GO

/****** Object:  StoredProcedure [dbo].[USP_ServiceExpiry_GetConfigurations]    Script Date: 09/03/2021 12:40:42 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT TOP 1 1 FROM sys.objects WHERE type = 'P' AND name = 'USP_ServiceExpiry_GetConfigurations')
    DROP PROCEDURE [dbo].[USP_ServiceExpiry_GetConfigurations]
GO

 
CREATE PROCEDURE [dbo].[USP_ServiceExpiry_GetConfigurations]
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
		 [ProductCode] NVARCHAR(50) NOT NULL
		,[ProductName] NVARCHAR(150) NOT NULL
		,[ProductType] INT NOT NULL
		,[UserDataSourceType] INT NOT NULL
		,[UserDataSourceIdentifier] NVARCHAR(150) NOT NULL
		,[ServiceDataSourceType] INT NOT NULL
		,[ServiceDataSourceIdentifier] NVARCHAR(510) NOT NULL
		,[DefaultLanguageCode] NVARCHAR(10) NOT NULL
    )
 
    INSERT INTO @temp ([ProductCode],[ProductName],[ProductType],[UserDataSourceType],[UserDataSourceIdentifier],[ServiceDataSourceType],[ServiceDataSourceIdentifier],[DefaultLanguageCode],[RowNum])
        SELECT
			[ProductCode]
		  ,[ProductName]
		  ,[ProductType]
		  ,[UserDataSourceType]
		  ,[UserDataSourceIdentifier]
		  ,[ServiceDataSourceType]
		  ,[ServiceDataSourceIdentifier]
		  ,[DefaultLanguageCode]
          , ROW_NUMBER() OVER (ORDER BY
            CASE WHEN @SortBy = 'ProductCode'        AND @SortMode = 'ASC' THEN [ProductCode]          END ASC,
            CASE WHEN @SortBy = 'ProductName'		AND @SortMode = 'ASC' THEN [ProductName]      END ASC,
            CASE WHEN @SortBy = 'ProductType'       AND @SortMode = 'ASC' THEN [ProductType]         END ASC,
            CASE WHEN @SortBy = 'UserDataSourceType'      AND @SortMode = 'ASC' THEN [UserDataSourceType]        END ASC,
			CASE WHEN @SortBy = 'UserDataSourceIdentifier'      AND @SortMode = 'ASC' THEN [UserDataSourceIdentifier]        END ASC,
            CASE WHEN @SortBy = 'ServiceDataSourceType'         AND @SortMode = 'ASC' THEN [ServiceDataSourceType]           END ASC,
            CASE WHEN @SortBy = 'ServiceDataSourceIdentifier'     AND @SortMode = 'ASC' THEN [ServiceDataSourceIdentifier]       END ASC,
            CASE WHEN @SortBy = 'DefaultLanguageCode'        AND @SortMode = 'ASC' THEN [DefaultLanguageCode]          END ASC,
 
            CASE WHEN @SortBy = 'ProductCode'        AND @SortMode = 'DESC' THEN [ProductCode]         END DESC,
            CASE WHEN @SortBy = 'ProductName'		AND @SortMode = 'DESC' THEN [ProductName]     END DESC,
            CASE WHEN @SortBy = 'ProductType'       AND @SortMode = 'DESC' THEN [ProductType]        END DESC,
            CASE WHEN @SortBy = 'UserDataSourceType'      AND @SortMode = 'DESC' THEN [UserDataSourceType]       END DESC,
            CASE WHEN @SortBy = 'UserDataSourceIdentifier'      AND @SortMode = 'DESC' THEN [UserDataSourceIdentifier]        END ASC,
			CASE WHEN @SortBy = 'ServiceDataSourceType'         AND @SortMode = 'DESC' THEN [ServiceDataSourceType]          END DESC,
            CASE WHEN @SortBy = 'ServiceDataSourceIdentifier'     AND @SortMode = 'DESC' THEN [ServiceDataSourceIdentifier]      END DESC,
            CASE WHEN @SortBy = 'DefaultLanguageCode'        AND @SortMode = 'DESC' THEN [DefaultLanguageCode]         END DESC
            ) AS RowNum
        FROM [ServiceExpiryNotificationConfiguration]
        WHERE @Contains IS NULL OR [ProductName] LIKE '%' + @Contains + '%'
 
	SELECT [ProductCode],[ProductName],[ProductType],[UserDataSourceType],[UserDataSourceIdentifier],[ServiceDataSourceType],[ServiceDataSourceIdentifier],[DefaultLanguageCode]
      FROM @temp
      WHERE (@CurrentPage IS NULL OR (RowNum >= ((@CurrentPage - 1) * @PageSize) + 1))
        AND (@CurrentPage IS NULL OR (RowNum <= ((@CurrentPage) * @PageSize)));
 
    SELECT @TotRec = COUNT(*) FROM @temp;
 
END
GO


