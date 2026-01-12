
USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'UpdateOffice365ServiceCopyFromCorrelationServiceID')
   EXEC('CREATE PROCEDURE UpdateOffice365ServiceCopyFromCorrelationServiceID AS BEGIN SET NOCOUNT ON; END')
GO

ALTER PROCEDURE [dbo].[UpdateOffice365ServiceCopyFromCorrelationServiceID]
	@ServiceID int,
	@CorrelationServiceID int
AS
BEGIN

	-- HISTORIZE SERVICE
	DECLARE @HistoryBy VARCHAR(50) = 'UpdateOffice365ServiceCopyFromCorrelationServiceID' 
	EXEC USP_InsertServicesHistory @ServiceID, @HistoryBy

	UPDATE Office365Services
	SET PrimaryDomainName = source.PrimaryDomainName, 
       UserNameMicrosoft = source.UserNameMicrosoft, 
       PartnerCenterCustomerId = source.PartnerCenterCustomerId, 
       ArubaAdminPartnerCenterCustomerUserId = source.ArubaAdminPartnerCenterCustomerUserId, 
       ArubaAdminUserName = source.ArubaAdminUserName, 
       CustomerAdminPartnerCenterCustomerUserId = source.CustomerAdminPartnerCenterCustomerUserId, 
       CustomerAdminUserName = source.CustomerAdminUserName, 
       DomainConfigurationTypeID = source.DomainConfigurationTypeID, 
       RecordTXT = source.RecordTXT, 
       RecordTXTVerified = source.RecordTXTVerified,
	   CorrelationServiceID = @CorrelationServiceID
	FROM (
			SELECT PrimaryDomainName, 
				   UserNameMicrosoft, 
				   PartnerCenterCustomerId, 
				   ArubaAdminPartnerCenterCustomerUserId, 
				   ArubaAdminUserName, 
				   CustomerAdminPartnerCenterCustomerUserId, 
				   CustomerAdminUserName, 
				   DomainConfigurationTypeID, 
				   RecordTXT, 
				   RecordTXTVerified
			 FROM Office365Services
			WHERE ServiceID = @CorrelationServiceID 
	  ) AS source
	  WHERE ServiceID = @ServiceID

END

