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
	WHERE ServiceCustomerDocumentId = @CustomerDocumentId

END