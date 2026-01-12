USE [ArubaVoucher]
GO

if not exists(select 1 from sys.columns where object_id = object_id('VoucherUseItem') and name='MetadataItemsJSON')
	alter TABLE [dbo].[VoucherUseItem] ADD MetadataItemsJSON varchar(max)

GO