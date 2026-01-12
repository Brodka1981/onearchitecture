USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'GetCustomerDocumentFiles')
    DROP PROCEDURE [dbo].[GetCustomerDocumentFiles]
GO

CREATE PROCEDURE [dbo].[GetCustomerDocumentFiles]
(
	@ServiceCustomerDocumentId INT = null,
	@StatusIds VARCHAR(MAX) = NULL
)
AS
BEGIN

	DECLARE @FilesStatuses TABLE
    (
      StatusId INT
    )
    INSERT INTO @FilesStatuses (StatusId) (SELECT * FROM [dbo].[fn_SplitString](@StatusIds, ','))


    SELECT
        scdf.ServiceCustomerDocumentFileId,
		scdf.ServiceCustomerDocumentId,
		scdf.SourceFileName,
		scdf.RepositoryFileName,
		scdf.ServiceCustomerDocumentFileStatusId,
		scdf.ServiceCustomerDocumentFileTypeId,
        scdf.ServiceCustomerDocumentValidationRejectionId,
		scdf.ModifiedOnUtc		
	FROM ServiceCustomerDocumentFiles scdf
	WHERE (@ServiceCustomerDocumentId IS NULL OR ServiceCustomerDocumentId = @ServiceCustomerDocumentId)
	AND (@StatusIds IS NULL OR scdf.ServiceCustomerDocumentFileStatusId IN (SELECT StatusId FROM @FilesStatuses))

END