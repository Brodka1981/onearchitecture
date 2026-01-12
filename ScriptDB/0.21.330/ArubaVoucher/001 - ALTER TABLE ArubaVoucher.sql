SET XACT_ABORT ON
BEGIN TRAN

USE [ArubaVoucher]
GO


IF EXISTS(SELECT 1 FROM sys.Objects WHERE Object_id = OBJECT_ID(N'dbo.Voucher') AND Type = N'U')
BEGIN

	IF NOT EXISTS(SELECT * FROM sys.columns WHERE Name = N'MinFilterType' AND Object_ID = OBJECT_ID(N'dbo.Voucher'))
	BEGIN
		ALTER TABLE [dbo].[Voucher] ADD [MinFilterType] int NULL
	END

	IF NOT EXISTS(SELECT * FROM sys.columns WHERE Name = N'MinFilterValue' AND Object_ID = OBJECT_ID(N'dbo.Voucher'))
	BEGIN
		ALTER TABLE [dbo].[Voucher] ADD [MinFilterValue] decimal(9,2) NULL
	END

	IF NOT EXISTS(SELECT * FROM sys.columns WHERE Name = N'MaxFilterType' AND Object_ID = OBJECT_ID(N'dbo.Voucher'))
	BEGIN
		ALTER TABLE [dbo].[Voucher] ADD [MaxFilterType] int NULL
	END

	IF NOT EXISTS(SELECT * FROM sys.columns WHERE Name = N'MaxFilterValue' AND Object_ID = OBJECT_ID(N'dbo.Voucher'))
	BEGIN
		ALTER TABLE [dbo].[Voucher] ADD [MaxFilterValue] decimal(9,2) NULL
	END

END
GO

COMMIT
GO
