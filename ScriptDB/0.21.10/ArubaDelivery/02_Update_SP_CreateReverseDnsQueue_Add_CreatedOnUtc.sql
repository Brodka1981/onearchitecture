SET XACT_ABORT ON
BEGIN TRAN

USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
SET ANSI_PADDING ON
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'DNS_CreateReverseDnsQueue')
	DROP PROCEDURE dbo.[DNS_CreateReverseDnsQueue]
GO

CREATE PROCEDURE [dbo].[DNS_CreateReverseDnsQueue]
	@Ip VARCHAR(50),
	@Hostnames VARCHAR(1000)	
AS
BEGIN
	INSERT INTO [dbo].[ReverseDnsQueues] (IP, Hostnames, CreatedOnUtc)
	VALUES (@Ip, @Hostnames, GETUTCDATE())
END
GO

COMMIT
GO