SET XACT_ABORT ON
BEGIN TRAN

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
SET ANSI_PADDING ON
GO

USE [ArubaDelivery]
GO


IF NOT EXISTS (select * from sys.columns where  Name = N'PartnerCenterCustomerId' and Object_ID = Object_ID(N'Office365Services'))
BEGIN
 	ALTER TABLE Office365Services
	ADD [PartnerCenterCustomerId] nvarchar(100) NULL	
END
GO

IF NOT EXISTS (select * from sys.columns where  Name = N'ArubaAdminPartnerCenterCustomerUserId' and Object_ID = Object_ID(N'Office365Services'))
BEGIN
 	ALTER TABLE Office365Services
	ADD [ArubaAdminPartnerCenterCustomerUserId] nvarchar(100) NULL	
END
GO 

IF NOT EXISTS (select * from sys.columns where  Name = N'ArubaAdminUserName' and Object_ID = Object_ID(N'Office365Services'))
BEGIN
 	ALTER TABLE Office365Services
	ADD [ArubaAdminUserName] nvarchar(100) NULL	
END
GO 

IF NOT EXISTS (select * from sys.columns where  Name = N'CustomerAdminPartnerCenterCustomerUserId' and Object_ID = Object_ID(N'Office365Services'))
BEGIN
 	ALTER TABLE Office365Services
	ADD [CustomerAdminPartnerCenterCustomerUserId] nvarchar(100) NULL	
END
GO 

IF NOT EXISTS (select * from sys.columns where  Name = N'CustomerAdminUserName' and Object_ID = Object_ID(N'Office365Services'))
BEGIN
 	ALTER TABLE Office365Services
	ADD [CustomerAdminUserName] nvarchar(100) NULL	
END
GO 

IF NOT EXISTS (select * from sys.columns where  Name = N'SubscriptionId' and Object_ID = Object_ID(N'Office365Services'))
BEGIN
 	ALTER TABLE Office365Services
	ADD [SubscriptionId] nvarchar(100) NULL	
END
GO 

IF EXISTS (select * from sys.columns where  Name = N'Duration' and Object_ID = Object_ID(N'Office365Services'))
BEGIN
 	ALTER TABLE Office365Services
	ALTER COLUMN Duration int NOT NULL;
END
GO 

IF EXISTS (select * from sys.columns where  Name = N'CompanyName' and Object_ID = Object_ID(N'Office365Services'))
BEGIN
 	ALTER TABLE Office365Services
	DROP COLUMN CompanyName
END
GO 

IF EXISTS (select * from sys.columns where  Name = N'FirstName' and Object_ID = Object_ID(N'Office365Services'))
BEGIN
 	ALTER TABLE Office365Services
	DROP COLUMN FirstName
END
GO 

IF EXISTS (select * from sys.columns where  Name = N'LastName' and Object_ID = Object_ID(N'Office365Services'))
BEGIN
 	ALTER TABLE Office365Services
	DROP COLUMN LastName
END
GO 

IF EXISTS (select * from sys.columns where  Name = N'Address1' and Object_ID = Object_ID(N'Office365Services'))
BEGIN
 	ALTER TABLE Office365Services
	DROP COLUMN Address1
END
GO 

IF EXISTS (select * from sys.columns where  Name = N'Address2' and Object_ID = Object_ID(N'Office365Services'))
BEGIN
 	ALTER TABLE Office365Services
	DROP COLUMN Address2
END
GO 

IF EXISTS (select * from sys.columns where  Name = N'Country' and Object_ID = Object_ID(N'Office365Services'))
BEGIN
 	ALTER TABLE Office365Services
	DROP COLUMN Country
END
GO 

IF EXISTS (select * from sys.columns where  Name = N'City' and Object_ID = Object_ID(N'Office365Services'))
BEGIN
 	ALTER TABLE Office365Services
	DROP COLUMN City
END
GO 

IF EXISTS (select * from sys.columns where  Name = N'Province' and Object_ID = Object_ID(N'Office365Services'))
BEGIN
 	ALTER TABLE Office365Services
	DROP COLUMN Province
END
GO 

IF EXISTS (select * from sys.columns where  Name = N'ZipCode' and Object_ID = Object_ID(N'Office365Services'))
BEGIN
 	ALTER TABLE Office365Services
	DROP COLUMN ZipCode
END
GO 

IF EXISTS (select * from sys.columns where  Name = N'Phone' and Object_ID = Object_ID(N'Office365Services'))
BEGIN
 	ALTER TABLE Office365Services
	DROP COLUMN Phone
END
GO 

IF EXISTS (select * from sys.columns where  Name = N'EmailAddress' and Object_ID = Object_ID(N'Office365Services'))
BEGIN
 	ALTER TABLE Office365Services
	DROP COLUMN EmailAddress
END
GO 

IF EXISTS (select * from sys.columns where  Name = N'UserID' and Object_ID = Object_ID(N'Office365Services'))
BEGIN
 	ALTER TABLE Office365Services
	DROP COLUMN UserID
END

IF EXISTS (select * from sys.columns where Name = N'PartnerCenterCustomerTenantId' and Object_ID = Object_ID(N'Office365Services'))
BEGIN
 	ALTER TABLE Office365Services
	DROP COLUMN PartnerCenterCustomerTenantId
END

IF EXISTS (select * from sys.columns where Name = N'Note' and Object_ID = Object_ID(N'Office365Services'))
BEGIN
 	ALTER TABLE Office365Services
	DROP COLUMN Note
END
GO 

COMMIT
GO