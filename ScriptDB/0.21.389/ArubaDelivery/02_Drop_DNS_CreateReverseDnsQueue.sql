SET XACT_ABORT ON
BEGIN TRAN
  
USE [ArubaDelivery]
GO

IF EXISTS (SELECT TOP 1 1 FROM sys.objects WHERE type = 'P' AND name = 'DNS_CreateReverseDnsQueue')
	DROP PROCEDURE [dbo].[DNS_CreateReverseDnsQueue]
GO

COMMIT TRAN
GO
