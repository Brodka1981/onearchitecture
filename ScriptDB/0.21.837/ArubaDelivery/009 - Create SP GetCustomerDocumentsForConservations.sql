USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'GetCustomerDocumentsForConservations')
    DROP PROCEDURE [dbo].[GetCustomerDocumentsForConservations]
GO


CREATE PROCEDURE [dbo].[GetCustomerDocumentsForConservations]
AS
BEGIN
  
    SELECT DISTINCT
        scd.ServiceCustomerDocumentId,
        scd.ServiceCustomerDocumentStatusId,
		scd.ServiceCustomerDocumentTypeId,
        scd.ServiceCustomerDocumentConservationStatusId,
  	    (SELECT TOP 1 Username FROM ServiceCustomerDocumentLogs WHERE ServiceCustomerDocumentId = scd.ServiceCustomerDocumentId AND ServiceCustomerDocumentLogEventTypeId = 1 ORDER BY ServiceCustomerDocumentLogId DESC) as Username,
        scd.Name,
        scd.Surname,
        scd.ExpirationDateOnUtc,
        scd.IdentityDocumentNumber
	FROM ServiceCustomerDocuments scd		
	    INNER JOIN ServiceCustomerDocumentRelatedServices scdrs on scd.ServiceCustomerDocumentId = scdrs.ServiceCustomerDocumentId
		WHERE   
        scd.ServiceCustomerDocumentStatusId = 3 
		AND scd.ServiceCustomerDocumentConservationStatusId IN (2,4) 
		AND scdrs.Active = 1
		AND scd.ServiceCustomerDocumentId NOT IN (
			SELECT scdrs1.ServiceCustomerDocumentId 
			FROM ServiceCustomerDocumentRelatedServices scdrs1 
			WHERE scd.ServiceCustomerDocumentId = scdrs1.ServiceCustomerDocumentId AND scdrs1.Active = 0 )
END

