SET XACT_ABORT ON
BEGIN TRAN

USE [ArubaDelivery]
GO


IF EXISTS(SELECT 1 FROM sys.Objects WHERE Object_id = OBJECT_ID(N'dbo.Services') AND Type = N'U')
BEGIN

	IF NOT EXISTS(SELECT * FROM sys.columns WHERE Name = N'LoginID' AND Object_ID = OBJECT_ID(N'dbo.Services'))
	BEGIN
		ALTER TABLE [dbo].[Services] ADD [LoginID] int NULL
	END	

	IF NOT EXISTS(SELECT * FROM sys.columns WHERE Name = N'Login' AND Object_ID = OBJECT_ID(N'dbo.Services'))
	BEGIN
		ALTER TABLE [dbo].[Services] ADD [Login] varchar(50) NULL
	END	

	IF NOT EXISTS(SELECT * FROM sys.columns WHERE Name = N'DeletedOnUtc' AND Object_ID = OBJECT_ID(N'dbo.Services'))
	BEGIN
		ALTER TABLE [dbo].[Services] ADD [DeletedOnUtc] datetime NULL
	END	

END
GO

COMMIT
GO
