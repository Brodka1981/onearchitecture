USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
SET ANSI_PADDING ON
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'dbo.PassiveInvoiceEntryBoundsStyles') AND type = N'U')
BEGIN
	CREATE TABLE dbo.PassiveInvoiceEntryBoundsStyles
	(
		PassiveInvoiceEntryBoundsStyleId INT NOT NULL,
		[Name] VARCHAR(100) NOT NULL,
		IsLowerIncluded BIT NOT NULL,
		IsUpperIncluded BIT NOT NULL,
		
		CONSTRAINT PK_PassiveInvoiceEntryBoundsStyles PRIMARY KEY CLUSTERED (PassiveInvoiceEntryBoundsStyleId ASC)
	) ON [PRIMARY]

	INSERT INTO dbo.PassiveInvoiceEntryBoundsStyles (PassiveInvoiceEntryBoundsStyleId, [Name], IsLowerIncluded, IsUpperIncluded) VALUES
		(1, 'Entrambi esclusi', 0, 0),
		(2, 'Superiore escluso', 1, 0),
		(3, 'Inferiore escluso', 0, 1),
		(4, 'Nessuno escluso', 1, 1)
END
GO
