USE [ArubaDelivery]
GO


SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'CreateFiberService')
    DROP PROCEDURE [dbo].[CreateFiberService]
GO

CREATE PROCEDURE [dbo].[CreateFiberService]
(
    @CompanyId INT,
    @ProvisioningTypeId INT,
    @ClassOfServiceId INT,
    @OrderId INT,
    @CustomerId INT,
    @LoginId  INT,
    @Login  VARCHAR(50),
    @CreatedOnUtc DATETIME,
    @FiberServiceTypeCode NVARCHAR(50),
    @ConnectivityStatusId INT,
    @InternalStatusId INT,
    @Duration INT,
    @ContactFirstName NVARCHAR(150),
    @ContactLastName NVARCHAR(150),
    @ContactPhoneNumber VARCHAR(50),
    @ContactPhoneCountryCode VARCHAR(4),
    @ActivationBuildingId VARCHAR(150),
    @ActivationEgonAddressNumberId BIGINT,
    @ActivationCity VARCHAR(50),
    @ActivationAddress VARCHAR(150),
    @ActivationAddressNumber VARCHAR(20),
	@ActivationZipCode VARCHAR(5),
	@ActivationIstatCode VARCHAR(10),
	@ActivationProvinceCode VARCHAR(5),
    @ActivationAppointmentDate DATETIME,
    @FiberServiceActivationAppointmentStatusId INT,
	@POP VARCHAR(100),
	@RouterTypeCode NVARCHAR(50),
	@SupportTypeCode NVARCHAR(50),
    @ActivationBillingTypeCode NVARCHAR(50),
	@FiberServiceActivationTypeId INT,
	@PriceListCode VARCHAR(50),
    @AreaCode VARCHAR(50),
    @FiberServiceConnectionTypeId INT,
	@FiberServiceConnectionTypeVariantId INT,
	@EstimatedDownloadSpeed NVARCHAR(50),
	@EstimatedUploadSpeed NVARCHAR(50),
    @ServiceId INT OUTPUT
)
AS
BEGIN

    DECLARE @FiberServiceTypeId INT = (SELECT Id FROM FiberServiceTypes WHERE Code = @FiberServiceTypeCode)
	DECLARE @ProviderId INT = (SELECT FiberServiceProviderId FROM FiberServiceConnectionTypes WHERE FiberServiceConnectionTypeId = @FiberServiceConnectionTypeId)

    DECLARE @RouterTypeId INT = (SELECT FiberServiceRouterTypeId FROM FiberServiceRouterTypes WHERE Code = @RouterTypeCode AND FiberServiceProviderId = @ProviderId)
	DECLARE @SupportTypeId INT = (SELECT FiberServiceSupportTypeId FROM FiberServiceSupportTypes WHERE Code = @SupportTypeCode)
	DECLARE @ActivationBillingTypeId INT = (SELECT FiberServiceActivationBillingTypeId FROM FiberServiceActivationBillingTypes WHERE Code = @ActivationBillingTypeCode)
    DECLARE @StandardBillingRateId INT = (SELECT RateId FROM FiberServiceBillingRates WHERE IsStandard = 1)

    INSERT INTO Services (
        ParentServiceID,
        CompanyID,
        CustomerID,
        ProvisioningTypeID,
        ClassOfServiceID,
        Quantity,
        ServiceStatusID,
        OrderID,
        LoginID,
        [Login],
        CreatedOnUtc
	)
    VALUES (
        NULL,
        @CompanyID,
        @CustomerId,
        @ProvisioningTypeId,
        @ClassOfServiceId,
        1,
        @InternalStatusId,
        @OrderId,
        @LoginId,
        @Login,
        @CreatedOnUtc
	)

    SET @ServiceId = SCOPE_IDENTITY()

    INSERT INTO FiberServices (
        ServiceId,
        FiberServiceType,
        ConnectivityServiceStatusId,
        Duration,
        ContactFirstName,
        ContactLastName,
        ContactPhoneNumber,
        ContactPhoneCountryCode,
        ActivationBuildingId,
        ActivationEgonAddressNumberId,
        ActivationCity,
        ActivationAddress,
        ActivationAddressNumber,
		ActivationZipCode,
		ActivationIstatCode,
		ActivationProvinceCode,
        ActivationAppointmentDate,
        FiberServiceActivationAppointmentStatusId,
		POP,
		IsProvisioningLockSet,
		ProvisioningLockId,
		ProvisioningLockExpiresOnUtc,
		RouterTypeId,
		SupportTypeId,
        ActivationBillingTypeId,
		FiberServiceActivationTypeId,
		PriceListCode,
        AreaCode,
        FiberServiceConnectionTypeId,
		FiberServiceConnectionTypeVariantId,
		EstimatedDownloadSpeed,
		EstimatedUploadSpeed,
        BillingRateId
    )
    VALUES (
        @ServiceId,
        @FiberServiceTypeId,
        @ConnectivityStatusId,
        @Duration,
        @ContactFirstName,
        @ContactLastName,
        @ContactPhoneNumber,
        @ContactPhoneCountryCode,
        @ActivationBuildingId,
        @ActivationEgonAddressNumberId,
        @ActivationCity,
        @ActivationAddress,
        @ActivationAddressNumber,
		@ActivationZipCode,
		@ActivationIstatCode,
		@ActivationProvinceCode,
        @ActivationAppointmentDate,
        @FiberServiceActivationAppointmentStatusId,
		@POP,
		0,
		0,
		NULL,
		@RouterTypeId,
		@SupportTypeId,
		@ActivationBillingTypeId,
		@FiberServiceActivationTypeId,
		@PriceListCode,
        @AreaCode,
		@FiberServiceConnectionTypeId,
		@FiberServiceConnectionTypeVariantId,
		@EstimatedDownloadSpeed,
		@EstimatedUploadSpeed,
        @StandardBillingRateId
    )

END
