USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
SET ANSI_PADDING ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'GetFiberServiceComplianceCommunicationDetails')
    DROP PROCEDURE [dbo].[GetFiberServiceComplianceCommunicationDetails]
GO

CREATE PROCEDURE [dbo].[GetFiberServiceComplianceCommunicationDetails]
(
    @FiberServiceComplianceCommunicationId INT,
	@FiberServiceComplianceCommunicationDetailStatusId INT = NULL
)
AS
BEGIN

	SELECT
        FSCCD.FiberServiceComplianceCommunicationDetailId,
        FSCCD.FiberServiceComplianceCommunicationId,
        FSCCD.FiberServiceComplianceCommunicationDetailStatusId,
        FSCCD.SendAtUtc,
        FSCCD.SendErrorMessage,
        FSCCD.FiberServiceComplianceCommunicationServiceTypeId,
        FSCCD.ServiceId,
        FSCCD.LineIdentificationCode,
        FSCCD.Login,
        FSCCD.CustomerSurname,
        FSCCD.CustomerName,
        FSCCD.Email,
        FSCCD.Service,
        FSCCD.HasVoice,
        FSCCD.ContractRenewDate,
        FSCCD.OrderId,
        FSCCD.PeriodFeePriceList,
        FSCCD.PeriodFeePromotion,
        FSCCD.ActivationCost,
        FSCCD.VatRate,
        FSCCD.PaymentPeriod

    FROM FiberServiceComplianceCommunicationDetails FSCCD

    WHERE 1 = 1 AND
        FSCCD.FiberServiceComplianceCommunicationId = @FiberServiceComplianceCommunicationId AND
        (@FiberServiceComplianceCommunicationDetailStatusId IS NULL OR FSCCD.FiberServiceComplianceCommunicationDetailStatusId = @FiberServiceComplianceCommunicationDetailStatusId)

END
GO
