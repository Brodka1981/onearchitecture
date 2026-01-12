USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
SET ANSI_PADDING ON
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'dbo.PassiveInvoiceEntryTemporalTypes') AND type = N'U')
BEGIN
	CREATE TABLE dbo.PassiveInvoiceEntryTemporalTypes
	(
		PassiveInvoiceEntryTemporalTypeId INT NOT NULL,
		[Name] VARCHAR(100) NOT NULL,
		
		CONSTRAINT PK_PassiveInvoiceEntryTemporalTypes PRIMARY KEY CLUSTERED (PassiveInvoiceEntryTemporalTypeId ASC)	
	) ON [PRIMARY]

	INSERT INTO dbo.PassiveInvoiceEntryTemporalTypes (PassiveInvoiceEntryTemporalTypeId, [Name]) VALUES
		(1, 'Data'),
		(2, 'Periodo');
END
GO
