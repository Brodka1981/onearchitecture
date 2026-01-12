USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- ServiceCustomerDocuments

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'ServiceCustomerDocuments') AND [name] = 'CreatedOnUtc')
BEGIN
	ALTER TABLE ServiceCustomerDocuments ADD CreatedOnUtc DATETIME NULL
END

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'ServiceCustomerDocuments') AND [name] = 'ModifiedOnUtc')
BEGIN
	ALTER TABLE ServiceCustomerDocuments ADD ModifiedOnUtc DATETIME NULL
END

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'ServiceCustomerDocuments') AND [name] = 'ValidatedOnUtc')
BEGIN
	ALTER TABLE ServiceCustomerDocuments ADD ValidatedOnUtc DATETIME NULL
END

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'ServiceCustomerDocuments') AND [name] = 'Login')
BEGIN
	ALTER TABLE ServiceCustomerDocuments ADD Login varchar(50) NULL
END