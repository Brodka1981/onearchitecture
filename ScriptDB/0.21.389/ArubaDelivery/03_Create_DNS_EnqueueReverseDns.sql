SET XACT_ABORT ON
BEGIN TRAN
  
USE [ArubaDelivery]
GO

IF EXISTS (SELECT TOP 1 1 FROM sys.objects WHERE type = 'P' AND name = 'DNS_EnqueueReverseDns')
	DROP PROCEDURE [dbo].[DNS_EnqueueReverseDns]
GO

CREATE PROCEDURE [dbo].[DNS_EnqueueReverseDns]
	@IP VARCHAR(50),
	@Hostnames VARCHAR(1000) = NULL
AS
BEGIN

 INSERT INTO [ReverseDnsQueues]
			([IP]
			,[Hostnames]
			,[CreatedOnUtc]
			,[ToInsert]
			,[ModifiedOnUtc])
		VALUES
			(@IP
			,@Hostnames
			,GETUTCDATE()
			,1
			,NULL)
END
GO

COMMIT TRAN
GO
