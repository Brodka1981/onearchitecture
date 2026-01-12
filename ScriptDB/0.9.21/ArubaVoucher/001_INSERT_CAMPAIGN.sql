USE [ArubaVoucher]
GO
begin transaction

update [dbo].[Voucher] set  VoucherCampaignID = null

delete from [dbo].[VoucherCampaign]

if IDENT_CURRENT( 'dbo.[VoucherCampaign]' ) > 0 
begin
	DBCC CHECKIDENT ('dbo.[VoucherCampaign]',RESEED, 0)
end

SET IDENTITY_INSERT [dbo].[VoucherCampaign] On 

INSERT INTO [dbo].[VoucherCampaign]
           ([ID],[CompanyCode]
           ,[Description])
     VALUES
           (1,'ARUBA'
           ,'EstatePazza30')
GO
INSERT INTO [dbo].[VoucherCampaign]
           ([ID],[CompanyCode]
           ,[Description])
     VALUES
           (2,'ARUBA'
           ,'Pec40')
GO
INSERT INTO [dbo].[VoucherCampaign]
           ([ID],[CompanyCode]
           ,[Description])
     VALUES
           (3,'ARUBA'
           ,'Hosting40')
GO
INSERT INTO [dbo].[VoucherCampaign]
           ([ID],[CompanyCode]
           ,[Description])
     VALUES
           (4,'ARUBA'
           ,'Cloud40')
GO
INSERT INTO [dbo].[VoucherCampaign]
           ([ID],[CompanyCode]
           ,[Description])
     VALUES
           (5,'ARUBA'
           ,'ServerDedicati40')
GO

update [dbo].[Voucher] set  VoucherCampaignID = 1 where Code='ESTATEPAZZA30'
commit