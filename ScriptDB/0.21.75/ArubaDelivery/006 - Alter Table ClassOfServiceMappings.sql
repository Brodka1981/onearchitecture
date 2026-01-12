SET XACT_ABORT ON
BEGIN TRAN

USE [ArubaDelivery]
GO


IF EXISTS(SELECT 1 FROM sys.Objects WHERE Object_id = OBJECT_ID(N'ClassOfServiceMappings') AND Type = N'U')
BEGIN

	IF NOT EXISTS(SELECT * FROM sys.columns WHERE Name = N'ExternalProductCode' AND Object_ID = OBJECT_ID(N'ClassOfServiceMappings'))
	BEGIN
		ALTER TABLE ClassOfServiceMappings ADD ExternalProductCode VARCHAR(100) NULL
	END
END


COMMIT
GO
