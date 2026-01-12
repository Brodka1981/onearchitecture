USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
SET ANSI_PADDING ON
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'dbo.PassiveInvoiceProviders') AND type = N'U')
BEGIN

	CREATE TABLE dbo.PassiveInvoiceProviders
	(
		PassiveInvoiceProviderId INT NOT NULL,
		[Name] VARCHAR(100) NOT NULL,
        FiberServiceProviderId INT NULL
		
		CONSTRAINT PK_PassiveInvoiceProviders PRIMARY KEY CLUSTERED (PassiveInvoiceProviderId ASC),
		CONSTRAINT FK_PassiveInvoiceProviders_FiberServiceProviderId FOREIGN KEY (FiberServiceProviderId) REFERENCES FiberServiceProviders(FiberServiceProviderId) ON UPDATE CASCADE ON DELETE NO ACTION,
	) ON [PRIMARY]

	INSERT INTO dbo.PassiveInvoiceProviders (PassiveInvoiceProviderId, [Name], FiberServiceProviderId) VALUES
		(1, 'Open Fiber', 1),
		(2, 'Fastweb', 2),
		(3, 'MessageNet', NULL);

END
GO