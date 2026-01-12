USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'SetFiberServiceSuspended')
	DROP PROCEDURE [dbo].[SetFiberServiceSuspended]
GO

CREATE PROCEDURE [dbo].[SetFiberServiceSuspended]
(	
	@ServiceId INT,
	@SuspendedOnUtc DATETIME,
    @InternalStatusId INT,
	@ModifiedOnUtc DATETIME
)
AS
BEGIN

    DECLARE @suspendConnectivityServiceStatusId INT = (SELECT ConnectivityServiceStatusId FROM ConnectivityServiceStatuses WHERE [Name] = 'Suspended')
    DECLARE @historyBy VARCHAR(50) = 'SetFiberServiceSuspended'

    BEGIN TRANSACTION

        UPDATE FiberServices
        SET ConnectivityServiceStatusId = @suspendConnectivityServiceStatusId
        WHERE ServiceId = @ServiceId

        -- HISTORIZE SERVICE
        EXEC USP_InsertServicesHistory @ServiceId, @historyBy

        UPDATE [Services]
        SET ServiceStatusID = @InternalStatusId,
            SuspendedOnUtc = @SuspendedOnUtc,
            ModifiedOnUtc = @ModifiedOnUtc
        WHERE ServiceId = @ServiceId

    COMMIT

END