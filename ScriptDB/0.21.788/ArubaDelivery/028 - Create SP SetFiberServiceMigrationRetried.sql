USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'SetFiberServiceMigrationRetried')
    DROP PROCEDURE [dbo].[SetFiberServiceMigrationRetried]
GO

CREATE PROCEDURE [dbo].[SetFiberServiceMigrationRetried]
(	
    @MigrationId INT,
    @RetriedMigrationId INT
)
AS
BEGIN
    
    UPDATE FiberServiceMigrations
    SET RetriedMigrationId = @RetriedMigrationId
    WHERE FiberServiceMigrationId = @MigrationId
    
END