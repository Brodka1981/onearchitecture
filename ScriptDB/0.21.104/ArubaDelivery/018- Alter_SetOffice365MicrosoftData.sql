USE [ArubaDelivery]
GO
/****** Object:  StoredProcedure [dbo].[SetOffice365MicrosoftData]    Script Date: 16/01/2017 11:08:38 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

ALTER PROCEDURE SetOffice365MicrosoftData
	@ServiceID INT,
	@UserNameMicrosoft VARCHAR(150),
	@PartnerCenterCustomerId NVARCHAR(100),
	@ArubaAdminPartnerCenterCustomerUserId NVARCHAR(100),
	@ArubaAdminUserName NVARCHAR(100),
	@CustomerAdminPartnerCenterCustomerUserId NVARCHAR(100),
	@CustomerAdminUserName NVARCHAR(100),
	@SubscriptionId	NVARCHAR(100),
	@RecordTXT	NVARCHAR(50),
	@RecordTXTVerified BIT,
	@DomainConfigurationTypeID INT 

AS
BEGIN

	UPDATE Office365Services
	SET UserNameMicrosoft = @UserNameMicrosoft,
	PartnerCenterCustomerId = @PartnerCenterCustomerId,
	ArubaAdminPartnerCenterCustomerUserId = @ArubaAdminPartnerCenterCustomerUserId,
	ArubaAdminUserName = @ArubaAdminUserName,
	CustomerAdminPartnerCenterCustomerUserId = @CustomerAdminPartnerCenterCustomerUserId,
	CustomerAdminUserName = @CustomerAdminUserName,
	SubscriptionId = @SubscriptionId,
	RecordTXT = @RecordTXT,
	RecordTXTVerified = @RecordTXTVerified,
	DomainConfigurationTypeID = @DomainConfigurationTypeID
	WHERE ServiceID = @ServiceID
	
END