USE [ArubaDelivery]
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'CreateSpidIdentityService')
	DROP PROCEDURE [dbo].[CreateSpidIdentityService]
GO

CREATE PROCEDURE [dbo].[CreateSpidIdentityService]
	@ServiceId INT,
	@IdentificationTypeCode nvarchar(50),
	@IdentityTypeCode nvarchar(50)
AS
BEGIN
	declare @IdentificationTypeId int 
	select @IdentificationTypeId=Id from SpidIdentificationTypes where Code = @IdentificationTypeCode

	declare @IdentityTypeId int 
	select @IdentityTypeId=Id from SpidIdentityTypes where Code = @IdentityTypeCode

	insert into SpidIdentityServices
		(ServiceId, IdentificationTypeId,IdentityServiceTypeId)
	values 
		(@ServiceId, @IdentificationTypeId,@IdentityTypeId)
	
END



