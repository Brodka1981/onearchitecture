USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'GetInactiveCustomerDocuments')
    DROP PROCEDURE [dbo].[GetInactiveCustomerDocuments]
GO


CREATE PROCEDURE [dbo].[GetInactiveCustomerDocuments]
(
	@InactiveInDays INT
)
AS
BEGIN
  
    SELECT distinct
		scd.ServiceCustomerDocumentId,
		scd.ServiceCustomerDocumentConservationStatusId,
        scd.PdaId,
        scd.PdvId,
        scd.ConservationStatusUpdatedDateOnUtc,
		scdrs.ServiceId,
		scdrs.ServiceTypeId
	FROM ServiceCustomerDocumentRelatedServices scdrs
        INNER JOIN ServiceCustomerDocuments scd ON scd.ServiceCustomerDocumentId = scdrs.ServiceCustomerDocumentId
	where scd.ServiceCustomerDocumentConservationStatusId = 5 AND scdrs.Active = 0 AND DATEADD(day,@InactiveInDays,scdrs.UpdatedOnUtc) < GETUTCDATE()
       AND scdrs.ServiceCustomerDocumentId NOT IN (
            SELECT scdrsA.ServiceCustomerDocumentId from ServiceCustomerDocumentRelatedServices scdrsA
            WHERE scdrsA.Active = 1 OR (scdrsA.Active = 0 AND DATEADD(day,@InactiveInDays,scdrsA.UpdatedOnUtc) > GETUTCDATE())
            )

END

