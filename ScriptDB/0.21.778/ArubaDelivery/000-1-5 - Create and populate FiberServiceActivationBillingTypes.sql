USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = N'FiberServiceActivationBillingTypes')
BEGIN

	CREATE TABLE FiberServiceActivationBillingTypes(
        FiberServiceActivationBillingTypeId INT IDENTITY(1,1) NOT NULL,
        Code NVARCHAR(50) NOT NULL,
        [Description] NVARCHAR(150) NOT NULL,
        MainProductCode NVARCHAR(50) NOT NULL,
        ExtraProductCode NVARCHAR(50) NULL,
	CONSTRAINT [PK_FiberServiceActivationBillingTypes] PRIMARY KEY (FiberServiceActivationBillingTypeId ASC))

END

IF NOT EXISTS (SELECT 1 FROM FiberServiceActivationBillingTypes WHERE Code = 'STD_24M')
    INSERT INTO FiberServiceActivationBillingTypes(Code, [Description], MainProductCode, ExtraProductCode)
    VALUES ('STD_24M', 'Activation paid over 24 months', 'FIBER_ACTIVATION_BASE', NULL)

IF NOT EXISTS (SELECT 1 FROM FiberServiceActivationBillingTypes WHERE Code = 'STD_WA_24M')
    INSERT INTO FiberServiceActivationBillingTypes(Code, [Description], MainProductCode, ExtraProductCode)
    VALUES ('STD_WA_24M', 'Activation in white area paid over 24 months', 'FIBER_ACTIVATION_BASE', 'FIBER_ACTIVATION_WHITEAREA')

IF NOT EXISTS (SELECT 1 FROM FiberServiceActivationBillingTypes WHERE Code = 'BSNS_24M')
    INSERT INTO FiberServiceActivationBillingTypes(Code, [Description], MainProductCode, ExtraProductCode)
    VALUES ('BSNS_24M', 'Business activation paid over 24 months', 'FIBER_ACTIVATION_BASE_BUSINESS', NULL)

IF NOT EXISTS (SELECT 1 FROM FiberServiceActivationBillingTypes WHERE Code = 'BSNS_WA_24M')
    INSERT INTO FiberServiceActivationBillingTypes(Code, [Description], MainProductCode, ExtraProductCode)
    VALUES ('BSNS_WA_24M', 'Business activation in white area paid over 24 months', 'FIBER_ACTIVATION_BASE_BUSINESS', 'FIBER_ACTIVATION_WHITEAREA_BUSINESS')