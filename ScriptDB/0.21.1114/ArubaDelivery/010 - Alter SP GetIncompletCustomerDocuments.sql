USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'GetIncompletCustomerDocuments')
    DROP PROCEDURE [dbo].[GetIncompletCustomerDocuments]
GO

CREATE PROCEDURE [dbo].[GetIncompletCustomerDocuments]
(
	@InactiveInDays INT
)
AS
BEGIN
  
    SELECT 
        T.ServiceCustomerDocumentId
    FROM
        (SELECT
            scd.ServiceCustomerDocumentId,
            (SELECT 
                TOP 1 scdl.EventDateOnUtc 
                FROM ServiceCustomerDocumentLogs scdl 
                WHERE scdl.ServiceCustomerDocumentId = scd.ServiceCustomerDocumentId AND scdl.ServiceCustomerDocumentLogEventTypeId IN (1,5)
                ORDER BY scdl.ServiceCustomerDocumentLogId DESC) as UpdatedOnUtc	
            FROM ServiceCustomerDocuments scd
            WHERE scd.ServiceCustomerDocumentStatusId IN (1,4,5) 
                AND scd.ServiceCustomerDocumentId NOT IN (SELECT ServiceCustomerDocumentId FROM ServiceCustomerDocumentRelatedServices)) as T
        WHERE DATEADD(day,@InactiveInDays,T.UpdatedOnUtc) < GETUTCDATE()

END

