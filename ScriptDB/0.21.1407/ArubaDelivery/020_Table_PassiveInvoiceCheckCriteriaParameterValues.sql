USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
SET ANSI_PADDING ON
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'dbo.PassiveInvoiceCheckCriteriaParameterValues') AND type = N'U')
BEGIN
	CREATE TABLE dbo.PassiveInvoiceCheckCriteriaParameterValues
	(
		PassiveInvoiceCheckCriteriaParameterValueId INT NOT NULL,
		PassiveInvoiceCheckCriteriaParameterId INT NOT NULL,
		PassiveInvoiceCheckCriteriaValueId INT NOT NULL,

		CONSTRAINT PK_PassiveInvoiceCheckCriteriaParameterValues PRIMARY KEY CLUSTERED (PassiveInvoiceCheckCriteriaParameterValueId ASC),
		CONSTRAINT FK_PassiveInvoiceCheckCriteriaParameterValues_PassiveInvoiceCheckCriteriaParameterId FOREIGN KEY (PassiveInvoiceCheckCriteriaParameterId) REFERENCES PassiveInvoiceCheckCriteriaParameters(PassiveInvoiceCheckCriteriaParameterId) ON UPDATE CASCADE ON DELETE NO ACTION,
		CONSTRAINT FK_PassiveInvoiceCheckCriteriaParameterValues_PassiveInvoiceCheckCriteriaValueId FOREIGN KEY (PassiveInvoiceCheckCriteriaValueId) REFERENCES PassiveInvoiceCheckCriteriaValues(PassiveInvoiceCheckCriteriaValueId) ON UPDATE CASCADE ON DELETE NO ACTION,
	) ON [PRIMARY]

	DECLARE @Value_NuovaLinea INT = 1;
	DECLARE @Value_Migrazione INT = 2;
	DECLARE @Value_Voice INT = 9;
	DECLARE @Value_MigrazioneKit INT = 10;
	DECLARE @Value_Disattivazione INT = 11;

	INSERT INTO dbo.PassiveInvoiceCheckCriteriaParameterValues (PassiveInvoiceCheckCriteriaParameterValueId, PassiveInvoiceCheckCriteriaParameterId, PassiveInvoiceCheckCriteriaValueId) VALUES
		(1, 4, @Value_NuovaLinea),
		(2, 4, @Value_Migrazione),
		(3, 5, @Value_NuovaLinea),
		(4, 5, @Value_Migrazione),
		(5, 6, @Value_NuovaLinea),
		(6, 6, @Value_Migrazione),
		(7, 7, 3), -- Upload
		(8, 7, 4),
		(9, 7, 5),
		(10, 7, 6),
		(11, 7, 7),
		(12, 7, 8), -- CPE
		(13, 8, 3), -- Upload
		(14, 8, 4),
		(15, 8, 5),
		(16, 8, 6),
		(17, 8, 7),
		(18, 8, 8), -- CPE
		(19, 9, @Value_Voice),
		(20, 10, @Value_MigrazioneKit),
		(21, 10, @Value_Disattivazione),
		(22, 11, @Value_Disattivazione),
		(23, 12, @Value_Disattivazione);
END
GO
