use ArubaDelivery
go

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetAvailableOffice365Domains')
	DROP PROCEDURE dbo.[GetAvailableOffice365Domains]
GO


CREATE PROCEDURE [dbo].[GetAvailableOffice365Domains]
	@CompanyID INT
	
AS
BEGIN

	Select Office365AvailableDomainsID,DomainName
	From Office365AvailableDomains
	where CompanyID = @CompanyID

END