USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'SetFiberServiceActivated')
	DROP PROCEDURE [dbo].[SetFiberServiceActivated]
GO

CREATE PROCEDURE [dbo].[SetFiberServiceActivated]
(	
	@ServiceId INT,
	@ActivatedOnUtc DATETIME,
	@ExpiresOnUtc DATETIME,
	@ModifiedOnUtc DATETIME
)
AS
BEGIN

    DECLARE @activeConnectivityServiceStatusId INT = (SELECT ConnectivityServiceStatusId FROM ConnectivityServiceStatuses WHERE [Name] = 'Active')
    DECLARE @activeServiceStatusId INT = (SELECT ServiceStatusID FROM ServiceStatuses WHERE [Name] = 'Active')
    DECLARE @historyBy VARCHAR(50) = 'SetFiberServiceActivated'

    BEGIN TRANSACTION

        UPDATE FiberServices
        SET ConnectivityServiceStatusId = @activeConnectivityServiceStatusId
        WHERE ServiceId = @ServiceId

        -- HISTORIZE SERVICE
        EXEC USP_InsertServicesHistory @ServiceId, @historyBy

        UPDATE [Services]
        SET ServiceStatusID = @activeServiceStatusId,
            ActivatedOnUtc = @ActivatedOnUtc,
            ExpiresOnUtc = @ExpiresOnUtc,
            ModifiedOnUtc = @ModifiedOnUtc,
			SuspendedOnUtc = NULL
        WHERE ServiceId = @ServiceId
        
    COMMIT

END