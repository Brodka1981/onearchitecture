SET XACT_ABORT ON
BEGIN TRAN
  
USE [ArubaDelivery]
GO

IF EXISTS (SELECT TOP 1 1 FROM sys.objects WHERE type = 'P' AND name = 'DNS_GetReverseDnsQueues')
	DROP PROCEDURE [dbo].[DNS_GetReverseDnsQueues]
GO

CREATE PROCEDURE [dbo].[DNS_GetReverseDnsQueues]
AS
BEGIN

	SELECT [IP]
		  ,[Hostnames]
		  ,[CreatedOnUtc]
		  ,[ToInsert]
		  ,[ModifiedOnUtc]
	  FROM [ReverseDnsQueues]
END
GO

COMMIT TRAN
GO
