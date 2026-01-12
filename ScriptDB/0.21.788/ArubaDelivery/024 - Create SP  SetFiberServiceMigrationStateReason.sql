USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'SetFiberServiceMigrationStateReason')
    DROP PROCEDURE [dbo].[SetFiberServiceMigrationStateReason]
GO

CREATE PROCEDURE [dbo].[SetFiberServiceMigrationStateReason]
(	
    @MigrationId INT,
    @StateReasonCode VARCHAR(50),
    @StateReasonMessage NVARCHAR(255),
    @ModifiedOnUtc DATETIME
)
AS
BEGIN
    
    UPDATE FiberServiceMigrations
    SET StateReasonCode = @StateReasonCode,
		StateReasonMessage = @StateReasonMessage,
		ModifiedOnUtc = @ModifiedOnUtc
    WHERE FiberServiceMigrationId = @MigrationId
    
END