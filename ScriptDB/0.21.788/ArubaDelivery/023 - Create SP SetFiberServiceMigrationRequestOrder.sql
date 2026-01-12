USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'SetFiberServiceMigrationRequestOrder')
    DROP PROCEDURE [dbo].[SetFiberServiceMigrationRequestOrder]
GO

CREATE PROCEDURE [dbo].[SetFiberServiceMigrationRequestOrder]
(	
    @MigrationId INT,
	@RequestOrderCode VARCHAR(18),
	@RequestedOnUtc DATETIME,
	@ModifiedOnUtc DATETIME
)
AS
BEGIN
    
    UPDATE FiberServiceMigrations
    SET RequestOrderCode = @RequestOrderCode,
		RequestedOnUtc = @RequestedOnUtc,
		ModifiedOnUtc = @ModifiedOnUtc
    WHERE FiberServiceMigrationId = @MigrationId
    
END