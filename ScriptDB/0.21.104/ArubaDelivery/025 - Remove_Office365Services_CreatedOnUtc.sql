SET XACT_ABORT ON
BEGIN TRAN

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
SET ANSI_PADDING ON
GO

USE ArubaDelivery
GO

IF EXISTS (select * from sys.columns where Name = N'CreatedOnUtc' and Object_ID = Object_ID(N'Office365Services'))
BEGIN
 	ALTER TABLE Office365Services DROP COLUMN CreatedOnUtc
END
GO


COMMIT
GO