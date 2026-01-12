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
        FSM.MigrationAppointmentDate
    FROM FiberServiceMigrations FSM
    LEFT JOIN FiberServiceWorkOrders FSWO ON FSWO.FiberServiceWorkOrderId = FSM.FiberServiceWorkOrderId
    WHERE FiberServiceMigrationId = @MigrationId
    
END