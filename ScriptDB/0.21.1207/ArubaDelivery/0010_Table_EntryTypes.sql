USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
SET ANSI_PADDING ON
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'dbo.PassiveInvoiceEntryTypes') AND type = N'U')
BEGIN

	CREATE TABLE dbo.PassiveInvoiceEntryTypes
	(
		PassiveInvoiceEntryTypeId INT NOT NULL,
		[Name] VARCHAR(100) NOT NULL,
		
		CONSTRAINT PK_PassiveInvoiceEntryTypes PRIMARY KEY CLUSTERED (PassiveInvoiceEntryTypeId ASC),
	) ON [PRIMARY]

	INSERT INTO dbo.PassiveInvoiceEntryTypes (PassiveInvoiceEntryTypeId, [Name]) VALUES
		(1, 'Contributo una tantum'),
		(2, 'Canone mensile'),
		(3, 'Canone annuale');

END
GO