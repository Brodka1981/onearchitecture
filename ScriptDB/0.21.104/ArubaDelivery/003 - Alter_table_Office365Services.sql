SET XACT_ABORT ON
BEGIN TRAN

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
SET ANSI_PADDING ON
GO

USE ArubaDelivery
GO

IF NOT EXISTS (select * from sys.columns where Name = N'DomainConfigurationTypeID' and Object_ID = Object_ID(N'Office365Services'))
BEGIN
 	ALTER TABLE Office365Services
	ADD DomainConfigurationTypeID INT NOT NULL DEFAULT(1)
	
	ALTER TABLE Office365Services
	ADD CONSTRAINT Office365Services_DomainConfigurationTypeID_FK FOREIGN KEY (DomainConfigurationTypeID) REFERENCES Office365DomainConfigurationTypes(ID)
END
GO

IF NOT EXISTS (select * from sys.columns where Name = N'RecordTXT' and Object_ID = Object_ID(N'Office365Services'))
BEGIN
 	ALTER TABLE Office365Services
	ADD RecordTXT nvarchar(50) NULL
END
GO

IF NOT EXISTS (select * from sys.columns where Name = N'RecordTXTVerified' and Object_ID = Object_ID(N'Office365Services'))
BEGIN
 	ALTER TABLE Office365Services
	ADD RecordTXTVerified BIT NOT NULL DEFAULT(0)
END
GO

IF NOT EXISTS (select * from sys.columns where Name = N'CorrelationServiceID' and Object_ID = Object_ID(N'Office365Services'))
BEGIN
 	ALTER TABLE Office365Services
	ADD CorrelationServiceID INT NULL
END
GO

-- Remove PrimaryDomainName NOT NULL costraint
ALTER TABLE Office365Services ALTER COLUMN PrimaryDomainName VARCHAR(100) NULL

COMMIT
GO