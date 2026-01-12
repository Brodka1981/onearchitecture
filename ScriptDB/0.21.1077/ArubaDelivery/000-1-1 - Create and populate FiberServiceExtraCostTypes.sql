USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = N'FiberServiceExtraCostTypes')
BEGIN

	CREATE TABLE FiberServiceExtraCostTypes(
		FiberServiceExtraCostTypeId INT NOT NULL,
        [Description] NVARCHAR(150) NOT NULL,
		ProductCode VARCHAR(50) NOT NULL,
		ApplyDuration INT NULL
	CONSTRAINT [PK_FiberServiceExtraCostTypes] PRIMARY KEY CLUSTERED (FiberServiceExtraCostTypeId ASC))

END


IF NOT EXISTS (SELECT 1 FROM FiberServiceExtraCostTypes WHERE FiberServiceExtraCostTypeId = 1)
	INSERT INTO FiberServiceExtraCostTypes(FiberServiceExtraCostTypeId, [Description], ProductCode, ApplyDuration)
	VALUES (1, 'Fibra Aruba activation in white area paid over 24 months', 'FIBER_ACTIVATION_WHITEAREA', 24)

IF NOT EXISTS (SELECT 1 FROM FiberServiceExtraCostTypes WHERE FiberServiceExtraCostTypeId = 2)
	INSERT INTO FiberServiceExtraCostTypes(FiberServiceExtraCostTypeId, [Description], ProductCode, ApplyDuration)
	VALUES (2, 'Fibra Aruba Extra activation in white area paid over 24 months', 'FIBER_ACTIVATION_WHITEAREA_EXT', 24)

IF NOT EXISTS (SELECT 1 FROM FiberServiceExtraCostTypes WHERE FiberServiceExtraCostTypeId = 3)
	INSERT INTO FiberServiceExtraCostTypes(FiberServiceExtraCostTypeId, [Description], ProductCode, ApplyDuration)
	VALUES (3, 'Fibra Aruba PRO MISE VAT-only amount paid for 18 months', 'FIBER_EXTRA_MISE_VAT', 18)

UPDATE FiberServiceExtraCostTypes SET [Description] = 'Fibra Aruba PRO MISE VAT-only amount paid for 18 months' WHERE FiberServiceExtraCostTypeId = 3