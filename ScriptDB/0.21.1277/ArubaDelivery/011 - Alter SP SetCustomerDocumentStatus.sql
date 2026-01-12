USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'SetCustomerDocumentStatus')
    DROP PROCEDURE [dbo].[SetCustomerDocumentStatus]
GO

CREATE PROCEDURE [dbo].[SetCustomerDocumentStatus]
(
    @ServiceCustomerDocumentId INT,
    @StatusId INT,
    @RejectionId INT,
    @ModifiedOnUtc DATETIME = null	
)
AS
BEGIN
    Set @ModifiedOnUtc = IsNull(@ModifiedOnUtc, GETUTCDATE());
    UPDATE ServiceCustomerDocuments
	SET
         ServiceCustomerDocumentStatusId = @StatusId,
         RejectionId = @RejectionId,
         ModifiedOnUtc = @ModifiedOnUtc
	WHERE ServiceCustomerDocumentId = @ServiceCustomerDocumentId

    ---modification by user
    IF @StatusId = 3 OR @StatusId = 4
    BEGIN
        UPDATE ServiceCustomerDocuments
        SET
            ValidatedOnUtc = @ModifiedOnUtc         
        WHERE ServiceCustomerDocumentId = @ServiceCustomerDocumentId
    END

END