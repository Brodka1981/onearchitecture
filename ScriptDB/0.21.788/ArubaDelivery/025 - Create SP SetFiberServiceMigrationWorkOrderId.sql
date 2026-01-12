USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'SetFiberServiceMigrationWorkOrderId')
    DROP PROCEDURE [dbo].[SetFiberServiceMigrationWorkOrderId]
GO

CREATE PROCEDURE [dbo].[SetFiberServiceMigrationWorkOrderId]
(	
    @MigrationId INT,
    @WorkOrderId INT,
	@ModifiedOnUtc DATETIME
)
AS
BEGIN
    
    UPDATE FiberServiceMigrations
    SET FiberServiceWorkOrderId = @WorkOrderId,
		ModifiedOnUtc = @ModifiedOnUtc
    WHERE FiberServiceMigrationId = @MigrationId
    
END