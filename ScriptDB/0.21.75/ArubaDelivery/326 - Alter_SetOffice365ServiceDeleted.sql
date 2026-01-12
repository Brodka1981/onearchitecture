USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'SetOffice365ServiceDeleted')
   EXEC('CREATE PROCEDURE SetOffice365ServiceDeleted AS BEGIN SET NOCOUNT ON; END')
GO

ALTER PROCEDURE [dbo].[SetOffice365ServiceDeleted]
AS
BEGIN
	
	UPDATE Services 
	   SET ServiceStatusID = 10, DeletedOnUtc = GETUTCDATE()
	 WHERE ProvisioningTypeID = 3 
	   AND DATEDIFF(DAY,SuspendedOnUtc,GETUTCDATE()) >= 75
	   AND ServiceStatusID = 4
	
END

