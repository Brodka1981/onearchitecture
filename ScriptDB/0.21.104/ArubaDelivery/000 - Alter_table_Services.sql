SET XACT_ABORT ON
BEGIN TRAN

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
SET ANSI_PADDING ON
GO

USE ArubaDelivery
GO

IF NOT EXISTS (select * from sys.columns where Name = N'CreatedOnUtc' and Object_ID = Object_ID(N'Services'))
BEGIN
 	ALTER TABLE Services
	ADD CreatedOnUtc DATETIME NOT NULL DEFAULT GETUTCDATE()
END

IF NOT EXISTS (select * from sys.columns where Name = N'ModifiedOnUtc' and Object_ID = Object_ID(N'Services'))
BEGIN
 	ALTER TABLE Services
	ADD ModifiedOnUtc DATETIME NULL
END
GO

COMMIT
GO