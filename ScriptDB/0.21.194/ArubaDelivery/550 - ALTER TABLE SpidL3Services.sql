SET XACT_ABORT ON
BEGIN TRAN

USE [ArubaDelivery]
GO


IF EXISTS(SELECT 1 FROM sys.Objects WHERE Object_id = OBJECT_ID(N'dbo.SpidL3Services') AND Type = N'U')
BEGIN

	IF NOT EXISTS(SELECT * FROM sys.columns WHERE Name = N'CredentialId' AND Object_ID = OBJECT_ID(N'dbo.SpidL3Services'))
	BEGIN
		ALTER TABLE [dbo].[SpidL3Services] ADD [CredentialId] [int] NULL
	END

END
GO

COMMIT
GO
