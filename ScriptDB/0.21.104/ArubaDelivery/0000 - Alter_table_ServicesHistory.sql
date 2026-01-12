SET XACT_ABORT ON
BEGIN TRAN

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
SET ANSI_PADDING ON
GO

USE ArubaDelivery
GO

IF NOT EXISTS (select * from sys.columns where Name = N'LoginID' and Object_ID = Object_ID(N'ServicesHistory'))
BEGIN
 	ALTER TABLE ServicesHistory
	ADD LoginID INT NULL
END

IF NOT EXISTS (select * from sys.columns where Name = N'Login' and Object_ID = Object_ID(N'ServicesHistory'))
BEGIN
 	ALTER TABLE ServicesHistory
	ADD Login VARCHAR(50) NULL
END

IF NOT EXISTS (select * from sys.columns where Name = N'DeletedOnUtc' and Object_ID = Object_ID(N'ServicesHistory'))
BEGIN
 	ALTER TABLE ServicesHistory
	ADD DeletedOnUtc DATETIME NULL
END

IF NOT EXISTS (select * from sys.columns where Name = N'CreatedOnUtc' and Object_ID = Object_ID(N'ServicesHistory'))
BEGIN
 	ALTER TABLE ServicesHistory
	ADD CreatedOnUtc DATETIME NULL
END

IF NOT EXISTS (select * from sys.columns where Name = N'ModifiedOnUtc' and Object_ID = Object_ID(N'ServicesHistory'))
BEGIN
 	ALTER TABLE ServicesHistory
	ADD ModifiedOnUtc DATETIME NULL
END
GO

COMMIT
GO