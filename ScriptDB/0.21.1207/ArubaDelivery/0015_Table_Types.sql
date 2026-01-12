USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
SET ANSI_PADDING ON
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'dbo.PassiveInvoiceTypes') AND type = N'U')
BEGIN

	CREATE TABLE dbo.PassiveInvoiceTypes
	(
		PassiveInvoiceTypeId INT NOT NULL,
		PassiveInvoiceProviderId INT NOT NULL,
		[Name] VARCHAR(100) NOT NULL,
		EtlClassName VARCHAR(250) NOT NULL,
		
		CONSTRAINT PK_PassiveInvoiceTypes PRIMARY KEY CLUSTERED (PassiveInvoiceTypeId ASC),
		CONSTRAINT FK_PassiveInvoiceTypes_PassiveInvoiceProviderId FOREIGN KEY (PassiveInvoiceProviderId) REFERENCES PassiveInvoiceProviders(PassiveInvoiceProviderId) ON UPDATE CASCADE ON DELETE NO ACTION,
	) ON [PRIMARY]

END
GO