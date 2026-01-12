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
	@LoginId INT
)
AS
BEGIN
  
    SELECT TOP 1
		scd.ServiceCustomerDocumentId,
		scd.ServiceCustomerDocumentStatusId,
		scd.ExpirationDateOnUtc,
		CAST(CASE WHEN EXISTS (SELECT 1 FROM ServiceCustomerDocumentFiles scdf WHERE scdf.ServiceCustomerDocumentFileTypeId = 2 AND scdf.ServiceCustomerDocumentId = scd.ServiceCustomerDocumentId)
			THEN 1 
			ELSE 0
		END AS BIT) AS IsMISE		
	FROM ServiceCustomerDocuments scd
	WHERE scd.LoginId = @LoginId AND scd.ServiceCustomerDocumentStatusId NOT IN (1,6,7)
    ORDER BY scd.ServiceCustomerDocumentId DESC
    
END