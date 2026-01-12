USE [ArubaDelivery]
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO


IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'GetServiceOrdersToProcess')
	DROP PROCEDURE [dbo].[GetServiceOrdersToProcess]
GO

CREATE PROCEDURE [dbo].[GetServiceOrdersToProcess]
	@serviceId int = NULL,
	@orderId int = NULL,
	@returnValue INT OUT,
      @errorDesc nvarchar(1000) OUT
AS

BEGIN
      IF @serviceId IS NULL AND @orderId IS NULL
      BEGIN		
            SET @errorDesc = 'serviceId or orderId is required. At least one of them must be provided'
            SET @returnValue = -1
            RETURN
      END

      SELECT [ServiceId]
            ,[OrderId]
            ,[InProcessing]
            ,[ProcessingStartedOn]
            ,[Processed]
            ,[ProcessedDate]
            ,[LastPeekedOn]
            ,[PeekedRetries]
            ,[FailedRetries]
            ,[Success]
      FROM ServiceOrdersToProcess
      WHERE (@serviceId is null or [serviceId] = @serviceId)
      and (@orderId is null or [OrderId] = @orderId)

END

SET @returnValue = 1
GO