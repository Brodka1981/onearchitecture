USE [ArubaDelivery]
GO

/****** Object:  StoredProcedure [dbo].[USP_ServiceExpiry_GetAvailableLanguages]    Script Date: 09/03/2021 12:40:42 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT TOP 1 1 FROM sys.objects WHERE type = 'P' AND name = 'USP_ServiceExpiry_GetAvailableLanguages')
    DROP PROCEDURE [dbo].[USP_ServiceExpiry_GetAvailableLanguages]
GO

 
CREATE PROCEDURE [dbo].[USP_ServiceExpiry_GetAvailableLanguages]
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
		 [LanguageCode] NVARCHAR(10) NOT NULL
		,[LanguageName] NVARCHAR(100) NOT NULL
    )
 
    INSERT INTO @temp ([LanguageCode],[LanguageName],[RowNum])
        SELECT
			[LanguageCode]
		  ,[LanguageName]
          , ROW_NUMBER() OVER (ORDER BY
            CASE WHEN @SortBy = 'LanguageCode'        AND @SortMode = 'ASC' THEN [LanguageCode]          END ASC,
            CASE WHEN @SortBy = 'LanguageName'		AND @SortMode = 'ASC' THEN [LanguageName]      END ASC,
 
            CASE WHEN @SortBy = 'LanguageCode'        AND @SortMode = 'DESC' THEN [LanguageCode]         END DESC,
            CASE WHEN @SortBy = 'LanguageName'		AND @SortMode = 'DESC' THEN [LanguageName]     END DESC
            ) AS RowNum
        FROM [AvailableLanguage]
        WHERE @Contains IS NULL OR [LanguageName] LIKE '%' + @Contains + '%'
 
	SELECT [LanguageCode],[LanguageName]
      FROM @temp
      WHERE (@CurrentPage IS NULL OR (RowNum >= ((@CurrentPage - 1) * @PageSize) + 1))
        AND (@CurrentPage IS NULL OR (RowNum <= ((@CurrentPage) * @PageSize)));
 
    SELECT @TotRec = COUNT(*) FROM @temp;
 
END
GO


