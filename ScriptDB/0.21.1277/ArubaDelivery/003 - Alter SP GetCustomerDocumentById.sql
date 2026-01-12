USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'GetCustomerDocumentById')
    DROP PROCEDURE [dbo].[GetCustomerDocumentById]
GO

CREATE PROCEDURE [dbo].[GetCustomerDocumentById]
(
	@CustomerDocumentId INT
)
AS
BEGIN
  
    SELECT
		scd.ServiceCustomerDocumentId,
		scd.ServiceCustomerDocumentStatusId,
		scd.ServiceCustomerDocumentTypeId,	
		scd.Login as Username,
		scd.[Name],
		scd.Surname,	
		scd.IdentityDocumentNumber,
		scd.IssuingBody,
		scd.IssueDate,
		scd.ExpirationDateOnUtc,		
		scd.LoginId,
		scd.RejectionId,
		scd.CreatedOnUtc as UploadDateOnUtc,
		scd.ValidatedOnUtc as ValidationDateOnUtc,
        scd.ServiceCustomerDocumentConservationStatusId,
		scd.ServiceCustomerDocumentMISEStatusId,
        scd.PdaId,
        scd.PdvId,
        scd.ConservationStatusUpdatedDateOnUtc,
		(SELECT TOP 1 scdl.Note FROM ServiceCustomerDocumentLogs scdl WHERE scdl.ServiceCustomerDocumentId = scd.ServiceCustomerDocumentId AND scdl.ServiceCustomerDocumentLogEventTypeId = 5 ORDER BY scdl.ServiceCustomerDocumentLogId DESC) as LastChangeStatusNote						
	FROM ServiceCustomerDocuments scd
	WHERE scd.ServiceCustomerDocumentId = @CustomerDocumentId

END