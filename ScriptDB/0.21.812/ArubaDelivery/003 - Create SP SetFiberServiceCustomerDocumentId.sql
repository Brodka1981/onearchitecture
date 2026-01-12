USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'SetFiberServiceCustomerDocumentId')
    DROP PROCEDURE [dbo].[SetFiberServiceCustomerDocumentId]
GO

CREATE PROCEDURE [dbo].[SetFiberServiceCustomerDocumentId]
(
    @ServiceId INT,
    @CustomerDocumentId INT
)
AS
BEGIN
  
    UPDATE FiberServices
    SET ServiceCustomerDocumentId = @CustomerDocumentId
    WHERE ServiceId = @ServiceId
    
END