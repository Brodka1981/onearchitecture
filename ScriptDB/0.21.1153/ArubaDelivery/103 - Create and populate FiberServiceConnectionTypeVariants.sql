USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = N'FiberServiceConnectionTypeVariants')
BEGIN

	CREATE TABLE FiberServiceConnectionTypeVariants (
		FiberServiceConnectionTypeVariantId INT NOT NULL,
		Code VARCHAR(20) NOT NULL,
		[Name] NVARCHAR(50) NOT NULL
	CONSTRAINT [PK_FiberServiceConnectionTypeVariants] PRIMARY KEY CLUSTERED (FiberServiceConnectionTypeVariantId ASC))

END



IF NOT EXISTS (SELECT 1 FROM FiberServiceConnectionTypeVariants WHERE Code = 'VDSL_FW_FTTS')
	INSERT INTO FiberServiceConnectionTypeVariants(FiberServiceConnectionTypeVariantId, Code, [Name])
	VALUES (1, 'VDSL_FW_FTTS', 'VDSL (Fastweb FTTS)')

IF NOT EXISTS (SELECT 1 FROM FiberServiceConnectionTypeVariants WHERE Code = 'EVDSL_FW_FTTS')
	INSERT INTO FiberServiceConnectionTypeVariants(FiberServiceConnectionTypeVariantId, Code, [Name])
	VALUES (2, 'EVDSL_FW_FTTS', 'Enhanced VDSL (Fastweb FTTS)')

IF NOT EXISTS (SELECT 1 FROM FiberServiceConnectionTypeVariants WHERE Code = 'VDSL_FW_VULA')
	INSERT INTO FiberServiceConnectionTypeVariants(FiberServiceConnectionTypeVariantId, Code, [Name])
	VALUES (3, 'VDSL_FW_VULA', 'VDSL (Fastweb VULA)')

IF NOT EXISTS (SELECT 1 FROM FiberServiceConnectionTypeVariants WHERE Code = 'EVDSL_FW_VULA')
	INSERT INTO FiberServiceConnectionTypeVariants(FiberServiceConnectionTypeVariantId, Code, [Name])
	VALUES (4, 'EVDSL_FW_VULA', 'Enhanced VDSL (Fastweb VULA)')
