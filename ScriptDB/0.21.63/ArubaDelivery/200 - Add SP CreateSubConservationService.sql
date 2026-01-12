USE [ArubaDelivery]
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'CreateSubConservationService')
	DROP PROCEDURE [dbo].[CreateSubConservationService]
GO

CREATE PROCEDURE [dbo].[CreateSubConservationService]
	@ServiceId INT,
	@NClasses INT,
	@NGBStorage INT,
	@NUsers INT,
	@NArchives INT,
	@PECAddress VARCHAR(150),
	@UserName VARCHAR(150),
	@Duration INT
AS
BEGIN
	
	insert into SubConservationServices
		(ServiceId, NClasses, NGBStorage, NUsers, NArchives, PECAddress, UserName, Duration)
	values 
		(@ServiceId, @NClasses, @NGBStorage, @NUsers, @NArchives, @PECAddress, @UserName, @Duration)
	
END



