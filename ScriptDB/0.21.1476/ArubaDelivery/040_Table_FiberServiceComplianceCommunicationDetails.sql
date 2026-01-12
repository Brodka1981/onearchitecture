USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
SET ANSI_PADDING ON
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'dbo.FiberServiceComplianceCommunicationDetails') AND type = N'U')
BEGIN

	CREATE TABLE dbo.FiberServiceComplianceCommunicationDetails
	(
		FiberServiceComplianceCommunicationDetailId INT IDENTITY(1,1) NOT NULL,
		FiberServiceComplianceCommunicationId INT NOT NULL,
		FiberServiceComplianceCommunicationDetailStatusId INT NOT NULL,
		SendAtUtc DATETIME NULL,
		SendErrorMessage VARCHAR(MAX) NULL,
		FiberServiceComplianceCommunicationServiceTypeId INT NOT NULL,
		ServiceId INT NOT NULL,
		LineIdentificationCode VARCHAR(50) NULL,
		Login VARCHAR(50) NULL,
		CustomerSurname VARCHAR(255) NULL,
		CustomerName VARCHAR(100) NULL,
		Email VARCHAR(100) NULL,
		Service VARCHAR(150) NULL,
		HasVoice BIT NULL,
		ContractRenewDate DATETIME NULL,
		OrderId INT NULL,
		PeriodFeePriceList DECIMAL(18, 2) NULL,
		PeriodFeePromotion DECIMAL(18, 2) NULL,
		ActivationCost DECIMAL(18, 2) NULL,
		VatRate DECIMAL(18, 2) NULL,
		PaymentPeriod INT NULL,

		CONSTRAINT PK_FiberServiceComplianceCommunicationDetails PRIMARY KEY CLUSTERED (FiberServiceComplianceCommunicationDetailId ASC),
		CONSTRAINT FK_FiberServiceComplianceCommunicationDetails_FiberServiceComplianceCommunicationId FOREIGN KEY (FiberServiceComplianceCommunicationId) REFERENCES FiberServiceComplianceCommunications(FiberServiceComplianceCommunicationId),
		CONSTRAINT FK_FiberServiceComplianceCommunicationDetails_FiberServiceComplianceCommunicationDetailStatusId FOREIGN KEY (FiberServiceComplianceCommunicationDetailStatusId) REFERENCES FiberServiceComplianceCommunicationDetailStatuses(FiberServiceComplianceCommunicationDetailStatusId),
		CONSTRAINT FK_FiberServiceComplianceCommunicationDetails_FiberServiceComplianceCommunicationServiceTypeId FOREIGN KEY (FiberServiceComplianceCommunicationServiceTypeId) REFERENCES FiberServiceComplianceCommunicationServiceTypes(FiberServiceComplianceCommunicationServiceTypeId)
	)

END
GO
