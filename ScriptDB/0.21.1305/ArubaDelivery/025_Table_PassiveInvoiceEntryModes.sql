USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
SET ANSI_PADDING ON
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'dbo.PassiveInvoiceEntryModes') AND type = N'U')
BEGIN
	CREATE TABLE dbo.PassiveInvoiceEntryModes
	(
		PassiveInvoiceEntryModeId  INT NOT NULL,
		[Name] VARCHAR(100) NOT NULL,
		
		CONSTRAINT PK_PassiveInvoiceEntryModes PRIMARY KEY CLUSTERED (PassiveInvoiceEntryModeId ASC)
	) ON [PRIMARY]

	INSERT INTO dbo.PassiveInvoiceEntryModes (PassiveInvoiceEntryModeId, [Name]) VALUES
		(1, 'Solare'),
		(2, 'Range');
END
GO
