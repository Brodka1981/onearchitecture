USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- FiberServices

IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'FiberServices') AND [name] = 'SubjectType')
BEGIN
	ALTER TABLE FiberServices DROP COLUMN SubjectType
END

IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'FiberServices') AND [name] = 'FirstName')
BEGIN
	ALTER TABLE FiberServices DROP COLUMN FirstName
END

IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'FiberServices') AND [name] = 'LastName')
BEGIN
	ALTER TABLE FiberServices DROP COLUMN LastName
END

IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'FiberServices') AND [name] = 'BusinessName')
BEGIN
	ALTER TABLE FiberServices DROP COLUMN BusinessName
END

IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'FiberServices') AND [name] = 'FiscalCode')
BEGIN
	ALTER TABLE FiberServices DROP COLUMN FiscalCode
END

IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'FiberServices') AND [name] = 'VatNumber')
BEGIN
	ALTER TABLE FiberServices DROP COLUMN VatNumber
END

IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'FiberServices') AND [name] = 'CountryCode')
BEGIN
	ALTER TABLE FiberServices DROP COLUMN CountryCode
END

IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'FiberServices') AND [name] = 'ProvinceCode')
BEGIN
	ALTER TABLE FiberServices DROP COLUMN ProvinceCode
END

IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'FiberServices') AND [name] = 'PostalCode')
BEGIN
	ALTER TABLE FiberServices DROP COLUMN PostalCode
END

IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'FiberServices') AND [name] = 'City')
BEGIN
	ALTER TABLE FiberServices DROP COLUMN City
END

IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'FiberServices') AND [name] = 'Address')
BEGIN
	ALTER TABLE FiberServices DROP COLUMN [Address]
END

IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'FiberServices') AND [name] = 'PhoneNumber')
BEGIN
	ALTER TABLE FiberServices DROP COLUMN PhoneNumber
END

IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'FiberServices') AND [name] = 'MobilePhoneNumber')
BEGIN
	ALTER TABLE FiberServices DROP COLUMN MobilePhoneNumber
END

IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'FiberServices') AND [name] = 'Email')
BEGIN
	ALTER TABLE FiberServices DROP COLUMN Email
END

IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'FiberServices') AND [name] = 'ActivationLineAddressNumberSecondary')
BEGIN
	ALTER TABLE FiberServices DROP COLUMN ActivationLineAddressNumberSecondary
END


-- FiberServiceTypes

IF EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.REFERENTIAL_CONSTRAINTS WHERE CONSTRAINT_NAME = 'FK_FiberServiceTypes_FiberServiceProfiles')
BEGIN
    ALTER TABLE FiberServiceTypes DROP CONSTRAINT FK_FiberServiceTypes_FiberServiceProfiles
END

IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'FiberServiceTypes') AND [name] = 'DefaultProfileId')
BEGIN
	ALTER TABLE FiberServiceTypes DROP COLUMN DefaultProfileId
END


-- SPs

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'SetFiberServiceOwnerData')
    DROP PROCEDURE [dbo].[SetFiberServiceOwnerData]
GO