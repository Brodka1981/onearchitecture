USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
SET ANSI_PADDING ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'CreateFiberServiceComplianceCommunicationDetail')
    DROP PROCEDURE [dbo].[CreateFiberServiceComplianceCommunicationDetail]
GO

CREATE PROCEDURE [dbo].[CreateFiberServiceComplianceCommunicationDetail]
(
	@FiberServiceComplianceCommunicationId INT,
    @FiberServiceComplianceCommunicationDetailStatusId INT,
    @FiberServiceComplianceCommunicationServiceTypeId INT,
    @ServiceId INT,
    @LineIdentificationCode VARCHAR(50),
    @Login VARCHAR(50),
    @CustomerSurname VARCHAR(255),
    @CustomerName VARCHAR(100),
    @Email VARCHAR(100),
	@Service VARCHAR(150),
	@HasVoice BIT,
	@ContractRenewDate DATETIME,
	@OrderId INT,
	@PeriodFeePriceList DECIMAL(18, 2),
	@PeriodFeePromotion DECIMAL(18, 2),
    @ActivationCost DECIMAL(18,2),
    @VatRate DECIMAL(18,2),
    @PaymentPeriod INT
)
AS
BEGIN

	INSERT INTO dbo.FiberServiceComplianceCommunicationDetails (FiberServiceComplianceCommunicationId, FiberServiceComplianceCommunicationDetailStatusId,
            FiberServiceComplianceCommunicationServiceTypeId, ServiceId, LineIdentificationCode, Login, CustomerSurname, CustomerName,
            Email, Service, HasVoice, ContractRenewDate, OrderId,
            PeriodFeePriceList, PeriodFeePromotion, ActivationCost, VatRate, PaymentPeriod)
    VALUES (@FiberServiceComplianceCommunicationId, @FiberServiceComplianceCommunicationDetailStatusId,
            @FiberServiceComplianceCommunicationServiceTypeId, @ServiceId, @LineIdentificationCode, @Login, @CustomerSurname, @CustomerName,
            @Email, @Service, @HasVoice, @ContractRenewDate, @OrderId,
            @PeriodFeePriceList, @PeriodFeePromotion, @ActivationCost, @VatRate, @PaymentPeriod)

	DECLARE @FiberServiceComplianceCommunicationDetailId INT;
	SET @FiberServiceComplianceCommunicationDetailId = SCOPE_IDENTITY();
	SELECT @FiberServiceComplianceCommunicationDetailId AS FiberServiceComplianceCommunicationDetailId

END
GO
