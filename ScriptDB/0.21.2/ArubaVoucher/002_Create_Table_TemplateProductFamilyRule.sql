USE ArubaVoucher
GO

/****** Object: Table VoucherTemplateProductFamilyRule    Script Date: 09/10/2015 17:38:27 ******/
SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
SET ANSI_PADDING ON
GO

declare @VoucherTemplateTableName VARCHAR(50) = 'VoucherTemplateProductFamilyRule'

BEGIN TRANSACTION CreateTemplateProductFamilyRule
  
IF OBJECT_ID(@VoucherTemplateTableName, 'U') IS NULL
BEGIN
	CREATE TABLE VoucherTemplateProductFamilyRule(
		ID INT IDENTITY(1,1) NOT FOR REPLICATION NOT NULL,
		CONSTRAINT PK_VoucherTemplateProductFamilyRule PRIMARY KEY CLUSTERED ( ID ASC ) WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
	)
END

IF NOT EXISTS (SELECT 1 from syscolumns where id = object_id(@VoucherTemplateTableName) and name='TemplateID')
BEGIN
	ALTER TABLE VoucherTemplateProductFamilyRule
	Add TemplateID int not null
END

IF OBJECT_ID('FK_VoucherTemplateProductFamilyRule_VoucherTemplate') IS NULL
BEGIN
	ALTER TABLE VoucherTemplateProductFamilyRule
	ADD CONSTRAINT FK_VoucherTemplateProductFamilyRule_VoucherTemplate FOREIGN KEY(TemplateID) REFERENCES VoucherTemplate(ID)
END

IF NOT EXISTS (SELECT 1 from syscolumns where id = object_id(@VoucherTemplateTableName) and name='ProductFamilyCode')
BEGIN
	ALTER TABLE VoucherTemplateProductFamilyRule
	Add ProductFamilyCode varchar(100) NOT NULL
END

IF NOT EXISTS (SELECT 1 from syscolumns where id = object_id(@VoucherTemplateTableName) and name='Allow')
BEGIN
	ALTER TABLE VoucherTemplateProductFamilyRule
	Add Allow BIT NOT NULL DEFAULT(1)
END

COMMIT TRANSACTION CreateTemplateProductFamilyRule

ALTER TABLE VoucherTemplateProductFamilyRule CHECK CONSTRAINT FK_VoucherTemplateProductFamilyRule_VoucherTemplate
GO

SET ANSI_PADDING OFF
GO