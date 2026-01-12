USE [ArubaVoucher]
GO

if not exists(select 1 from sys.columns where object_id = object_id('VoucherCampaign') and name='ExternalCode')
	ALTER TABLE VoucherCampaign ADD ExternalCode nvarchar(100) NULL   
GO	

