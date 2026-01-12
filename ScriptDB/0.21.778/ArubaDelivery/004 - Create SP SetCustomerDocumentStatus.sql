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
    @RejectionId INT	
)
AS
BEGIN

    UPDATE ServiceCustomerDocuments
	SET
         ServiceCustomerDocumentStatusId = @StatusId,
         RejectionId = @RejectionId         
	WHERE ServiceCustomerDocumentId = @ServiceCustomerDocumentId

END