USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'SetCustomerDocumentMISEStatus')
    DROP PROCEDURE [dbo].[SetCustomerDocumentMISEStatus]
GO
CREATE PROCEDURE [dbo].[SetCustomerDocumentMISEStatus]
(
    @ServiceCustomerDocumentId INT,
    @MISEStatusId INT	
)
AS
BEGIN

    UPDATE ServiceCustomerDocuments
	SET
         ServiceCustomerDocumentMISEStatusId = @MISEStatusId
	WHERE ServiceCustomerDocumentId = @ServiceCustomerDocumentId

END