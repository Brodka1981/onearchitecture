USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
SET ANSI_PADDING ON
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'dbo.PassiveInvoiceCheckCriteriaValues') AND type = N'U')
BEGIN
	CREATE TABLE dbo.PassiveInvoiceCheckCriteriaValues
	(
		PassiveInvoiceCheckCriteriaValueId INT NOT NULL,
		Name VARCHAR(100) NOT NULL,

		CONSTRAINT PK_PassiveInvoiceCheckCriteriaValues PRIMARY KEY CLUSTERED (PassiveInvoiceCheckCriteriaValueId ASC),
	) ON [PRIMARY]

	INSERT INTO dbo.PassiveInvoiceCheckCriteriaValues (PassiveInvoiceCheckCriteriaValueId, Name) VALUES
		(1, 'Nuova linea'),
		(2, 'Migrazione in ingresso'),
		(3, 'Upload 500Mbps'),
		(4, 'Profilo 2500/500 Mbps'),
		(5, 'Profilo 2500/500 Mbps in aree bianche'),
		(6, 'Upload 1000Mbps'),
		(7, 'Profilo 2500/1000 Mbps'),
		(8, 'Noleggio CPE'),
		(9, 'Voice over IP (VOIP)'),
		(10, 'Migrazione Kit'),
		(11, 'Disattivazione');
END
GO
