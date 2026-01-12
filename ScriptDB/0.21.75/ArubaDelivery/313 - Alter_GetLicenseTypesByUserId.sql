USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetLicenseTypesByUserId')
   EXEC('CREATE PROCEDURE GetLicenseTypesByUserId AS BEGIN SET NOCOUNT ON; END')
GO

ALTER PROCEDURE [dbo].[GetLicenseTypesByUserId]
	@UserId INT	
as
begin

	SELECT O365.PrimaryDomainName,
	       O365.ServiceID,
	       Ser.ServiceStatusID,
	       map.ProductCode,
	       CAST( case when Ser.ServiceStatusID in (2,4) then 1 else 0 end as bit ) IsRenewable,
	       Ser.OrderID FirstOrderId,
		   Ser.ExpiresOnUtc
	  FROM Office365Services O365 
	  JOIN Services Ser ON O365.ServiceID = Ser.ServiceID 
	  JOIN ClassesOfService CoSer ON Ser.ClassOfServiceID = CoSer.ClassOfServiceID
	  JOIN ClassOfServiceMappings map ON map.ClassOfServiceId = CoSer.ClassOfServiceID 
					  and map.CompanyId=Ser.CompanyID
	 WHERE Ser.LoginID = @UserId	 
	   and Ser.ServiceStatusID<>6	 
  
END
