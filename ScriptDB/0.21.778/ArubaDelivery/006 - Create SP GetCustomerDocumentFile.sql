USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'GetCustomerDocumentFile')
    DROP PROCEDURE [dbo].[GetCustomerDocumentFile]
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'GetCustomerDocumentFiles')
    DROP PROCEDURE [dbo].[GetCustomerDocumentFiles]
GO

CREATE PROCEDURE [dbo].[GetCustomerDocumentFiles]
(
	@ServiceCustomerDocumentId INT
)
AS
BEGIN

    SELECT
        ServiceCustomerDocumentFileId,
		SourceFileName,
		RepositoryFileName		
	FROM ServiceCustomerDocumentFiles
	WHERE ServiceCustomerDocumentId = @ServiceCustomerDocumentId

END