use ArubaDelivery
go

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetAllOffice365Items')
	DROP PROCEDURE dbo.[GetAllOffice365Items]
GO


CREATE PROCEDURE [dbo].[GetAllOffice365Items]	
AS
BEGIN
	Select ItemID
	From Services S
	inner join ServiceItem SI On SI.ServiceID = S.ServiceID
	where S.ProvisioningTypeID = 3 -- Office365
	AND S.ServiceStatusID in (7,8,9,2) AND SI.Processed = 0
END