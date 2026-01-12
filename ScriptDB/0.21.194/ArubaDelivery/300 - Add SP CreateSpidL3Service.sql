USE [ArubaDelivery]
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'CreateSpidL3Service')
	DROP PROCEDURE [dbo].[CreateSpidL3Service]
GO

CREATE PROCEDURE [dbo].[CreateSpidL3Service]
	@ServiceId INT,
	@L3TypeProductCode nvarchar(50),
	@Duration INT,
	@Quantity INT
AS
BEGIN
	
	declare @L3ServiceTypeId int
	select @L3ServiceTypeId = Id from SpidL3Types where Code = @L3TypeProductCode
	 
	insert into SpidL3Services
		(ServiceId, L3ServiceTypeId, Duration, Quantity)
	values 
		(@ServiceId, @L3ServiceTypeId, @Duration, @Quantity)
	
END



