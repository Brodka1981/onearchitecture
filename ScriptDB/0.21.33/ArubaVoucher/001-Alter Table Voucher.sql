USE [ArubaVoucher]
GO

if not exists(select 1 from sys.columns where object_id = object_id('Voucher') and name='AllowOnlyMetadataRules')
	ALTER TABLE dbo.Voucher ADD [AllowOnlyMetadataRules] [bit] NOT NULL CONSTRAINT [DF_Voucher_AllowOnlyMetadataRules]  DEFAULT ((0))
GO

if not exists(select 1 from sys.columns where object_id = object_id('Voucher') and name='ApplyOnlyOnFirstDiscountable')
	ALTER TABLE [dbo].[Voucher] ADD ApplyOnlyOnFirstDiscountable bit NOT NULL CONSTRAINT [DF_Voucher_ApplyOnlyOnFirstDiscountable]  DEFAULT ((0))
