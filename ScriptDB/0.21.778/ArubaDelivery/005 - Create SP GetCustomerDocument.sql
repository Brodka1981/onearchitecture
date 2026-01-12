USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'GetCustomerDocument')
    DROP PROCEDURE [dbo].[GetCustomerDocument]
GO

CREATE PROCEDURE [dbo].[GetCustomerDocument]
(
	@LoginId INT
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
		ExpirationDateOnUtc		
	FROM ServiceCustomerDocument
	WHERE LoginId = @LoginId AND (ServiceCustomerDocumentStatusId = 2 OR ServiceCustomerDocumentStatusId = 3)

END