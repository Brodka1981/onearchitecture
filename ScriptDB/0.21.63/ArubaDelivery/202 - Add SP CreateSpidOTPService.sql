USE [ArubaDelivery]
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'CreateSpidOTPService')
	DROP PROCEDURE [dbo].[CreateSpidOTPService]
GO

CREATE PROCEDURE [dbo].[CreateSpidOTPService]
	@ServiceId INT,
	@OTPTypeProductCode nvarchar(50),
	@Duration INT,
	@Quantity INT
AS
BEGIN
	
	declare @OTPServiceTypeId int
	select @OTPServiceTypeId = Id from SpidOTPTypes where Code = @OTPTypeProductCode
	 
	insert into SpidOTPServices
		(ServiceId, OTPServiceTypeId, Duration, Quantity)
	values 
		(@ServiceId, @OTPServiceTypeId, @Duration, @Quantity)
	
END



