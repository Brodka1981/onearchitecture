USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
SET ANSI_PADDING ON
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'dbo.PassiveInvoiceItemDetails') AND type = N'U')
BEGIN

	CREATE TABLE dbo.PassiveInvoiceItemDetails
	(
		PassiveInvoiceItemId INT NOT NULL,
		ColumnName VARCHAR(100) NOT NULL,

		[Value] VARCHAR(300) NOT NULL,

		CONSTRAINT PK_PassiveInvoiceItemDetails PRIMARY KEY CLUSTERED (PassiveInvoiceItemId ASC, ColumnName ASC),
		CONSTRAINT FK_PassiveInvoiceItemDetails_PassiveInvoiceItemId FOREIGN KEY (PassiveInvoiceItemId) REFERENCES PassiveInvoiceItems(PassiveInvoiceItemId) ON UPDATE CASCADE ON DELETE NO ACTION,
	) ON [PRIMARY]

END
GO
