USE [ArubaDelivery]
GO
/****** Object:  StoredProcedure GetOffice365DnsConfigurationReminder   Script Date: 06/02/2017 10:10:32 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetOffice365DnsConfigurationReminder')
   EXEC('CREATE PROCEDURE GetOffice365DnsConfigurationReminder AS BEGIN SET NOCOUNT ON; END')
GO

ALTER PROCEDURE GetOffice365DnsConfigurationReminder
	@DaysFromLastModify INT
AS
BEGIN

	--Start day to count (AAAA-MM-DD 00:00:00.000)
	DECLARE @StartModifiedDate DATETIME = CAST(DATEADD(DAY, @DaysFromLastModify, GETUTCDATE()) AS DATE)
	--End day to count (AAAA-MM-DD 23:59:59.000)
	DECLARE @EndModifiedDate DATETIME = DATEADD(SECOND, -1, CAST(CAST(DATEADD(DAY, @DaysFromLastModify + 1, GETUTCDATE()) AS DATE) AS DATETIME))

	SELECT O.ServiceID
	      ,S.ServiceStatusID
	      ,S.CompanyID
	      ,O.PrimaryDomainName
	      ,S.Quantity
	      ,S.CreatedOnUtc
	      ,O.CreatedBy
	      ,O.ProvisionedOnUtc
	      ,O.ProvisionedBy
	      ,O.Duration
	      ,S.LoginID
	      ,S.OrderID
	      ,S.ExpiresOnUtc
  		  ,S.SuspendedOnUtc
		  ,S.DeactivatedOnUtc
	      ,M.ClassOfServiceId
	      ,M.TechnorailArticleId
	      ,M.ProductCode
		  ,M.ExternalProductCode as Office365OfferId
		  ,O.UserNameMicrosoft
		  ,O.PartnerCenterCustomerId
		  ,O.ArubaAdminPartnerCenterCustomerUserId
		  ,O.ArubaAdminUserName
		  ,O.CustomerAdminPartnerCenterCustomerUserId
		  ,O.CustomerAdminUserName
		  ,O.SubscriptionId
		  ,O.DomainConfigurationTypeID
		  ,O.RecordTXT
		  ,O.RecordTXTVerified
	FROM Office365Services O
	INNER JOIN Services S ON S.ServiceID = O.ServiceID
	LEFT JOIN ClassOfServiceMappings M on (M.ClassOfServiceId = S.ClassOfServiceID AND M.CompanyId=S.CompanyID)
	WHERE S.ServiceStatusID = 1 --Activating
	AND O.RecordTXT IS NOT NULL
	AND LTRIM(RTRIM(O.RecordTXT)) <> ''
	AND O.RecordTXTVerified = 0
	AND S.ModifiedOnUtc IS NOT NULL
	AND S.ModifiedOnUtc BETWEEN @StartModifiedDate AND @EndModifiedDate
	ORDER BY S.ModifiedOnUtc
	
END
