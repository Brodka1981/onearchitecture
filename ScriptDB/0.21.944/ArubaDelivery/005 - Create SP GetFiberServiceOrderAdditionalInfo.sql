USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'GetFiberServiceOrderAdditionalInfo')
    DROP PROCEDURE [dbo].[GetFiberServiceOrderAdditionalInfo]
GO

CREATE PROCEDURE [dbo].[GetFiberServiceOrderAdditionalInfo]
(
	@OrderAdditionalInfoId INT
)
AS
BEGIN
  
    SELECT 
        OrderId,
		IsPaid,
		PaidOnUtc,
		CreatedOnUtc
	FROM FiberServiceOrderAdditionalInfo
	WHERE FiberServiceOrderAdditionalInfoId = @OrderAdditionalInfoId
    
END