SET XACT_ABORT ON
BEGIN TRAN

USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'USP_ChangeOffice365DomainNamesByServiceID')
   EXEC('CREATE PROCEDURE USP_ChangeOffice365DomainNamesByServiceID AS BEGIN SET NOCOUNT ON; END')
GO


ALTER PROCEDURE USP_ChangeOffice365DomainNamesByServiceID
	@ServiceID Int,
	@PrimaryDomainName Varchar(500)
AS
BEGIN
	  
	UPDATE Office365Services
	SET PrimaryDomainName = @PrimaryDomainName
	WHERE ServiceID = @ServiceID
 
END

GO

COMMIT
GO