USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'SetCustomerDocumentConservation')
    DROP PROCEDURE [dbo].[SetCustomerDocumentConservation]
GO

CREATE PROCEDURE [dbo].[SetCustomerDocumentConservation]
(
    @ServiceCustomerDocumentId INT,
    @ConservationStatus INT,
    @PdvId VARCHAR(255),
    @PDAId VARCHAR(255)	
)
AS
BEGIN

    UPDATE ServiceCustomerDocuments
	SET
         ServiceCustomerDocumentConservationStatusId = @ConservationStatus,
         PdvId = @PdvId,
         PDAId = @PDAId,
         ConservationStatusUpdatedDateOnUtc = GETUTCDATE()         
	WHERE ServiceCustomerDocumentId = @ServiceCustomerDocumentId

END