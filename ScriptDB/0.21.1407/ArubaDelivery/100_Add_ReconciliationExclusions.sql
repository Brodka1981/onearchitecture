USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
SET ANSI_PADDING ON
GO

IF NOT EXISTS (SELECT * FROM [dbo].[PassiveInvoiceReconciliationExclusions] WHERE ShortName = 'R3')
	INSERT INTO dbo.PassiveInvoiceReconciliationExclusions (PassiveInvoiceReconciliationExclusionId, ShortName, Description) VALUES
		(3, 'R3', 'Verfica sui sistemi Aruba');

GO
