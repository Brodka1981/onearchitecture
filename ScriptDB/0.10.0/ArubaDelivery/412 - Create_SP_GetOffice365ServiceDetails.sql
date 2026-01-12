USE [ArubaDelivery]
GO

/****** Object:  StoredProcedure [dbo].[GetOffice365ServiceDetails]    Script Date: 03/26/2015 15:41:18 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetOffice365ServiceDetails')
	DROP PROCEDURE dbo.[GetOffice365ServiceDetails]
GO

CREATE PROCEDURE [dbo].[GetOffice365ServiceDetails]
	@LicenseId INT
as
begin

	SELECT 
		O365.ServiceID AS LicenseId,
		CAST(CASE WHEN Ser.ActivatedOnUtc IS NOT NULL AND Ser.DeactivatedOnUtc IS NULL AND Ser.ServiceStatusID NOT IN (1,7)  THEN 1 ELSE 0 END AS BIT) AS IsRenewable,
			CASE 
				WHEN Ser.ServiceStatusID IN (1, 7, 8) THEN 1
				WHEN Ser.ServiceStatusID IN (2,9) THEN 2					
				WHEN Ser.ServiceStatusID = 3 THEN 3
				WHEN Ser.ServiceStatusID = 4 OR Ser.ServiceStatusID = 6  THEN 4					
				WHEN Ser.ServiceStatusID = 99 THEN 10
			END AS StatusType,
			5 AS ServiceType,
			CoSer.ClassOfServiceID AS LicenseType,
			O365.CreatedOnUtc AS CreationDate,
			Ser.ActivatedOnUtc AS ActivationDate,
			Ser.ExpiresOnUtc AS ExpirationDate,
			Ser.DeactivatedOnUtc AS CancelationDate,
			CoSer.Description AS ProductDescription,
			Ser.Quantity AS LicenseCount,
			O365.PrimaryDomainName AS PrimaryDomainName,
			O365.UserID AS UserId
	FROM [dbo].[Office365Services] O365 
		JOIN [dbo].[Services] Ser ON O365.ServiceID = Ser.ServiceID 
		JOIN [dbo].[ClassesOfService] CoSer ON Ser.ClassOfServiceID = CoSer.ClassOfServiceID
	WHERE O365.ServiceID = @LicenseId
  
END
