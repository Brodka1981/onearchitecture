SET XACT_ABORT ON
BEGIN TRAN
  
USE [ArubaDelivery]
GO

IF EXISTS (SELECT TOP 1 1 FROM sys.objects WHERE type = 'P' AND name = 'DNS_GetReverseDnsQueueByIp')
	DROP PROCEDURE [dbo].[DNS_GetReverseDnsQueueByIp]
GO

CREATE PROCEDURE [dbo].[DNS_GetReverseDnsQueueByIp]
	@IP VARCHAR(50)
AS
BEGIN

	SELECT [IP]
		  ,[Hostnames]
		  ,[CreatedOnUtc]
		  ,[ToInsert]
		  ,[ModifiedOnUtc]
	  FROM [ReverseDnsQueues]
	 WHERE [IP] = @IP
END
GO

COMMIT TRAN
GO
