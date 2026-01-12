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
	@ServiceIds VARCHAR(MAX) = NULL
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

	SELECT DISTINCT
		FS.ServiceId,
		FS.ContactFirstName,
		FS.ContactLastName,
		S.[Login],
		FS.ConnectivityServiceStatusId,
		S.ServiceStatusID AS InternalStatusId,
		S.ActivatedOnUtc,
		FSRouter.Code AS RouterTypeCode,
        FSProfile.AreaCode,
		FS.FiberServiceActivationTypeId AS ActivationTypeId,
		FS.CosCode
	FROM FiberServices FS
	JOIN [Services] S ON S.ServiceID = FS.ServiceId
	LEFT JOIN FiberServiceWorkOrders FSWO ON FSWO.FiberServiceId = FS.ServiceId
	LEFT JOIN FiberServiceProfiles FSProfile ON FSProfile.FiberServiceProfileId = FS.ProfileId
	LEFT JOIN FiberServiceRouterTypes FSRouter ON FSRouter.FiberServiceRouterTypeId = FS.RouterTypeId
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
 
END