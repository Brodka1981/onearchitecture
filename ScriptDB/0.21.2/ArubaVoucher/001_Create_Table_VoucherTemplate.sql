USE ArubaVoucher
GO

/****** Object: Table VoucherTemplate    Script Date: 09/10/2015 17:38:27 ******/
SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
SET ANSI_PADDING ON
GO

declare @VoucherTemplateTableName VARCHAR(30) = 'VoucherTemplate'

BEGIN TRANSACTION CreateVoucherTemplate

IF OBJECT_ID(@VoucherTemplateTableName, 'U') IS NULL
BEGIN
	CREATE TABLE VoucherTemplate(
		ID INT IDENTITY(1,1) NOT FOR REPLICATION NOT NULL,
		CONSTRAINT PK_VoucherTemplate PRIMARY KEY CLUSTERED ( ID ASC ) WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
	)
END

IF NOT EXISTS (SELECT 1 from syscolumns where id = object_id(@VoucherTemplateTableName) and name='VoucherID')
BEGIN
	ALTER TABLE VoucherTemplate
	Add VoucherID int not null
END

IF OBJECT_ID('FK_VoucherTemplate_Voucher') IS NULL
BEGIN
	ALTER TABLE VoucherTemplate
	ADD CONSTRAINT FK_VoucherTemplate_Voucher FOREIGN KEY(VoucherID) REFERENCES Voucher(ID)
END

IF NOT EXISTS (SELECT 1 from syscolumns where id = object_id(@VoucherTemplateTableName) and name='Description')
BEGIN
	ALTER TABLE VoucherTemplate
	Add Description varchar(2000) NULL
END

IF NOT EXISTS (SELECT 1 from syscolumns where id = object_id(@VoucherTemplateTableName) and name='ValidityBeginUtc')
BEGIN
	ALTER TABLE VoucherTemplate
	Add ValidityBeginUtc DATETIME NOT NULL
END

IF NOT EXISTS (SELECT 1 from syscolumns where id = object_id(@VoucherTemplateTableName) and name='ValidityEndUtc')
BEGIN
	ALTER TABLE VoucherTemplate
	Add ValidityEndUtc DATETIME NOT NULL
END

IF NOT EXISTS (SELECT 1 from syscolumns where id = object_id(@VoucherTemplateTableName) and name='CompanyCode')
BEGIN
	ALTER TABLE VoucherTemplate
	Add CompanyCode VARCHAR(100) NOT NULL
END

IF NOT EXISTS (SELECT 1 from syscolumns where id = object_id(@VoucherTemplateTableName) and name='Deleted')
BEGIN
	ALTER TABLE VoucherTemplate
	Add Deleted BIT NOT NULL Default(0)
END

IF NOT EXISTS (SELECT 1 from syscolumns where id = object_id(@VoucherTemplateTableName) and name='DeletedOnUtc')
BEGIN
	ALTER TABLE VoucherTemplate
	Add DeletedOnUtc DATETIME NULL
END

IF NOT EXISTS (SELECT 1 from syscolumns where id = object_id(@VoucherTemplateTableName) and name='DeletedBy')
BEGIN
	ALTER TABLE VoucherTemplate
	Add DeletedBy VARCHAR(100) NULL
END

COMMIT TRANSACTION CreateVoucherTemplate

ALTER TABLE VoucherTemplate CHECK CONSTRAINT FK_VoucherTemplate_Voucher
GO

SET ANSI_PADDING OFF
GO