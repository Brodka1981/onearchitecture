USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'GetCustomerDocumentByPdaId')
    DROP PROCEDURE [dbo].[GetCustomerDocumentByPdaId]
GO

CREATE PROCEDURE [dbo].[GetCustomerDocumentByPdaId]
(
	@PdaId varchar(255)
)
AS
BEGIN
  
    SELECT
		scd.ServiceCustomerDocumentId,
		scd.ServiceCustomerDocumentStatusId,
		scd.ServiceCustomerDocumentTypeId,	
		(SELECT TOP 1 scdl.Username FROM ServiceCustomerDocumentLogs scdl WHERE scdl.ServiceCustomerDocumentId = scd.ServiceCustomerDocumentId AND scdl.ServiceCustomerDocumentLogEventTypeId = 1 ORDER BY scdl.ServiceCustomerDocumentLogId DESC) as Username,
		scd.[Name],
		scd.Surname,	
		scd.IdentityDocumentNumber,
		scd.IssuingBody,
		scd.IssueDate,
		scd.ExpirationDateOnUtc,		
		scd.LoginId,
		scd.RejectionId,
		(SELECT TOP 1 scdl.EventDateOnUtc FROM ServiceCustomerDocumentLogs scdl WHERE scdl.ServiceCustomerDocumentId = scd.ServiceCustomerDocumentId AND scdl.ServiceCustomerDocumentLogEventTypeId = 1 ORDER BY scdl.ServiceCustomerDocumentLogId DESC) as UploadDateOnUtc,
		(SELECT TOP 1 scdl.EventDateOnUtc FROM ServiceCustomerDocumentLogs scdl WHERE scdl.ServiceCustomerDocumentId = scd.ServiceCustomerDocumentId AND scdl.ServiceCustomerDocumentLogEventTypeId = 5 ORDER BY scdl.ServiceCustomerDocumentLogId DESC) as ValidationDateOnUtc,
        scd.ServiceCustomerDocumentConservationStatusId,
        scd.PdaId,
        scd.PdvId,
        scd.ConservationStatusUpdatedDateOnUtc

	FROM ServiceCustomerDocuments scd
	WHERE scd.PdaId = @PdaId

END