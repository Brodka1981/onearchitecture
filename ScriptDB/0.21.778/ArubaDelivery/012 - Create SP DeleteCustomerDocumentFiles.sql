USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'DeleteCustomerDocumentFiles')
    DROP PROCEDURE [dbo].[DeleteCustomerDocumentFiles]
GO

CREATE PROCEDURE [dbo].[DeleteCustomerDocumentFiles]
(
    @ServiceCustomerDocumentId INT
)
AS
BEGIN

    DELETE FROM ServiceCustomerDocumentFiles WHERE ServiceCustomerDocumentId = @ServiceCustomerDocumentId

END