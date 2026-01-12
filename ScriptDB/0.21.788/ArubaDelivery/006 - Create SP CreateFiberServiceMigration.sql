USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'CreateFiberServiceMigration')
    DROP PROCEDURE [dbo].[CreateFiberServiceMigration]
GO

CREATE PROCEDURE [dbo].[CreateFiberServiceMigration]
(
    @MigrationTypeId INT,
    @CreatedOnUtc DATETIME,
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
    @MigrationAppointmentDate DATETIME,
    @MigrationId INT OUTPUT
)
AS
BEGIN

	INSERT INTO FiberServiceMigrations (
		FiberServiceMigrationTypeId,
		CreatedOnUtc,
		ModifiedOnUtc,
		FiberServiceId,
		OrderId,
		CowCode,
		CorCode,
		CosCode,
		MigrationCodeChecksum,
		DirectoryNumbers,
		RequestOrderCode,
		SessionCode,
		OppositeOperatorCode,
		OppositeOperatorName,
		RequestedOnUtc,
		VerificationDeadlineOnUtc,
		MigrationAppointmentDate,
		IsProvisioningLockSet,
		ProvisioningLockId,
		ProvisioningLockExpiresOnUtc
	)
	VALUES (
        @MigrationTypeId,
        @CreatedOnUtc,
        @CreatedOnUtc,
        @ServiceId,
        @OrderId,
        @CowCode,
        @CorCode,
        @CosCode,
        @MigrationCodeChecksum,
        @DirectoryNumbers,
        @RequestOrderCode,
        @SessionCode,
        @OppositeOperatorCode,
        @OppositeOperatorName,
        @RequestedOnUtc,
        @VerificationDeadlineOnUtc,
        @MigrationAppointmentDate,
		0,
		0,
		NULL
	)

	SELECT @MigrationId = SCOPE_IDENTITY();

END