USE [ArubaDelivery]
GO
/****** Object:  StoredProcedure [dbo].[GetOffice365ServiceDetails]    Script Date: 06/03/2024 17:41:13 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

ALTER PROCEDURE [dbo].[GetOffice365ServiceDetails]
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
				WHEN Ser.ServiceStatusID = 11 THEN 11
				WHEN Ser.ServiceStatusID = 28 THEN 28
			END AS StatusType,
			5 AS ServiceType,
			CoSer.ClassOfServiceID AS LicenseType,
			Ser.CreatedOnUtc AS CreationDate,
			Ser.ActivatedOnUtc AS ActivationDate,
			Ser.ExpiresOnUtc AS ExpirationDate,
			Ser.DeactivatedOnUtc AS CancelationDate,
			CoSer.Description AS ProductDescription,
			Ser.Quantity AS LicenseCount,
			O365.PrimaryDomainName AS PrimaryDomainName,
			O365.CustomerAdminUserName,
			Ser.LoginID AS UserId,
			O365.DomainConfigurationTypeID,
			O365.RecordTXT,
			O365.RecordTXTVerified
	FROM Office365Services O365 
	INNER JOIN Services Ser ON O365.ServiceID = Ser.ServiceID 
	INNER JOIN ClassesOfService CoSer ON Ser.ClassOfServiceID = CoSer.ClassOfServiceID
	WHERE O365.ServiceID = @LicenseId
  
END