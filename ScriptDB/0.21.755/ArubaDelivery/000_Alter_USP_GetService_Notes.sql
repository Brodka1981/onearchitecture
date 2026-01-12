USE [ArubaDelivery]
GO

/****** Object:  StoredProcedure [dbo].[USP_GetService_Notes]    Script Date: 11/5/2020 3:44:25 PM ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO


ALTER PROCEDURE [dbo].[USP_GetService_Notes]
	@ServiceIDs VARCHAR(255),
	@CurrentPage INT = NULL,
	@PageSize INT = NULL,
	@TotRec INT OUTPUT
AS
BEGIN
	
	SET TRANSACTION ISOLATION LEVEL READ UNCOMMITTED

	DECLARE @ServiceNotes TABLE (
		RowNum INT not null,
		ServiceNoteID INT,
		ServiceID INT,
		Text NVARCHAR(MAX),
		CreatedOnUtc DATETIME,
		Operator NVARCHAR(50),
        [Priority] INT
	)	
	
	INSERT INTO @ServiceNotes
	SELECT ROW_NUMBER() OVER ( ORDER BY CreatedOnUtc DESC ) AS RowNum,
			ServiceNoteID,
			ServiceID,
			Text,
			CreatedOnUtc,
			Operator,
            [Priority]
    FROM ServiceNotes WITH(NOLOCK)
	WHERE ServiceID IN (SELECT CAST(Item AS INT) FROM dbo.fn_SplitString(@ServiceIDs, ','))
	ORDER BY CreatedOnUtc DESC
	
	SELECT @TotRec = COUNT(ServiceID) FROM @ServiceNotes

	SELECT *
	FROM @ServiceNotes
	WHERE (@CurrentPage is null or (RowNum>=((@CurrentPage)*@PageSize)+1)) 
	AND (@CurrentPage is null or (RowNum<=((@CurrentPage+1)*@PageSize)))
	ORDER BY RowNum
	
END
GO