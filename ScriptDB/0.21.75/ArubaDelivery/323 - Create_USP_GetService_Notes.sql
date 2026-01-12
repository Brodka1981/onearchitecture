SET XACT_ABORT ON
BEGIN TRAN

USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'USP_GetService_Notes')
   EXEC('CREATE PROCEDURE USP_GetService_Notes AS BEGIN SET NOCOUNT ON; END')
GO

ALTER PROCEDURE USP_GetService_Notes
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

COMMIT
GO