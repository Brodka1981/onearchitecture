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
		ServiceCustomerDocumentId,
		ServiceCustomerDocumentStatusId,
		ExpirationDateOnUtc
	FROM ServiceCustomerDocuments
	WHERE LoginId = @LoginId AND ServiceCustomerDocumentStatusId NOT IN (1,6,7)
    ORDER BY ServiceCustomerDocumentId DESC
    
END