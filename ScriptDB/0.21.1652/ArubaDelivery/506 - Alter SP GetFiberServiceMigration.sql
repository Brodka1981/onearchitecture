USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'GetFiberServiceMigration')
    DROP PROCEDURE [dbo].[GetFiberServiceMigration]
GO

CREATE PROCEDURE [dbo].[GetFiberServiceMigration]
(
    @MigrationId INT
)
AS
BEGIN

    SELECT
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
        FS.ConnectivityServiceStatusId,
        S.ServiceStatusID AS InternalServiceStatusId,
        FSWO_Activation.FiberServiceWorkOrderStatusId AS ActivationWorkOrderStatusId,
        FS.FiberServiceOrderCustomerTypeId AS OrderCustomerTypeId
    FROM FiberServiceMigrations FSM
    LEFT JOIN FiberServiceWorkOrders FSWO ON FSWO.FiberServiceWorkOrderId = FSM.FiberServiceWorkOrderId
    LEFT JOIN FiberServices FS ON FS.ServiceId = FSM.FiberServiceId
    LEFT JOIN Services S ON S.ServiceID = FS.ServiceId
    LEFT JOIN FiberServiceVoices FSV ON FSV.FiberServiceAdditionalServiceId = FS.VoiceAdditionalServiceId
    LEFT JOIN FiberServiceWorkOrders FSWO_Activation ON FSWO_Activation.FiberServiceWorkOrderId = FS.ActivationWorkOrderId
    WHERE FiberServiceMigrationId = @MigrationId
    
END