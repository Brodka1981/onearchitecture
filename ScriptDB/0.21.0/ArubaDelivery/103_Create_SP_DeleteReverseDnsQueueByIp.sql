SET XACT_ABORT ON
BEGIN TRAN

USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'DNS_DeleteReverseDnsQueueByIp')
	DROP PROCEDURE dbo.[DNS_DeleteReverseDnsQueueByIp]
GO

CREATE PROCEDURE [dbo].[DNS_DeleteReverseDnsQueueByIp]
	@Ip VARCHAR(50)
AS
BEGIN
	DELETE FROM [dbo].[ReverseDnsQueues]
	WHERE IP = @Ip
END
GO

COMMIT
GO