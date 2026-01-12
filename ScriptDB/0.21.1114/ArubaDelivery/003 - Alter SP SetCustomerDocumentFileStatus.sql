USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'SetCustomerDocumentFileStatus')
    DROP PROCEDURE [dbo].[SetCustomerDocumentFileStatus]
GO

CREATE PROCEDURE [dbo].[SetCustomerDocumentFileStatus]
(
    @ServiceCustomerDocumentFileId INT,
    @StatusId INT,
    @ServiceCustomerDocumentValidationRejectionId INT = NULL
)
AS
BEGIN

    UPDATE ServiceCustomerDocumentFiles
	SET
         ServiceCustomerDocumentFileStatusId = @StatusId,
         ModifiedOnUtc = GETDATE(),
         ServiceCustomerDocumentValidationRejectionId = @ServiceCustomerDocumentValidationRejectionId
	WHERE ServiceCustomerDocumentFileId = @ServiceCustomerDocumentFileId

END