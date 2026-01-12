USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'GetCustomerDocumentByLoginId')
    DROP PROCEDURE [dbo].[GetCustomerDocumentByLoginId]
GO

CREATE PROCEDURE [dbo].[GetCustomerDocumentByLoginId]
(
	@LoginId INT
)
AS
BEGIN
  
    SELECT TOP 1
		ServiceCustomerDocumentId,
		ServiceCustomerDocumentStatusId,
		ServiceCustomerDocumentTypeId,		
		IdentityDocumentNumber,
		IssuingBody,
		IssueDate,
		ExpirationDateOnUtc,
		LoginId,
		RejectionId				
	FROM ServiceCustomerDocuments
	WHERE LoginId = @LoginId AND ServiceCustomerDocumentStatusId <> 1
    ORDER BY ServiceCustomerDocumentId DESC
END