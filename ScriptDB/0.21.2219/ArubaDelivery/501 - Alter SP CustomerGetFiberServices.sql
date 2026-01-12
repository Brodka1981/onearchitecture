USE [ArubaDelivery]
GO


SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO


IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'CustomerGetFiberServices')
    DROP PROCEDURE [dbo].[CustomerGetFiberServices]
GO

CREATE PROCEDURE [dbo].[CustomerGetFiberServices]
    @LoginId INT,
    @ConnectivityStatusIds VARCHAR(MAX) = NULL
AS
BEGIN

    DECLARE @ConnectivityStatuses TABLE
    (
      StatusId INT
    )
    INSERT INTO @ConnectivityStatuses (StatusId) (SELECT * FROM [dbo].[fn_SplitString](@ConnectivityStatusIds, ','))

    SELECT
    S.ServiceID as ServiceId,
    S.LoginID as LoginId,
    FS.ConnectivityServiceStatusId as ServiceStatusId,
    S.ExpiresOnUtc,
    FS.FiberServiceType AS FiberServiceTypeId,
    FST.Code,
    FST.IsMise,
    FS.ActivationCity as City,
    FS.ActivationAddress as Address,
    FS.ActivationAddressNumber as AddressNumber,
    FS.ActivationZipCode as ZipCode,
    FS.ActivationProvinceCode as ProvinceCode,
    FS.ContactFirstName as FirstName,
    FS.ContactLastName as LastName,
    FS.ContactPhoneNumber as PhoneNumber,
    FS.ActivationAppointmentDate as ActivationAppointmentDate,
    FSDacStatuses.IsConfirmed AS IsActivationAppointmentDateConfirmed,
    FS.OFResourceId as IdentificationCode,
    FS.DeactivationRequestedOnUtc,
    FS.FiberServiceActivationAppointmentStatusId,
    FS.FiberServiceActivationTypeId,
    FSRouter.Code AS RouterTypeCode,
    FSRouter.OFDeviceType AS ProviderDeviceCode,
    SCD.ServiceCustomerDocumentMISEStatusId AS DocumentMISEStatus,
    SCD.ServiceCustomerDocumentStatusId AS DocumentStatus
    FROM FiberServices FS
        INNER JOIN FiberServiceTypes FST ON FS.FiberServiceType = FST.Id
        INNER JOIN Services S ON S.ServiceID = FS.ServiceId
        INNER JOIN FiberServiceActivationAppointmentStatuses FSDacStatuses ON FSDacStatuses.FiberServiceActivationAppointmentStatusId = FS.FiberServiceActivationAppointmentStatusId
        INNER JOIN FiberServiceConnectionTypes FSCT ON FSCT.FiberServiceConnectionTypeId = FS.FiberServiceConnectionTypeId
        LEFT JOIN FiberServiceRouterTypes FSRouter ON FSRouter.FiberServiceRouterTypeId = FS.RouterTypeId
        LEFT JOIN ServiceCustomerDocuments SCD ON SCD.ServiceCustomerDocumentId = FS.ServiceCustomerDocumentId
        WHERE  S.LoginID = @LoginId
            AND FSCT.Code != 'OF_PACPAL'
            AND (@ConnectivityStatusIds IS NULL OR FS.ConnectivityServiceStatusId IN (SELECT StatusId FROM @ConnectivityStatuses))
            AND (FS.ConnectivityServiceStatusId != 3 OR EXISTS
                (SELECT 1
                FROM FiberServiceWorkOrders FSWO
                WHERE FSWO.FiberServiceId = FS.ServiceId AND FiberServiceWorkOrderTypeId = 1))

END
