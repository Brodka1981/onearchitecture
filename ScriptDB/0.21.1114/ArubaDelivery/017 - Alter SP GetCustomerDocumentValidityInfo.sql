USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'GetCustomerDocumentValidityInfo')
    DROP PROCEDURE [dbo].[GetCustomerDocumentValidityInfo]
GO

CREATE PROCEDURE [dbo].[GetCustomerDocumentValidityInfo]
(
	@CustomerDocumentId INT
)
AS
BEGIN

	SELECT
		SCD.ServiceCustomerDocumentId,
		SCD.ServiceCustomerDocumentStatusId,
		SCD.ExpirationDateOnUtc,
		SCD.ServiceCustomerDocumentMISEStatusId
	FROM ServiceCustomerDocuments SCD
	WHERE SCD.ServiceCustomerDocumentId = @CustomerDocumentId

END