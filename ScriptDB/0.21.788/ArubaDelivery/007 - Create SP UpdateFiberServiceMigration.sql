USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'UpdateFiberServiceMigration')
    DROP PROCEDURE [dbo].[UpdateFiberServiceMigration]
GO

CREATE PROCEDURE [dbo].[UpdateFiberServiceMigration]
(
    @MigrationId INT,
    @ModifiedOnUtc DATETIME,
    @ServiceId INT,
    @OrderId INT,
    @CowCode VARCHAR(3),
    @CorCode VARCHAR(12),
    @CosCode VARCHAR(3),
    @MigrationCodeChecksum CHAR(1),
    @DirectoryNumbers VARCHAR(255),
    @RequestOrderCode VARCHAR(18),
    @SessionCode VARCHAR(255),
    @OppositeOperatorCode VARCHAR(3),
    @OppositeOperatorName NVARCHAR(255),
    @RequestedOnUtc DATETIME,
    @VerificationDeadlineOnUtc DATETIME,
    @MigrationAppointmentDate DATETIME
)
AS
BEGIN

	UPDATE FiberServiceMigrations
	SET ModifiedOnUtc = @ModifiedOnUtc,
		FiberServiceId = @ServiceId,
		OrderId = @OrderId,
		CowCode = @CowCode,
		CorCode = @CorCode,
		CosCode = @CosCode,
		MigrationCodeChecksum = @MigrationCodeChecksum,
		DirectoryNumbers = @DirectoryNumbers,
		RequestOrderCode = @RequestOrderCode,
		SessionCode = @SessionCode,
		OppositeOperatorCode = @OppositeOperatorCode,
		OppositeOperatorName = @OppositeOperatorName,
		RequestedOnUtc = @RequestedOnUtc,
		VerificationDeadlineOnUtc = @VerificationDeadlineOnUtc,
		MigrationAppointmentDate = @MigrationAppointmentDate
	WHERE FiberServiceMigrationId = @MigrationId

END