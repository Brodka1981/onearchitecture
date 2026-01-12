USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'SetFiberServiceContractEndDate')
    DROP PROCEDURE [dbo].[SetFiberServiceContractEndDate]
GO

CREATE PROCEDURE [dbo].[SetFiberServiceContractEndDate]
(
    @ServiceId INT,
    @ContractEndDate DATETIME
)
AS
BEGIN

    UPDATE FiberServices
    SET ContractEndDate = @ContractEndDate
    WHERE ServiceId = @ServiceId
 
END