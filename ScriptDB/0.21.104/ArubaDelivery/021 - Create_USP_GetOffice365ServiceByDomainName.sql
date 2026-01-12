USE [ArubaDelivery]
GO
/****** Object:  StoredProcedure USP_GetOffice365ServiceByDomainName   Script Date: 31/01/2017 10:10:32 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'USP_GetOffice365ServiceByDomainName')
   EXEC('CREATE PROCEDURE USP_GetOffice365ServiceByDomainName AS BEGIN SET NOCOUNT ON; END')
GO

ALTER PROCEDURE USP_GetOffice365ServiceByDomainName
	@PrimaryDomainName varchar(200)
AS
BEGIN

	SELECT O365.ServiceID
	FROM Office365Services O365 
	WHERE O365.PrimaryDomainName = @PrimaryDomainName
END
