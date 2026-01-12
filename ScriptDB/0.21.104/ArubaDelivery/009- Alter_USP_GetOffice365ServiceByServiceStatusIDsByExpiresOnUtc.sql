USE [ArubaDelivery]
GO
/****** Object:  StoredProcedure [dbo].[GetOffice365ServiceByServiceStatusIDsByExpiresOnUtc]    Script Date: 22/12/2016 10:26:10 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

ALTER PROCEDURE GetOffice365ServiceByServiceStatusIDsByExpiresOnUtc
	@ServiceStatusIDs varchar(max),
	@ExpirationStartDate DateTime = NULL,
	@ExpirationEndDate DateTime = NULL
AS
BEGIN
	  
	SELECT o3s.ServiceID
	      ,S.ServiceStatusID
	      ,S.CompanyID
	      ,PrimaryDomainName
	      ,S.Quantity
	      ,S.CreatedOnUtc
	      ,CreatedBy
	      ,ProvisionedOnUtc
	      ,ProvisionedBy
	      ,Duration
	      ,S.LoginID
	      ,OrderID
	      ,st.Name as Office365ServiceStatusName
	      ,S.ExpiresOnUtc
  		  ,S.SuspendedOnUtc
		  ,S.DeactivatedOnUtc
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
	LEFT JOIN ClassOfServiceMappings M on M.ClassOfServiceId = S.ClassOfServiceID and M.CompanyId=S.CompanyID
    WHERE s.ServiceStatusID IN(SELECT Item FROM fn_SplitString(@ServiceStatusIDs, ',')) 
	AND (S.ExpiresOnUtc >= ISNULL(@ExpirationStartDate,S.ExpiresOnUtc)) 
	AND (S.ExpiresOnUtc <= ISNULL(@ExpirationEndDate, S.ExpiresOnUtc))
		  
  
END
