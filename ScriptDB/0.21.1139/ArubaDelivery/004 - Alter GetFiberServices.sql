USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'GetFiberServices')
    DROP PROCEDURE [dbo].[GetFiberServices]
GO

CREATE PROCEDURE [dbo].[GetFiberServices]
(
	@OFResourceId VARCHAR(50) = NULL,
	@OFServiceId VARCHAR(50) = NULL,
	@Login VARCHAR(50) = NULL,
	@ContactLastName NVARCHAR(150) = NULL,
	@OrderCodeOLO VARCHAR(18) = NULL,
	@ServiceCustomerDocumentId INT = NULL,
	@ConnectivityStatusIds VARCHAR(MAX) = NULL,
	@InternalStatusIds VARCHAR(MAX) = NULL,
	@ActivationTypeIds VARCHAR(MAX) = NULL,
	@ServiceIds VARCHAR(MAX) = NULL,
	@Pop VARCHAR(100) = NULL,
	@Svlan VARCHAR(MAX) = NULL,
	@ProviderCode VARCHAR(MAX) = NULL,
	@ConnectionTypeCode VARCHAR(MAX) = NULL,
	@ActivationDateFrom DATETIME = NULL,
	@ActivationDateTo DATETIME = NULL,
	@ActivationRequestDateFrom DATETIME = NULL,
	@ActivationRequestDateTo DATETIME = NULL,
	@DACDateFrom DATETIME = NULL,
	@DACDateTo DATETIME = NULL,
	@IPV4Static BIT = NULL,
	@HasVoiceService BIT = NULL,
	@VoiceStatus INT = NULL,
	@VoiceClientId VARCHAR(MAX) = NULL,
	@VoiceNumberPortability VARCHAR(MAX) = NULL,
	@VoicePhoneNumber VARCHAR(MAX) = NULL
)
AS
BEGIN

	DECLARE @ConnectivityStatuses TABLE
	(
		StatusId INT
	)
	INSERT INTO @ConnectivityStatuses (StatusId) (SELECT * FROM [dbo].[fn_SplitString](@ConnectivityStatusIds, ','))

	DECLARE @InternalStatuses TABLE
	(
		StatusId INT
	)
	INSERT INTO @InternalStatuses (StatusId) (SELECT * FROM [dbo].[fn_SplitString](@InternalStatusIds, ','))

	DECLARE @ActivationTypes TABLE
	(
		TypeId INT
	)
	INSERT INTO @ActivationTypes (TypeId) (SELECT * FROM [dbo].[fn_SplitString](@ActivationTypeIds, ','))

	DECLARE @VoiceAdditionalServiceId INT;
	SELECT @VoiceAdditionalServiceId = FiberServiceAdditionalServiceTypeId
		FROM FiberServiceAdditionalServiceTypes
		WHERE ProductCode = 'FIBER_ADDON_VOICE';

	SELECT DISTINCT
		FS.ServiceId,
		FS.ContactFirstName,
		FS.ContactLastName,
		S.[Login],
		FS.FiberServiceType AS FiberServiceTypeId,
		FS.ConnectivityServiceStatusId,
		S.ServiceStatusID AS InternalStatusId,
		S.ActivatedOnUtc,
		FSRouter.Code AS RouterTypeCode,
		FS.AreaCode,
		FS.FiberServiceActivationTypeId AS ActivationTypeId,
		FS.CosCode,
		FS.StaticIpv4AdditionalServiceId,
		FS.StaticIpv6AdditionalServiceId,
		FS.ActivationRequestedOnUtc,
		FS.ActivationAppointmentDate,
		FSVoiceStatus.Name AS VoiceStatus,
		FS.VoiceAdditionalServiceId,
        FSCT.FiberServiceConnectionTypeId AS ConnectionTypeId,
		FSCT.Code AS ConnectionTypeCode,
        FSProvider.FiberServiceProviderId AS ProviderId,
		FSProvider.Code AS ProviderCode,
		S.DeactivatedOnUtc,
		FSVoice.FiberServiceVoiceActivationTypeId,
        FSProfile.RadiusProfile
	FROM FiberServices FS
	JOIN [Services] S ON S.ServiceID = FS.ServiceId
	JOIN FiberServiceConnectionTypes FSCT ON FSCT.FiberServiceConnectionTypeId = FS.FiberServiceConnectionTypeId
	JOIN FiberServiceProviders FSProvider ON FSProvider.FiberServiceProviderId = FSCT.FiberServiceProviderId
    LEFT JOIN FiberServiceProfiles FSProfile ON FSProfile.FiberServiceProfileId = FS.ProfileId
	LEFT JOIN FiberServiceWorkOrders FSWO ON FSWO.FiberServiceId = FS.ServiceId
	LEFT JOIN FiberServiceRouterTypes FSRouter ON FSRouter.FiberServiceRouterTypeId = FS.RouterTypeId
	LEFT JOIN FiberServiceAdditionalServices FSAdditionalVoice ON FSAdditionalVoice.FiberServiceId = FS.ServiceId AND FSAdditionalVoice.AdditionalServiceTypeId = @VoiceAdditionalServiceId
	LEFT JOIN FiberServiceVoices FSVoice ON FSVoice.FiberServiceAdditionalServiceId = FSAdditionalVoice.FiberServiceAdditionalServiceId
	LEFT JOIN ServiceStatuses FSVoiceStatus ON FSVoiceStatus.ServiceStatusID = FSAdditionalVoice.ServiceStatusId
	WHERE
		(@OFResourceId IS NULL OR FS.OFResourceId = @OFResourceId)
		AND (@OFServiceId IS NULL OR FS.OFServiceId = @OFServiceId)
		AND (@Login IS NULL OR S.[Login] = @Login)
		AND (@ContactLastName IS NULL OR FS.ContactLastName LIKE '%' + @ContactLastName + '%')
		AND (@OrderCodeOLO IS NULL OR FSWO.OrderCodeOLO = @OrderCodeOLO)
		AND (@ServiceCustomerDocumentId IS NULL OR FS.ServiceCustomerDocumentId = @ServiceCustomerDocumentId)
		AND (@ConnectivityStatusIds IS NULL OR FS.ConnectivityServiceStatusId IN (SELECT StatusId FROM @ConnectivityStatuses))
		AND (@InternalStatusIds IS NULL OR S.ServiceStatusID IN (SELECT StatusId FROM @InternalStatuses))
		AND (@ActivationTypeIds IS NULL OR FS.FiberServiceActivationTypeId IN (SELECT TypeId FROM @ActivationTypes))
		AND (@ServiceIds IS NULL OR FS.ServiceId IN (SELECT CAST(Item AS INT) FROM dbo.fn_SplitString(@ServiceIds, ',')))
		AND (@Pop IS NULL OR FS.Pop = @Pop)
		AND (@Svlan IS NULL OR FS.Svlan = @Svlan)
		AND (@ConnectionTypeCode IS NULL OR FSCT.Code = @ConnectionTypeCode)
		AND (@ProviderCode IS NULL OR FSProvider.Code = @ProviderCode)
		AND (@IPV4Static IS NULL OR ((FS.StaticIpv4AdditionalServiceId IS NOT NULL AND @IPV4Static = 1) OR (FS.StaticIpv4AdditionalServiceId IS NULL AND @IPV4Static = 0)))
		AND (@ActivationDateFrom IS NULL OR (S.ActivatedOnUtc IS NOT NULL AND S.ActivatedOnUtc >= @ActivationDateFrom))
		AND (@ActivationDateTo IS NULL OR (S.ActivatedOnUtc IS NOT NULL AND S.ActivatedOnUtc <= @ActivationDateTo))
		AND (@ActivationRequestDateFrom IS NULL OR (FS.ActivationRequestedOnUtc IS NOT NULL AND FS.ActivationRequestedOnUtc <= @ActivationRequestDateFrom)) 
		AND (@ActivationRequestDateTo IS NULL OR (FS.ActivationRequestedOnUtc IS NOT NULL AND FS.ActivationRequestedOnUtc <= @ActivationRequestDateTo)) 
		AND (@DACDateFrom IS NULL OR (FS.ActivationAppointmentDate IS NOT NULL AND FS.ActivationAppointmentDate >= @DACDateFrom)) 
		AND (@DACDateTo IS NULL OR (FS.ActivationAppointmentDate IS NOT NULL AND FS.ActivationAppointmentDate <= @DACDateTo))  
		AND (@HasVoiceService IS NULL OR ((@HasVoiceService = 1 AND FSVoice.FiberServiceAdditionalServiceId IS NOT NULL) OR (@HasVoiceService = 0 AND FSVoice.FiberServiceAdditionalServiceId IS NULL)))
		AND (@VoiceStatus IS NULL OR (FSVoiceStatus.ServiceStatusID IS NOT NULL AND FSVoiceStatus.ServiceStatusID = @VoiceStatus))
		AND (@VoiceClientId IS NULL OR (FSVoice.MessageNetUserId IS NOT NULL AND FSVoice.MessageNetUserId = @VoiceClientId))
		AND (@VoiceNumberPortability IS NULL OR (FSVoice.MigrationCode IS NOT NULL AND FSVoice.MigrationCode = @VoiceNumberPortability))
		AND (@VoicePhoneNumber IS NULL OR (FSVoice.PhoneNumber IS NOT NULL AND FSVoice.PhoneNumber = @VoicePhoneNumber))

END