USE [ArubaDelivery]
GO
/****** Object:  StoredProcedure [dbo].[GetOffice365ServiceByServiceID]    Script Date: 22/12/2016 10:23:46 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

ALTER PROCEDURE GetOffice365ServiceByServiceID
	@ServiceID Int
AS
BEGIN
	  
	SELECT o3s.ServiceID
		  ,o3s.CorrelationServiceID
	      ,S.ServiceStatusID
	      ,S.CompanyID
	      ,PrimaryDomainName
	      ,S.Quantity
	      ,S.CreatedOnUtc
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
		  ,o3s.DomainConfigurationTypeID
		  ,o3s.RecordTXT
		  ,o3s.RecordTXTVerified
	FROM Office365Services O3S		  		  
	INNER JOIN Services S on S.ServiceID = o3s.ServiceID
	INNER JOIN ServiceStatuses ST on S.ServiceStatusID = st.ServiceStatusID
	INNER JOIN ClassesOfService cof ON cof.ClassOfServiceID = s.ClassOfServiceID
	LEFT JOIN ClassOfServiceMappings M on (M.ClassOfServiceId = S.ClassOfServiceID AND M.CompanyId=S.CompanyID)
    WHERE o3s.ServiceID = @ServiceID
  
END
