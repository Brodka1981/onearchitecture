SET XACT_ABORT ON
BEGIN TRAN

USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetServiceByID')
	DROP PROCEDURE dbo.GetServiceByID
GO

CREATE PROCEDURE [dbo].GetServiceByID
	@ServiceID int
AS
BEGIN
	select Services.* 
	from Services
	where ServiceID = @ServiceID 
END

GO
COMMIT