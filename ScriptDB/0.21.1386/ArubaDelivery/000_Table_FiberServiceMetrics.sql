USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
SET ANSI_PADDING ON
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'dbo.FiberServiceMetrics') AND type = N'U')
BEGIN

	CREATE TABLE dbo.FiberServiceMetrics
	(
		ServiceId INT NOT NULL,
		ArubaActivationRequestDate DATETIME NULL,
        ArubaActivationCompleteDate DATETIME NULL,
		ProviderActivationRequestDate DATETIME NULL,
		ProviderActivationCompleteDate DATETIME NULL,
		AgreedActivationCompleteDate DATETIME NULL,
		ProviderActivationDurationDays INT NULL,
		ArubaActivationDurationDays INT NULL,
		ProviderActivationDelayDays INT NULL,
		ArubaActivationDelayDays INT NULL,
		LastUpdateDateUtc DATETIME NULL,
		IsFinalized BIT NOT NULL DEFAULT 0,
		Errors VARCHAR(MAX) NULL,
		
		CONSTRAINT PK_FiberServiceMetrics_ServiceId PRIMARY KEY CLUSTERED (ServiceId ASC),
		CONSTRAINT FK_FiberServiceMetrics_FiberServices FOREIGN KEY (ServiceId) REFERENCES FiberServices(ServiceId) ON UPDATE NO ACTION ON DELETE NO ACTION,
	) ON [PRIMARY]

END
GO
