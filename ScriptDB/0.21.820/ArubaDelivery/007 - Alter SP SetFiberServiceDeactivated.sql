USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'SetFiberServiceDeactivated')
	DROP PROCEDURE [dbo].[SetFiberServiceDeactivated]
GO

CREATE PROCEDURE [dbo].[SetFiberServiceDeactivated]
(
	@ServiceId INT,
   	@InternalStatusId INT,
	@DeactivationRequestedOnUtc DATETIME,
	@DeactivatedOnUtc DATETIME,
	@ModifiedOnUtc DATETIME
)
AS
BEGIN

    DECLARE @deactiveConnectivityServiceStatusId INT = (SELECT ConnectivityServiceStatusId FROM ConnectivityServiceStatuses WHERE [Name] = 'Deactivated')
    DECLARE @historyBy VARCHAR(50) = 'SetFiberServiceDeactivated'

    BEGIN TRANSACTION

        UPDATE FiberServices
        SET ConnectivityServiceStatusId = @deactiveConnectivityServiceStatusId,
            DeactivationRequestedOnUtc = @DeactivationRequestedOnUtc
        WHERE ServiceId = @ServiceId

        -- HISTORIZE SERVICE
        EXEC USP_InsertServicesHistory @ServiceId, @historyBy

        UPDATE [Services]
        SET ServiceStatusID = @InternalStatusId,
            DeactivatedOnUtc = @DeactivatedOnUtc,
            ModifiedOnUtc = @ModifiedOnUtc
        WHERE ServiceId = @ServiceId

    COMMIT

END