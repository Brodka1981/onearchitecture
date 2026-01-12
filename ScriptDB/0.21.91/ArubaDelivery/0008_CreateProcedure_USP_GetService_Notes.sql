USE [ArubaDelivery]
GO

/****** Object:  StoredProcedure [dbo].[USP_GetService_Notes]    Script Date: 06/12/2016 15:18:43 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[USP_GetService_Notes]') AND type in (N'P', N'PC'))
BEGIN
EXEC dbo.sp_executesql @statement = N'CREATE PROCEDURE [dbo].[USP_GetService_Notes] AS' 
END
GO


ALTER PROCEDURE [dbo].[USP_GetService_Notes]
	@ServiceID INT,
	@CurrentPage INT = NULL,
	@PageSize INT = NULL,
	@TotRec INT OUTPUT
AS
BEGIN

	DECLARE @ServiceNotes TABLE (
		RowNum INT not null,
		ServiceNoteID INT,
		ServiceID INT,
		Text NVARCHAR(MAX),
		CreatedOnUtc DATETIME,
		Operator NVARCHAR(50)
	)	
	
	INSERT INTO @ServiceNotes
	SELECT ROW_NUMBER() OVER ( ORDER BY CreatedOnUtc DESC ) AS RowNum,ServiceNoteID,
		   ServiceID,
		   Text,
		   CreatedOnUtc,
		   Operator
    FROM ServiceNotes
	WHERE ServiceID = @ServiceID
	ORDER BY CreatedOnUtc DESC
	
	SELECT @TotRec = COUNT(ServiceID) FROM @ServiceNotes

	SELECT *
	FROM @ServiceNotes
	WHERE (@CurrentPage is null or (RowNum>=((@CurrentPage)*@PageSize)+1)) 
	AND (@CurrentPage is null or (RowNum<=((@CurrentPage+1)*@PageSize)))
	ORDER BY RowNum
	
END

GO


