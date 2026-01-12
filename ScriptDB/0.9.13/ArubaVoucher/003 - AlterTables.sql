SET XACT_ABORT ON
BEGIN TRAN

USE [ArubaVoucher]

GO


IF NOT EXISTS (select * from sys.columns where  Name = N'VoucherCampaignID' and Object_ID = Object_ID(N'Voucher'))
BEGIN
	alter table Voucher add VoucherCampaignID int null
END
GO 

IF NOT EXISTS(SELECT * FROM sys.foreign_keys WHERE name = 'FK_Voucher_VoucherCampaign')
    BEGIN
      ALTER TABLE [dbo].[Voucher]  WITH CHECK ADD  CONSTRAINT [FK_Voucher_VoucherCampaign] FOREIGN KEY([VoucherCampaignID])
REFERENCES [dbo].[VoucherCampaign] ([ID])
    END
GO

/******  VoucherUse.VoucherVersion   ******/
IF NOT EXISTS (select * from sys.columns where  Name = N'VoucherVersion' and Object_ID = Object_ID(N'VoucherUse'))
BEGIN
	alter table VoucherUse add VoucherVersion int null
END
GO 

IF EXISTS (select * from sys.columns where is_nullable = 1 and Name = N'VoucherVersion' and Object_ID = Object_ID(N'VoucherUse'))
BEGIN

	update VoucherUse
	   set VoucherVersion = 1;

	alter table VoucherUse alter column VoucherVersion int not null
END
GO 

/******  VoucherHistory.VoucherVersion   ******/
IF NOT EXISTS (select * from sys.columns where  Name = N'VoucherVersion' and Object_ID = Object_ID(N'VoucherHistory'))
BEGIN
	alter table VoucherHistory add VoucherVersion int null;
END
GO 

IF EXISTS (select * from sys.columns where is_nullable = 1 and Name = N'VoucherVersion' and Object_ID = Object_ID(N'VoucherHistory'))
BEGIN

	update VoucherHistory
	   set VoucherVersion = 1;

	alter table VoucherHistory alter column VoucherVersion int not null
END
GO 


/******  VoucherHistory.VoucherCode   ******/
IF NOT EXISTS (select * from sys.columns where  Name = N'VoucherCode' and Object_ID = Object_ID(N'VoucherHistory'))
BEGIN
	alter table VoucherHistory add VoucherCode nvarchar(100) null;
END
GO 

/******  VoucherHistory.VoucherDiscountTypeID   ******/
IF NOT EXISTS (select * from sys.columns where  Name = N'VoucherDiscountTypeID' and Object_ID = Object_ID(N'VoucherHistory'))
BEGIN
	alter table VoucherHistory add VoucherDiscountTypeID int null;
END
GO 

IF EXISTS (select * from sys.columns where is_nullable = 1 and Name = N'VoucherDiscountTypeID' and Object_ID = Object_ID(N'VoucherHistory'))
BEGIN

	update VoucherHistory
	   set VoucherDiscountTypeID = 1;

	alter table VoucherHistory alter column VoucherDiscountTypeID int not null
END
GO 
                
/******  VoucherHistory.VoucherDiscountValue   ******/
IF NOT EXISTS (select * from sys.columns where  Name = N'VoucherDiscountValue' and Object_ID = Object_ID(N'VoucherHistory'))
BEGIN
	alter table VoucherHistory add VoucherDiscountValue decimal(9, 2) null;
END
GO 

IF EXISTS (select * from sys.columns where is_nullable = 1 and Name = N'VoucherDiscountValue' and Object_ID = Object_ID(N'VoucherHistory'))
BEGIN

	update VoucherHistory
	   set VoucherDiscountValue = 1;

	alter table VoucherHistory alter column VoucherDiscountValue decimal(9, 2) not null
END
GO 


/******     ******/
IF NOT EXISTS (select * from sys.columns where  Name = N'DiscountAmount' and Object_ID = Object_ID(N'VoucherUseItem'))
BEGIN
	alter table VoucherUseItem add DiscountAmount decimal(9,2) null
END
GO 


/******     ******/
IF NOT EXISTS (select * from sys.columns where  Name = N'Applied' and Object_ID = Object_ID(N'VoucherUseItem'))
BEGIN
	alter table VoucherUseItem add Applied bit not null default 0
END
GO 


/******  VoucherUseItem.OrderItemCode   ******/
IF NOT EXISTS (select * from sys.columns where  Name = N'OrderItemCode' and Object_ID = Object_ID(N'VoucherUseItem'))
BEGIN
	alter table VoucherUseItem add OrderItemCode varchar(100) null
END
GO 

IF EXISTS (select * from sys.columns where is_nullable = 1 and Name = N'OrderItemCode' and Object_ID = Object_ID(N'VoucherUseItem'))
BEGIN

	update VoucherUseItem
	   set OrderItemCode = '1';

	alter table VoucherUseItem alter column OrderItemCode varchar(100) not null
END
GO 

COMMIT
GO