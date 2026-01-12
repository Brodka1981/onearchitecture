USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'GetFiberServiceInActivation')
    DROP PROCEDURE [dbo].[GetFiberServiceInActivation]
GO

CREATE PROCEDURE [dbo].[GetFiberServiceInActivation]
(
    @ConnectivityStatusIds VARCHAR(MAX) = NULL,
    @InternalStatusIds VARCHAR(MAX) = NULL,
    @IsActivationAppointmentDateConfirmed BIT = NULL,
    @AreaCode VARCHAR(MAX) = NULL,
    @ProviderCode VARCHAR(MAX) = NULL,
    @ActivationTypeIds VARCHAR(MAX) = NULL,
    @ActivationRequestDateFrom DATETIME = NULL,
    @ActivationRequestDateTo DATETIME = NULL,
    @DACDateFrom DATETIME = NULL,
    @DACDateTo DATETIME = NULL,
    @OrderCustomerTypeId INT = NULL,
    @SortBy VARCHAR(50) = NULL,
    @SortMode VARCHAR(4) = NULL,
    @CurrentPage INT = NULL,
    @PageSize INT = NULL,
    @TotalRecord INT = NULL OUTPUT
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

DECLARE @InputActivationTypes TABLE
    (
        TypeId INT
    )
INSERT INTO @InputActivationTypes (TypeId) (SELECT * FROM [dbo].[fn_SplitString](@ActivationTypeIds, ','))

DECLARE @ProviderId INT = (SELECT FiberServiceProviderId FROM FiberServiceProviders WHERE Code = @ProviderCode)

DECLARE @ActivationOperations TABLE
(
   FiberServiceId INT,
   ActivationSuspendedOperationId INT,
   ActivationFailedOperationId INT
)
INSERT INTO @ActivationOperations (FiberServiceId, ActivationSuspendedOperationId, ActivationFailedOperationId) (
    SELECT 
        FS.ServiceId,
        (
            SELECT TOP 1 FSO.FiberServiceOperationId
            FROM FiberServiceOperations FSO 
            JOIN FiberServiceEventTypes FSET ON FSET.FiberServiceEventTypeId = FSO.FiberServiceEventTypeId
            WHERE FSO.FiberServiceWorkOrderId = FS.ActivationWorkOrderId AND FSET.[Name] = 'ActivationSuspended' AND FSO.ProcessingSuccess = 1
            ORDER BY FSO.RequestDateUtc DESC
        ),
        (
            SELECT TOP 1 FSO.FiberServiceOperationId
            FROM FiberServiceOperations FSO 
            JOIN FiberServiceEventTypes FSET ON FSET.FiberServiceEventTypeId = FSO.FiberServiceEventTypeId
            WHERE FSO.FiberServiceWorkOrderId = FS.ActivationWorkOrderId AND FSET.[Name] = 'LineActivationFailed'
            ORDER BY FSO.RequestDateUtc DESC
        )
    FROM
        FiberServices FS
        JOIN Services S ON S.ServiceId = FS.ServiceId
        JOIN FiberServiceConnectionTypes FSCT ON FSCT.FiberServiceConnectionTypeId = FS.FiberServiceConnectionTypeId
    WHERE 
        FS.ActivationWorkOrderId IS NOT NULL
        AND (@ConnectivityStatusIds IS NULL OR FS.ConnectivityServiceStatusId IN (SELECT StatusId FROM @ConnectivityStatuses))
        AND (@InternalStatusIds IS NULL OR S.ServiceStatusID IN (SELECT StatusId FROM @InternalStatuses)))

    SELECT
        @TotalRecord = COUNT(1)
    FROM 
        (SELECT FS.ServiceId
         FROM FiberServices FS 
            JOIN Services S ON S.ServiceID = FS.ServiceId
            JOIN FiberServiceConnectionTypes FSCT ON FSCT.FiberServiceConnectionTypeId = FS.FiberServiceConnectionTypeId
            JOIN FiberServiceProviders FSProvider ON FSProvider.FiberServiceProviderId = FSCT.FiberServiceProviderId
            JOIN FiberServiceActivationAppointmentStatuses FSDacStatuses ON FSDacStatuses.FiberServiceActivationAppointmentStatusId = FS.FiberServiceActivationAppointmentStatusId
        WHERE
            (@ConnectivityStatusIds IS NULL OR FS.ConnectivityServiceStatusId IN (SELECT StatusId FROM @ConnectivityStatuses))
            AND (@InternalStatusIds IS NULL OR S.ServiceStatusID IN (SELECT StatusId FROM @InternalStatuses))	
            AND (@IsActivationAppointmentDateConfirmed IS NULL OR FSDacStatuses.IsConfirmed = @IsActivationAppointmentDateConfirmed)
            AND (@AreaCode IS NULL OR FS.AreaCode = @AreaCode)
            AND (@ActivationTypeIds IS NULL OR FS.FiberServiceActivationTypeId IN (SELECT TypeId FROM @InputActivationTypes))
            AND (@ActivationRequestDateFrom IS NULL OR FS.ActivationRequestedOnUtc >= @ActivationRequestDateFrom)
            AND (@ActivationRequestDateTo IS NULL OR FS.ActivationRequestedOnUtc <= @ActivationRequestDateTo)
            AND (@DACDateFrom IS NULL OR FS.ActivationAppointmentDate >= @DACDateFrom)
            AND (@DACDateTo IS NULL OR FS.ActivationAppointmentDate <= @DACDateTo)
            AND (@OrderCustomerTypeId IS NULL OR FS.FiberServiceOrderCustomerTypeId = @OrderCustomerTypeId)
            AND (@ProviderCode IS NULL OR FSCT.FiberServiceProviderId = @ProviderId)
        ) AS T

    SELECT 
        T.ServiceId,
        T.ContactLastName,
        T.ConnectivityServiceStatusId,
        T.ActivationAppointmentDate,
        T.IsActivationAppointmentDateConfirmed,
        T.RouterTypeId,
        T.FiberServiceTypeId,
        T.AreaCode,
        T.OrderID,
        T.ActivationRequestDate,
        T.ActivationSuspendedDate,
        T.ActivationSuspendedRequestPayload,
        T.ActivationSuspendedRequestReasonCode,
        T.ActivationSuspendedRequestReasonMessage,
        T.CreatedOnUtc,
        T.ConnectionTypeId,
        T.ProviderId,
        T.Login,
        T.FiberServiceActivationTypeId,
        T.ActivationWaitDays,
        T.InternalStatusId
    FROM
        (SELECT 
            FS.ServiceId, 	
            FS.ContactLastName,
            FS.ConnectivityServiceStatusId,
            FS.ActivationAppointmentDate,
            FSDacStatuses.IsConfirmed AS IsActivationAppointmentDateConfirmed,
            FS.RouterTypeId,
            FS.FiberServiceType AS FiberServiceTypeId,
            FS.AreaCode,
            S.OrderID,
            FS.ActivationRequestedOnUtc AS ActivationRequestDate,
            FSOAS.RequestNotificationDateUtc AS ActivationSuspendedDate,
            FSOAS.RequestPayload AS ActivationSuspendedRequestPayload,
            CASE
                WHEN FS.ConnectivityServiceStatusId = 4 THEN FSOAF.RequestReasonCode 
                ELSE FSOAS.RequestReasonCode
            END AS ActivationSuspendedRequestReasonCode,
            CASE
                WHEN FS.ConnectivityServiceStatusId = 4 THEN FSOAF.RequestReasonMessage 
                ELSE FSOAS.RequestReasonMessage
            END AS ActivationSuspendedRequestReasonMessage,
            S.CreatedOnUtc,
            FSCT.FiberServiceConnectionTypeId AS ConnectionTypeId,
            FSProvider.FiberServiceProviderId AS ProviderId,
           S.[Login],
           FS.FiberServiceActivationTypeId,
           S.ServiceStatusID AS InternalStatusId,
           DATEDIFF(DAY, FS.ActivationRequestedOnUtc, GETDATE()) AS ActivationWaitDays,
            ROW_NUMBER() OVER
            (
                ORDER BY
                    CASE WHEN @SortBy IS NULL OR @SortBy = '' THEN FS.ActivationRequestedOnUtc END ASC,
                    CASE WHEN @SortBy = 'OrderId' AND @SortMode ='ASC' THEN S.OrderID END ASC,
                    CASE WHEN @SortBy = 'OrderId' AND @SortMode = 'DESC' THEN S.OrderID END DESC,
                    CASE WHEN @SortBy = 'OrderDate' AND @SortMode ='ASC' THEN S.CreatedOnUtc END ASC,
                    CASE WHEN @SortBy = 'OrderDate' AND @SortMode = 'DESC' THEN S.CreatedOnUtc END DESC,
                    CASE WHEN @SortBy = 'ActivationWaitDays' AND @SortMode ='ASC' THEN DATEDIFF(DAY, FS.ActivationRequestedOnUtc, GETDATE()) END ASC,
                    CASE WHEN @SortBy = 'ActivationWaitDays' AND @SortMode = 'DESC' THEN DATEDIFF(DAY, FS.ActivationRequestedOnUtc, GETDATE()) END DESC,
                    CASE WHEN @SortBy = 'ActivationRequestDate' AND @SortMode ='ASC' THEN FS.ActivationRequestedOnUtc END ASC,
                    CASE WHEN @SortBy = 'ActivationRequestDate' AND @SortMode = 'DESC' THEN FS.ActivationRequestedOnUtc END DESC,
                    CASE WHEN @SortBy = 'ActivationSuspendedDate' AND @SortMode = 'ASC' THEN FSOAS.RequestNotificationDateUtc END ASC,
                    CASE WHEN @SortBy = 'ActivationSuspendedDate' AND @SortMode = 'DESC' THEN FSOAS.RequestNotificationDateUtc END DESC,
                    CASE WHEN @SortBy = 'ActivationAppointmentDate' AND @SortMode = 'ASC' THEN FS.ActivationAppointmentDate END ASC,
                    CASE WHEN @SortBy = 'ActivationAppointmentDate' AND @SortMode = 'DESC' THEN FS.ActivationAppointmentDate END DESC
            ) AS RowNum
        FROM FiberServices FS 
            JOIN Services S ON S.ServiceID = FS.ServiceId
            JOIN FiberServiceConnectionTypes FSCT ON FSCT.FiberServiceConnectionTypeId = FS.FiberServiceConnectionTypeId
            JOIN FiberServiceProviders FSProvider ON FSProvider.FiberServiceProviderId = FSCT.FiberServiceProviderId
            JOIN FiberServiceActivationAppointmentStatuses FSDacStatuses ON FSDacStatuses.FiberServiceActivationAppointmentStatusId = FS.FiberServiceActivationAppointmentStatusId
            LEFT JOIN @ActivationOperations AO ON AO.FiberServiceId = FS.ServiceId
            LEFT JOIN FiberServiceOperations FSOAS ON FSOAS.FiberServiceOperationId = AO.ActivationSuspendedOperationId
            LEFT JOIN FiberServiceOperations FSOAF ON FSOAF.FiberServiceOperationId = AO.ActivationFailedOperationId
        WHERE
            (@ConnectivityStatusIds IS NULL OR FS.ConnectivityServiceStatusId IN (SELECT StatusId FROM @ConnectivityStatuses))
            AND (@InternalStatusIds IS NULL OR S.ServiceStatusID IN (SELECT StatusId FROM @InternalStatuses))	
            AND (@IsActivationAppointmentDateConfirmed IS NULL OR FSDacStatuses.IsConfirmed = @IsActivationAppointmentDateConfirmed)
            AND (@AreaCode IS NULL OR FS.AreaCode = @AreaCode)
            AND (@ActivationTypeIds IS NULL OR FS.FiberServiceActivationTypeId IN (SELECT TypeId FROM @InputActivationTypes))
            AND (@ActivationRequestDateFrom IS NULL OR FS.ActivationRequestedOnUtc >= @ActivationRequestDateFrom)
            AND (@ActivationRequestDateTo IS NULL OR FS.ActivationRequestedOnUtc <= @ActivationRequestDateTo)
            AND (@DACDateFrom IS NULL OR FS.ActivationAppointmentDate >= @DACDateFrom)
            AND (@DACDateTo IS NULL OR FS.ActivationAppointmentDate <= @DACDateTo)
            AND (@OrderCustomerTypeId IS NULL OR FS.FiberServiceOrderCustomerTypeId = @OrderCustomerTypeId)
            AND (@ProviderCode IS NULL OR FSCT.FiberServiceProviderId = @ProviderId)
        ) AS T
    WHERE
        (@CurrentPage IS NULL OR (RowNum >= ((@CurrentPage - 1) * @PageSize) + 1))
        AND (@CurrentPage IS NULL OR (RowNum <= ((@CurrentPage) * @PageSize)))
    ORDER BY
        T.RowNum ASC

END