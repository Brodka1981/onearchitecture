SET XACT_ABORT ON
BEGIN TRAN
  
USE [ArubaDelivery]
GO

IF EXISTS (SELECT TOP 1 1 FROM sys.objects WHERE type = 'P' AND name = 'DNS_SetInsertedReverseDns')
	DROP PROCEDURE [dbo].[DNS_SetInsertedReverseDns]
GO

CREATE PROCEDURE [dbo].[DNS_SetInsertedReverseDns]
	@IP VARCHAR(50)
AS
BEGIN
		
	UPDATE [ReverseDnsQueues]
	   SET [ToInsert] = 0
		  ,[ModifiedOnUtc] = GETUTCDATE()
	 WHERE [IP] = @IP
END
GO

COMMIT TRAN
GO
