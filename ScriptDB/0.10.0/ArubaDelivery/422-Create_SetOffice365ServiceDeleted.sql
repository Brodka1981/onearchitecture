USE [ArubaDelivery]
GO

/****** Object:  StoredProcedure [dbo].[SetServiceExpiredDate]    Script Date: 04/08/2015 10:00:03 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'SetOffice365ServiceDeleted')
	DROP PROCEDURE dbo.[SetOffice365ServiceDeleted]
GO

create procedure dbo.SetOffice365ServiceDeleted
AS
BEGIN
	Update Services 
	set ServiceStatusID = 6, DeactivatedOnUtc = GETUTCDATE()
	where 
	ProvisioningTypeID = 3 
	AND DATEDIFF(DAY,SuspendedOnUtc,GETUTCDATE()) >= 30
	AND ServiceStatusID = 4
	
	Update Services 
	set ServiceStatusID = 10
	where 
	ProvisioningTypeID = 3 
	AND DATEDIFF(DAY,DeactivatedOnUtc,GETUTCDATE()) >= 60
	AND ServiceStatusID = 6
	
END


