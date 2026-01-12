SET XACT_ABORT ON
BEGIN TRAN

USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'DNS_GetReverseDnsQueues')
	DROP PROCEDURE dbo.[DNS_GetReverseDnsQueues]
GO

CREATE PROCEDURE [dbo].[DNS_GetReverseDnsQueues]
AS
BEGIN
	SELECT [IP], [Hostnames]
	FROM [dbo].[ReverseDnsQueues]
END
GO

COMMIT
GO