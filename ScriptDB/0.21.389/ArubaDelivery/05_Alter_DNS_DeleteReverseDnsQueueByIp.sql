SET XACT_ABORT ON
BEGIN TRAN
  
USE [ArubaDelivery]
GO

IF EXISTS (SELECT TOP 1 1 FROM sys.objects WHERE type = 'P' AND name = 'DNS_DeleteReverseDnsQueueByIp')
	DROP PROCEDURE [dbo].[DNS_DeleteReverseDnsQueueByIp]
GO

CREATE PROCEDURE [dbo].[DNS_DeleteReverseDnsQueueByIp]
	@IP VARCHAR(50)
AS
BEGIN

	DELETE FROM [ReverseDnsQueues]
		  WHERE [IP] = @IP
END
GO

COMMIT TRAN
GO
