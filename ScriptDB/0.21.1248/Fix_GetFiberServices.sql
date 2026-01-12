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
    @VoiceStatusId INT = NULL,
    @VoiceClientId VARCHAR(MAX) = NULL,
    @VoiceNumberPortability VARCHAR(MAX) = NULL,
    @VoicePhoneNumber VARCHAR(MAX) = NULL,
    @OrderCustomerTypeId INT = NULL,
    @FiberServiceActivationProblemTypeId INT = NULL
)
AS
BEGIN

    DECLARE @InputConnectivityStatuses TABLE
    (
        StatusId INT
    )
    INSERT INTO @InputConnectivityStatuses (StatusId) (SELECT * FROM [dbo].[fn_SplitString](@ConnectivityStatusIds, ','))

    DECLARE @InputInternalStatuses TABLE
    (
        StatusId INT
    )
    INSERT INTO @InputInternalStatuses (StatusId) (SELECT * FROM [dbo].[fn_SplitString](@InternalStatusIds, ','))

    DECLARE @InputActivationTypes TABLE
    (
        TypeId INT
    )
    INSERT INTO @InputActivationTypes (TypeId) (SELECT * FROM [dbo].[fn_SplitString](@ActivationTypeIds, ','))

    DECLARE @InputServices TABLE
    (
        ServiceId INT
    )
    INSERT INTO @InputServices (ServiceId) (SELECT * FROM [dbo].[fn_SplitString](@ServiceIds, ','))

    DECLARE @WorkOrderServiceId INT = (SELECT FiberServiceId FROM FiberServiceWorkOrders WHERE OrderCodeOLO = @OrderCodeOLO)
    DECLARE @ProviderId INT = (SELECT FiberServiceProviderId FROM FiberServiceProviders WHERE Code = @ProviderCode)
    DECLARE @ConnectionTypeId INT = (SELECT FiberServiceConnectionTypeId FROM FiberServiceConnectionTypes WHERE Code = @ConnectionTypeCode)

    SELECT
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
        FS.ActivationRequestedOnUtc,
        FS.ActivationAppointmentDate,
        FSAdditionalVoice.ServiceStatusId AS VoiceStatusId,
        FS.FiberServiceConnectionTypeId AS ConnectionTypeId,
        FSCT.FiberServiceProviderId AS ProviderId,
        S.DeactivatedOnUtc,
        FSVoice.FiberServiceVoiceActivationTypeId,
        FSProfile.RadiusProfile AS RadiusProfileCode,
        FSProfile.MaxDownloadMbps,
        FSProfile.MaxUploadMbps,
        FS.MiseVoucherCode,
        FS.MiseVoucherRequestDate,
        FS.ActivationProvinceCode,
        FS.OFResourceId,
        FS.Pop,
        FS.Kit,
        FS.Svlan,
        FSWO_Activation.OrderCodeOLO AS ActivationWorkOrderCodeOLO,
        FS.FiberServiceOrderCustomerTypeId,
		FSProfile.RadiusProfile
    FROM FiberServices FS
    JOIN [Services] S ON S.ServiceID = FS.ServiceId
    JOIN FiberServiceConnectionTypes FSCT ON FSCT.FiberServiceConnectionTypeId = FS.FiberServiceConnectionTypeId
    LEFT JOIN FiberServiceProfiles FSProfile ON FSProfile.FiberServiceProfileId = FS.ProfileId
    LEFT JOIN FiberServiceRouterTypes FSRouter ON FSRouter.FiberServiceRouterTypeId = FS.RouterTypeId
    LEFT JOIN FiberServiceAdditionalServices FSAdditionalVoice ON FSAdditionalVoice.FiberServiceAdditionalServiceId = FS.VoiceAdditionalServiceId
    LEFT JOIN FiberServiceVoices FSVoice ON FSVoice.FiberServiceAdditionalServiceId = FSAdditionalVoice.FiberServiceAdditionalServiceId
    LEFT JOIN FiberServiceActivationProblem FSAP ON FSAP.FiberServiceId = FS.ServiceId AND FSAP.FiberServiceActivationProblemTypeId = @FiberServiceActivationProblemTypeId
    LEFT JOIN FiberServiceWorkOrders FSWO_Activation ON FSWO_Activation.FiberServiceWorkOrderId = FS.ActivationWorkOrderId
    WHERE
        (@OFResourceId IS NULL OR FS.OFResourceId = @OFResourceId)
        AND (@OFServiceId IS NULL OR FS.OFServiceId = @OFServiceId)
        AND (@Login IS NULL OR S.[Login] = @Login)
        AND (@ContactLastName IS NULL OR FS.ContactLastName LIKE '%' + @ContactLastName + '%')
        AND (@OrderCodeOLO IS NULL OR FS.ServiceId = @WorkOrderServiceId)
        AND (@ServiceCustomerDocumentId IS NULL OR FS.ServiceCustomerDocumentId = @ServiceCustomerDocumentId)
        AND (@ConnectivityStatusIds IS NULL OR FS.ConnectivityServiceStatusId IN (SELECT StatusId FROM @InputConnectivityStatuses))
        AND (@InternalStatusIds IS NULL OR S.ServiceStatusID IN (SELECT StatusId FROM @InputInternalStatuses))
        AND (@ActivationTypeIds IS NULL OR FS.FiberServiceActivationTypeId IN (SELECT TypeId FROM @InputActivationTypes))
        AND (@ServiceIds IS NULL OR FS.ServiceId IN (SELECT ServiceId FROM @InputServices))
        AND (@Pop IS NULL OR FS.Pop = @Pop)
        AND (@Svlan IS NULL OR FS.Svlan = @Svlan)
        AND (@ConnectionTypeCode IS NULL OR FS.FiberServiceConnectionTypeId = @ConnectionTypeId)
        AND (@ProviderCode IS NULL OR FSCT.FiberServiceProviderId = @ProviderId)
        AND (@IPV4Static IS NULL OR ((FS.StaticIpv4AdditionalServiceId IS NOT NULL AND @IPV4Static = 1) OR (FS.StaticIpv4AdditionalServiceId IS NULL AND @IPV4Static = 0)))
        AND (@ActivationDateFrom IS NULL OR S.ActivatedOnUtc >= @ActivationDateFrom)
        AND (@ActivationDateTo IS NULL OR S.ActivatedOnUtc <= @ActivationDateTo)
        AND (@ActivationRequestDateFrom IS NULL OR FS.ActivationRequestedOnUtc >= @ActivationRequestDateFrom)
        AND (@ActivationRequestDateTo IS NULL OR FS.ActivationRequestedOnUtc <= @ActivationRequestDateTo)
        AND (@DACDateFrom IS NULL OR FS.ActivationAppointmentDate >= @DACDateFrom)
        AND (@DACDateTo IS NULL OR FS.ActivationAppointmentDate <= @DACDateTo)
        AND (@HasVoiceService IS NULL OR ((@HasVoiceService = 1 AND FSVoice.FiberServiceAdditionalServiceId IS NOT NULL) OR (@HasVoiceService = 0 AND FSVoice.FiberServiceAdditionalServiceId IS NULL)))
        AND (@VoiceStatusId IS NULL OR FSAdditionalVoice.ServiceStatusID = @VoiceStatusId)
        AND (@VoiceClientId IS NULL OR FSVoice.MessageNetUserId = @VoiceClientId)
        AND (@VoiceNumberPortability IS NULL OR FSVoice.MigrationCode = @VoiceNumberPortability)
        AND (@VoicePhoneNumber IS NULL OR FSVoice.PhoneNumber = @VoicePhoneNumber)
        AND (@OrderCustomerTypeId IS NULL OR FS.FiberServiceOrderCustomerTypeId = @OrderCustomerTypeId)
        AND (@FiberServiceActivationProblemTypeId IS NULL OR FSAP.FiberServiceActivationProblemTypeId = @FiberServiceActivationProblemTypeId)

END