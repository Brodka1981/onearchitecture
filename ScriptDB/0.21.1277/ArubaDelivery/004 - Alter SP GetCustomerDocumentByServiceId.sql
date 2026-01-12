USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'GetCustomerDocumentByServiceId')
    DROP PROCEDURE [dbo].[GetCustomerDocumentByServiceId]
GO

CREATE PROCEDURE [dbo].[GetCustomerDocumentByServiceId]
(
	@ServiceId INT,
	@ServiceType INT
)
AS
BEGIN
  
    SELECT TOP 1
		scd.ServiceCustomerDocumentId,
		scd.ServiceCustomerDocumentStatusId,
		scd.ServiceCustomerDocumentTypeId,
		scd.Login as Username,
		scd.Name,
		scd.Surname,		
		scd.IdentityDocumentNumber,
		scd.IssuingBody,
		scd.IssueDate,
		scd.ExpirationDateOnUtc,
		scd.LoginId,
		scd.CreatedOnUtc as UploadDateOnUtc,
		scd.ValidatedOnUtc as ValidationDateOnUtc,
        scd.ServiceCustomerDocumentConservationStatusId,
		scd.ServiceCustomerDocumentMISEStatusId,
        scd.PdaId,
        scd.PdvId,
        scd.ConservationStatusUpdatedDateOnUtc,
		(SELECT TOP 1 scdl.Note FROM ServiceCustomerDocumentLogs scdl WHERE scdl.ServiceCustomerDocumentId = scd.ServiceCustomerDocumentId AND scdl.ServiceCustomerDocumentLogEventTypeId = 5 ORDER BY scdl.ServiceCustomerDocumentLogId DESC) as LastChangeStatusNote				
	FROM ServiceCustomerDocuments scd
	INNER JOIN ServiceCustomerDocumentRelatedServices scdrs on scd.ServiceCustomerDocumentId = scdrs.ServiceCustomerDocumentId
	WHERE scdrs.ServiceId = @ServiceId AND scdrs.ServiceTypeId = @ServiceType
    ORDER BY scd.ServiceCustomerDocumentId DESC
END