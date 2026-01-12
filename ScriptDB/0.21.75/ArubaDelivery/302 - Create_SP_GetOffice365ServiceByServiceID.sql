SET XACT_ABORT ON
BEGIN TRAN

USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetOffice365ServiceByServiceID')
   EXEC('CREATE PROCEDURE GetOffice365ServiceByServiceID AS BEGIN SET NOCOUNT ON; END')
GO


ALTER PROCEDURE GetOffice365ServiceByServiceID
	@ServiceID Int
AS
BEGIN
	  
	SELECT o3s.ServiceID
	      ,s.ServiceStatusID
	      ,s.CompanyID
	      ,PrimaryDomainName
	      ,S.Quantity
	      ,CreatedOnUtc
	      ,CreatedBy
	      ,ProvisionedOnUtc
	      ,ProvisionedBy
	      ,Duration
	      ,s.LoginID
	      ,OrderID
	      ,st.Name as Office365ServiceStatusName
	      ,s.ExpiresOnUtc
  		  ,s.SuspendedOnUtc
		  ,s.DeactivatedOnUtc
	      ,m.ClassOfServiceId
	      ,m.TechnorailArticleId
	      ,m.ProductCode
		  ,m.ExternalProductCode as Office365OfferId
		  ,cof.Description
		  ,o3s.UserNameMicrosoft
		  ,o3s.PartnerCenterCustomerId
		  ,o3s.ArubaAdminPartnerCenterCustomerUserId
		  ,o3s.ArubaAdminUserName
		  ,o3s.CustomerAdminPartnerCenterCustomerUserId
		  ,o3s.CustomerAdminUserName
		  ,o3s.SubscriptionId
	FROM Office365Services O3S		  		  
	INNER JOIN dbo.Services S on S.ServiceID = o3s.ServiceID
	INNER JOIN dbo.ServiceStatuses ST on S.ServiceStatusID = st.ServiceStatusID
	INNER JOIN dbo.ClassesOfService cof ON cof.ClassOfServiceID = s.ClassOfServiceID
	LEFT JOIN dbo.ClassOfServiceMappings M on (M.ClassOfServiceId = S.ClassOfServiceID AND M.CompanyId=S.CompanyID)
    WHERE o3s.ServiceID = @ServiceID
  
END

GO

COMMIT
GO