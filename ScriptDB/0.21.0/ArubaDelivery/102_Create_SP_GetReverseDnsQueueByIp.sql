SET XACT_ABORT ON
BEGIN TRAN

USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'DNS_GetReverseDnsQueueByIp')
	DROP PROCEDURE dbo.[DNS_GetReverseDnsQueueByIp]
GO

CREATE PROCEDURE [dbo].[DNS_GetReverseDnsQueueByIp]
	@Ip VARCHAR(50)
AS
BEGIN
	SELECT TOP 1 [IP], [Hostnames]
	FROM [dbo].[ReverseDnsQueues]
	WHERE IP = @Ip
END
GO

COMMIT
GO