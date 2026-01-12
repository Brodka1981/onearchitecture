USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetOffice365ServicesByUsernameMicrosoft')
   EXEC('CREATE PROCEDURE GetOffice365ServicesByUsernameMicrosoft AS BEGIN SET NOCOUNT ON; END')
GO

ALTER PROCEDURE GetOffice365ServicesByUsernameMicrosoft
	@UsernameMicrosoft varchar(100)
AS
BEGIN
	  
	SELECT o3s.ServiceID
      ,ServiceStatusID
      ,UserNameMicrosoft
      ,PartnerCenterCustomerId
      ,ArubaAdminPartnerCenterCustomerUserId
      ,ArubaAdminUserName
    FROM Office365Services o3s		  		  
	INNER JOIN dbo.Services s on s.ServiceID = o3s.ServiceID
    WHERE o3s.UserNameMicrosoft = @UsernameMicrosoft
  
END


