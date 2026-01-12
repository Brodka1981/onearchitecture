SET XACT_ABORT ON
BEGIN TRAN

USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'USP_InsertServiceNote')
   EXEC('CREATE PROCEDURE USP_InsertServiceNote AS BEGIN SET NOCOUNT ON; END')
GO


ALTER PROCEDURE USP_InsertServiceNote
	@ServiceID INT,
	@Text NVARCHAR(MAX),
	@Operator NVARCHAR(50)
AS
BEGIN
	  
	INSERT INTO ServiceNotes (ServiceID, Text, Operator)
	VALUES (@ServiceID, @Text, @Operator)
 
END
GO

COMMIT
GO