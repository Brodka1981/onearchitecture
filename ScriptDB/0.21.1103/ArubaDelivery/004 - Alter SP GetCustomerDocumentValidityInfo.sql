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
	@LoginId INT,
	@CustomerDocumentId INT,
	@IsMise BIT
)
AS
BEGIN

	WITH CustomerDocumentsCTE AS
	(
		SELECT
			SCD.ServiceCustomerDocumentId,
			SCD.ServiceCustomerDocumentStatusId,
			SCD.ExpirationDateOnUtc,
			CAST(CASE WHEN EXISTS (SELECT 1 FROM ServiceCustomerDocumentFiles SCDF WHERE SCDF.ServiceCustomerDocumentFileTypeId = 2 AND SCDF.ServiceCustomerDocumentId = SCD.ServiceCustomerDocumentId) THEN 1 ELSE 0 END AS BIT) AS IsMise		
		FROM ServiceCustomerDocuments SCD
		WHERE 
			(@LoginId IS NULL OR SCD.LoginId = @LoginId)
			AND (@CustomerDocumentId IS NULL OR SCD.ServiceCustomerDocumentId = @CustomerDocumentId)
			AND SCD.ServiceCustomerDocumentStatusId NOT IN (1, 6, 7)
	)

	SELECT TOP 1
		ServiceCustomerDocumentId,
		ServiceCustomerDocumentStatusId,
		ExpirationDateOnUtc,
		IsMise
	FROM CustomerDocumentsCTE
	WHERE
		@IsMise IS NULL OR @IsMise = IsMise
	ORDER BY ServiceCustomerDocumentId DESC

END