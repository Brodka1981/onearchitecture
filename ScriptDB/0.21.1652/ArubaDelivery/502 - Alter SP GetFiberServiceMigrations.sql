USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'GetFiberServiceMigrations')
    DROP PROCEDURE [dbo].[GetFiberServiceMigrations]
GO

CREATE PROCEDURE [dbo].[GetFiberServiceMigrations]
(
    @MigrationTypeId INT = NULL,
    @OrderId INT = NULL,
    @ResourceId VARCHAR(12) = NULL,
    @StatusId INT = NULL,
    @RequestOrderCode VARCHAR(18) = NULL,
    @ServiceId INT = NULL,
    @WorkOrderId INT = NULL,
    @RequestedOnUtcFrom DATETIME = NULL,
    @RequestedOnUtcTo DATETIME = NULL,
    @ConnectivityStatusId INT = NULL,
    @InternalStatusId INT = NULL,
    @ExcludeCompleted BIT = 0,
    @OrderCustomerTypeId INT = NULL,
    @SortBy VARCHAR(50) = NULL,
    @SortMode VARCHAR(4) = NULL,
    @CurrentPage INT = NULL,
    @PageSize INT = NULL,
    @TotalRecord INT = NULL OUTPUT
)
AS
BEGIN

    IF 1 = 2
    BEGIN
        SELECT
            CAST(NULL AS INT) AS MigrationId,
            CAST(NULL AS INT) AS MigrationTypeId,
            CAST(NULL AS DATETIME) AS CreatedOnUtc,
            CAST(NULL AS DATETIME) AS ModifiedOnUtc,
            CAST(NULL AS INT) AS ServiceId,
            CAST(NULL AS INT) AS OrderId,
            CAST(NULL AS VARCHAR(3)) AS CowCode,
            CAST(NULL AS VARCHAR(12)) AS CorCode,
            CAST(NULL AS VARCHAR(3)) AS CosCode,
            CAST(NULL AS CHAR(1)) AS MigrationCodeChecksum,
            CAST(NULL AS VARCHAR(255)) AS DirectoryNumbers,
            CAST(NULL AS VARCHAR(18)) AS RequestOrderCode,
            CAST(NULL AS VARCHAR(255)) AS SessionCode,
            CAST(NULL AS VARCHAR(3)) AS OppositeOperatorCode,
            CAST(NULL AS NVARCHAR(255)) AS OppositeOperatorName,
            CAST(NULL AS DATETIME) AS RequestedOnUtc,
            CAST(NULL AS DATETIME) AS VerificationDeadlineOnUtc,
            CAST(NULL AS VARCHAR(50)) AS StateReasonCode,
            CAST(NULL AS NVARCHAR(255)) AS StateReasonMessage,
            CAST(NULL AS INT) AS WorkOrderId,
            CAST(NULL AS INT) AS WorkOrderStatusId,
            CAST(NULL AS INT) AS RetriedMigrationId,
            CAST(NULL AS DATETIME) AS MigrationAppointmentDate,
            CAST(NULL AS INT) AS VoiceServiceActivationTypeId,
            CAST(NULL AS INT) AS VoiceServiceProvisioningStatusId,
            CAST(NULL AS INT) AS VoiceServiceStatusId,
            CAST(NULL AS INT) AS ConnectivityServiceStatusId,
            CAST(NULL AS INT) AS InternalServiceStatusId,
            CAST(NULL AS INT) AS ActivationWorkOrderStatusId,
            CAST(NULL AS INT) AS OrderCustomerTypeId
    END

    SELECT
        @TotalRecord = COUNT(1)
    FROM
        (SELECT
            FSM.FiberServiceMigrationId
        FROM FiberServiceMigrations FSM
        JOIN FiberServiceMigrationTypes FSMT ON FSMT.FiberServiceMigrationTypeId = FSM.FiberServiceMigrationTypeId
        LEFT JOIN FiberServiceWorkOrders FSWO ON FSWO.FiberServiceWorkOrderId = FSM.FiberServiceWorkOrderId
        LEFT JOIN FiberServices FS ON FS.ServiceId = FSM.FiberServiceId
        LEFT JOIN Services S ON S.ServiceID = FS.ServiceId
        WHERE
            (@MigrationTypeId IS NULL OR FSM.FiberServiceMigrationTypeId = @MigrationTypeId)
            AND (@OrderId IS NULL OR FSM.OrderId = @OrderId)
            AND (@ResourceId IS NULL OR FSM.CorCode = @ResourceId)
            AND (@StatusId IS NULL OR @StatusId = -1 AND FSWO.FiberServiceWorkOrderStatusId IS NULL OR FSWO.FiberServiceWorkOrderStatusId = @StatusId)
            AND (@RequestOrderCode IS NULL OR FSM.RequestOrderCode = @RequestOrderCode)
            AND (@ServiceId IS NULL OR FSM.FiberServiceId = @ServiceId)
            AND (@WorkOrderId IS NULL OR FSM.FiberServiceWorkOrderId = @WorkOrderId)
            AND (@RequestedOnUtcFrom IS NULL OR FSM.RequestedOnUtc >= CAST(CAST(@RequestedOnUtcFrom AS DATE) AS DATETIME))
            AND (@RequestedOnUtcTo IS NULL OR FSM.RequestedOnUtc < DATEADD(d, 1, CAST(CAST(@RequestedOnUtcTo AS DATE) AS DATETIME)))
            AND (@ConnectivityStatusId IS NULL OR FS.ConnectivityServiceStatusId = @ConnectivityStatusId)
            AND (@InternalStatusId IS NULL OR S.ServiceStatusID = @InternalStatusId)
            AND (@ExcludeCompleted = 0 OR FSMT.[Name] = 'IncomingOlo2oloPhase' AND S.ActivatedOnUtc IS NULL OR FSMT.[Name] IN ('OutgoingOlo2oloPhase', 'OutgoingOpenFiberPhase'))
            AND (@OrderCustomerTypeId IS NULL OR FS.FiberServiceOrderCustomerTypeId = @OrderCustomerTypeId)
        ) AS T

    SELECT
        T.MigrationId,
        T.MigrationTypeId,
        T.CreatedOnUtc,
        T.ModifiedOnUtc,
        T.ServiceId,
        T.OrderId,
        T.CowCode,
        T.CorCode,
        T.CosCode,
        T.MigrationCodeChecksum,
        T.DirectoryNumbers,
        T.RequestOrderCode,
        T.SessionCode,
        T.OppositeOperatorCode,
        T.OppositeOperatorName,
        T.RequestedOnUtc,
        T.VerificationDeadlineOnUtc,
        T.StateReasonCode,
        T.StateReasonMessage,
        T.WorkOrderId,
        T.WorkOrderStatusId,
        T.RetriedMigrationId,
        T.MigrationAppointmentDate,
        T.VoiceServiceActivationTypeId,
        T.VoiceServiceProvisioningStatusId,
        T.VoiceServiceStatusId,
        T.ConnectivityServiceStatusId,
        T.InternalServiceStatusId,
        T.ActivationWorkOrderStatusId,
        T.OrderCustomerTypeId
    FROM
        (SELECT
            FSM.FiberServiceMigrationId AS MigrationId,
            FSM.FiberServiceMigrationTypeId AS MigrationTypeId,
            FSM.CreatedOnUtc,
            FSM.ModifiedOnUtc,
            FSM.FiberServiceId AS ServiceId,
            FSM.OrderId,
            FSM.CowCode,
            FSM.CorCode,
            FSM.CosCode,
            FSM.MigrationCodeChecksum,
            FSM.DirectoryNumbers,
            FSM.RequestOrderCode,
            FSM.SessionCode,
            FSM.OppositeOperatorCode,
            FSM.OppositeOperatorName,
            FSM.RequestedOnUtc,
            FSM.VerificationDeadlineOnUtc,
            FSM.StateReasonCode,
            FSM.StateReasonMessage,
            FSM.FiberServiceWorkOrderId AS WorkOrderId,
            FSWO.FiberServiceWorkOrderStatusId AS WorkOrderStatusId,
            FSM.RetriedMigrationId,
            FSM.MigrationAppointmentDate,
            FSV.FiberServiceVoiceActivationTypeId AS VoiceServiceActivationTypeId,
            FSV.FiberServiceVoiceProvisioningStatusId AS VoiceServiceProvisioningStatusId,
            FSVAS.ServiceStatusId AS VoiceServiceStatusId,
            FS.ConnectivityServiceStatusId,
            S.ServiceStatusID AS InternalServiceStatusId,
            FSWO_Activation.FiberServiceWorkOrderStatusId AS ActivationWorkOrderStatusId,
            FS.FiberServiceOrderCustomerTypeId AS OrderCustomerTypeId,
            ROW_NUMBER() OVER
            (
                ORDER BY
                    CASE WHEN @SortBy IS NULL OR @SortBy = '' THEN FiberServiceMigrationId END ASC,
                    CASE WHEN @SortBy = 'FiberServiceMigrationId' AND @SortMode ='ASC' THEN FiberServiceMigrationId END ASC,
                    CASE WHEN @SortBy = 'FiberServiceMigrationId' AND @SortMode = 'DESC' THEN FiberServiceMigrationId END DESC,
                    CASE WHEN @SortBy = 'CorCode' AND @SortMode = 'ASC' THEN CorCode END ASC,
                    CASE WHEN @SortBy = 'CorCode' AND @SortMode = 'DESC' THEN CorCode END DESC,
                    CASE WHEN @SortBy = 'RequestedOnUtc' AND @SortMode = 'ASC' THEN RequestedOnUtc END ASC,
                    CASE WHEN @SortBy = 'RequestedOnUtc' AND @SortMode = 'DESC' THEN RequestedOnUtc END DESC,
                    CASE WHEN @SortBy = 'VerificationDeadlineOnUtc' AND @SortMode = 'ASC' THEN VerificationDeadlineOnUtc END ASC,
                    CASE WHEN @SortBy = 'VerificationDeadlineOnUtc' AND @SortMode = 'DESC' THEN VerificationDeadlineOnUtc END DESC,
                    CASE WHEN @SortBy = 'MigrationAppointmentDate' AND @SortMode = 'ASC' THEN MigrationAppointmentDate END ASC,
                    CASE WHEN @SortBy = 'MigrationAppointmentDate' AND @SortMode = 'DESC' THEN MigrationAppointmentDate END DESC
            ) AS RowNum
        FROM FiberServiceMigrations FSM
        JOIN FiberServiceMigrationTypes FSMT ON FSMT.FiberServiceMigrationTypeId = FSM.FiberServiceMigrationTypeId
        LEFT JOIN FiberServiceWorkOrders FSWO ON FSWO.FiberServiceWorkOrderId = FSM.FiberServiceWorkOrderId
        LEFT JOIN FiberServices FS ON FS.ServiceId = FSM.FiberServiceId
        LEFT JOIN Services S ON S.ServiceID = FS.ServiceId
        LEFT JOIN FiberServiceVoices FSV ON FSV.FiberServiceAdditionalServiceId = FS.VoiceAdditionalServiceId
        LEFT JOIN FiberServiceAdditionalServices FSVAS ON FSVAS.FiberServiceAdditionalServiceId = FSV.FiberServiceAdditionalServiceId
        LEFT JOIN FiberServiceWorkOrders FSWO_Activation ON FSWO_Activation.FiberServiceWorkOrderId = FS.ActivationWorkOrderId
        WHERE
            (@MigrationTypeId IS NULL OR FSM.FiberServiceMigrationTypeId = @MigrationTypeId)
            AND (@OrderId IS NULL OR FSM.OrderId = @OrderId)
            AND (@ResourceId IS NULL OR FSM.CorCode = @ResourceId)
            AND (@StatusId IS NULL OR @StatusId = -1 AND FSWO.FiberServiceWorkOrderStatusId IS NULL OR FSWO.FiberServiceWorkOrderStatusId = @StatusId)
            AND (@RequestOrderCode IS NULL OR FSM.RequestOrderCode = @RequestOrderCode)
            AND (@ServiceId IS NULL OR FSM.FiberServiceId = @ServiceId)
            AND (@WorkOrderId IS NULL OR FSM.FiberServiceWorkOrderId = @WorkOrderId)
            AND (@RequestedOnUtcFrom IS NULL OR FSM.RequestedOnUtc >= CAST(CAST(@RequestedOnUtcFrom AS DATE) AS DATETIME))
            AND (@RequestedOnUtcTo IS NULL OR FSM.RequestedOnUtc < DATEADD(d, 1, CAST(CAST(@RequestedOnUtcTo AS DATE) AS DATETIME)))
            AND (@ConnectivityStatusId IS NULL OR FS.ConnectivityServiceStatusId = @ConnectivityStatusId)
            AND (@InternalStatusId IS NULL OR S.ServiceStatusID = @InternalStatusId)
            AND (@ExcludeCompleted = 0 OR FSMT.[Name] = 'IncomingOlo2oloPhase' AND S.ActivatedOnUtc IS NULL OR FSMT.[Name] IN ('OutgoingOlo2oloPhase', 'OutgoingOpenFiberPhase'))
            AND (@OrderCustomerTypeId IS NULL OR FS.FiberServiceOrderCustomerTypeId = @OrderCustomerTypeId)
        ) AS T
    WHERE
        (@CurrentPage IS NULL OR (RowNum >= ((@CurrentPage - 1) * @PageSize) + 1))
        AND (@CurrentPage IS NULL OR (RowNum <= ((@CurrentPage) * @PageSize)))
    ORDER BY
        T.RowNum ASC

END