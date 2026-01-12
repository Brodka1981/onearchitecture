SET XACT_ABORT ON
BEGIN TRAN

USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'USP_SetOffice365ServiceDuration')
   EXEC('CREATE PROCEDURE USP_SetOffice365ServiceDuration AS BEGIN SET NOCOUNT ON; END')
GO


ALTER PROCEDURE USP_SetOffice365ServiceDuration
	@ServiceID INT,
	@Duration INT
AS
BEGIN
	  
	UPDATE Office365Services
	SET Duration = @Duration
	WHERE ServiceID = @ServiceID
 
END

GO

COMMIT
GO