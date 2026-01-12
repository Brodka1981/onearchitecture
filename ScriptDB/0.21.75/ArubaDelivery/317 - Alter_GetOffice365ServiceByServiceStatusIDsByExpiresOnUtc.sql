USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetOffice365ServiceByServiceStatusIDsByExpiresOnUtc')
   EXEC('CREATE PROCEDURE GetOffice365ServiceByServiceStatusIDsByExpiresOnUtc AS BEGIN SET NOCOUNT ON; END')
GO

ALTER PROCEDURE [dbo].[GetOffice365ServiceByServiceStatusIDsByExpiresOnUtc]	
	@ServiceStatusIDs varchar(max),
	@ExpirationStartDate DateTime = NULL,
	@ExpirationEndDate DateTime = NULL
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
	inner join Services S on S.ServiceID = o3s.ServiceID
	inner join ServiceStatuses ST on S.ServiceStatusID = st.ServiceStatusID
	INNER JOIN ClassesOfService cof ON cof.ClassOfServiceID = s.ClassOfServiceID
	left join ClassOfServiceMappings M on M.ClassOfServiceId = S.ClassOfServiceID and M.CompanyId=S.CompanyID
    WHERE s.ServiceStatusID IN(SELECT Item FROM dbo.fn_SplitString(@ServiceStatusIDs, ',')) 
		  and (S.ExpiresOnUtc >= ISNULL(@ExpirationStartDate,S.ExpiresOnUtc)) 
		  and (S.ExpiresOnUtc <= ISNULL(@ExpirationEndDate, S.ExpiresOnUtc))
		  
  
END
