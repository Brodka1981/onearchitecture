use ArubaDelivery

declare @ClassOfServiceName varchar(50) = 'Spid'
declare @ClassOfServiceId int = 25

declare @ProvisioningTypeName varchar(50) = 'Spid'
declare @ProvisioningTypeId int = 12

declare @SpidIdentificationTypeId int
declare @SpidIdentificationTypeCode nvarchar(50)
declare @SpidIdentificationTypeDes nvarchar(150)


declare @SpidOTPTypeId int
declare @SpidOTPTypeCode nvarchar(50)
declare @SpidOTPTypeDes nvarchar(150)

declare @SpidIdentityTypeId int
declare @SpidIdentityTypeCode nvarchar(50)
declare @SpidIdentityTypeDes nvarchar(150)

if not exists (SELECT 1 FROM [ProvisioningTypes] where Description = @ProvisioningTypeName)
begin

	insert into ProvisioningTypes
		(ProvisioningTypeID,Description)
	values 
		(@ProvisioningTypeId,@ProvisioningTypeName)	

end

if not exists (SELECT 1 FROM [ClassesOfService] where Description = @ClassOfServiceName)
begin

	insert into [ClassesOfService]
		(ClassOfServiceID,ProvisioningTypeID,Description)
	values 
		(@ClassOfServiceId,@ProvisioningTypeId,@ClassOfServiceName)	

end

-- wipe old --

set @SpidIdentificationTypeCode = 'SPID_IDENTITY_PERSON'
set @SpidIdentificationTypeId = 0
select @SpidIdentificationTypeId = Id from SpidIdentificationTypes where Code=@SpidIdentificationTypeCode
if @SpidIdentificationTypeId>0
begin
	delete SpidIdentityServices where IdentificationTypeId = @SpidIdentificationTypeId
	delete SpidIdentificationTypes where Id = @SpidIdentificationTypeId
end

set @SpidIdentificationTypeCode = 'SPID_IDENTITY_TS_CNS'
set @SpidIdentificationTypeId = 0
select @SpidIdentificationTypeId = Id from SpidIdentificationTypes where Code=@SpidIdentificationTypeCode
if @SpidIdentificationTypeId>0
begin
	delete SpidIdentityServices where IdentificationTypeId = @SpidIdentificationTypeId
	delete SpidIdentificationTypes where Id = @SpidIdentificationTypeId
end

set @SpidIdentificationTypeCode = 'SPID_IDENTITY_SIGNATURE'
set @SpidIdentificationTypeId = 0
select @SpidIdentificationTypeId = Id from SpidIdentificationTypes where Code=@SpidIdentificationTypeCode
if @SpidIdentificationTypeId>0
begin
	delete SpidIdentityServices where IdentificationTypeId = @SpidIdentificationTypeId
	delete SpidIdentificationTypes where Id = @SpidIdentificationTypeId
end

set @SpidIdentificationTypeCode = 'SPID_IDENTITY_ONLINE'
set @SpidIdentificationTypeId = 0
select @SpidIdentificationTypeId = Id from SpidIdentificationTypes where Code=@SpidIdentificationTypeCode
if @SpidIdentificationTypeId>0
begin
	delete SpidIdentityServices where IdentificationTypeId = @SpidIdentificationTypeId
	delete SpidIdentificationTypes where Id = @SpidIdentificationTypeId
end


set @SpidOTPTypeCode = 'SPID_OTP_MOBILE_INDIVIDUAL'
set @SpidOTPTypeId = 0
select @SpidOTPTypeId = Id from SpidOTPTypes where Code=@SpidOTPTypeCode
if @SpidOTPTypeId>0
begin
	delete SpidOTPServices where OTPServiceTypeId = @SpidOTPTypeId
	delete SpidOTPTypes where Id = @SpidOTPTypeId
end

set @SpidOTPTypeCode = 'SPID_OTP_MOBILE_LEGAL'
set @SpidOTPTypeId = 0
select @SpidOTPTypeId = Id from SpidOTPTypes where Code=@SpidOTPTypeCode
if @SpidOTPTypeId>0
begin
	delete SpidOTPServices where OTPServiceTypeId = @SpidOTPTypeId
	delete SpidOTPTypes where Id = @SpidOTPTypeId
end

--search for also id to change after id
set @SpidOTPTypeCode = 'SPID_OTP_DISPLAY'
set @SpidOTPTypeId = 0
select @SpidOTPTypeId = Id from SpidOTPTypes where Code=@SpidOTPTypeCode and id=3
if @SpidOTPTypeId>0
begin
	delete SpidOTPServices where OTPServiceTypeId = @SpidOTPTypeId
	delete SpidOTPTypes where Id = @SpidOTPTypeId
end

--search for also id to change after id
set @SpidOTPTypeCode = 'SPID_OTP_USB'
set @SpidOTPTypeId = 0
select @SpidOTPTypeId = Id from SpidOTPTypes where Code=@SpidOTPTypeCode and id=4
if @SpidOTPTypeId>0
begin
	delete SpidOTPServices where OTPServiceTypeId = @SpidOTPTypeId
	delete SpidOTPTypes where Id = @SpidOTPTypeId
end

--search for also id to change after id
set @SpidOTPTypeCode = 'SPID_OTP_DISPLAY_CARD'
set @SpidOTPTypeId = 0
select @SpidOTPTypeId = Id from SpidOTPTypes where Code=@SpidOTPTypeCode and id=5
if @SpidOTPTypeId>0
begin
	delete SpidOTPServices where OTPServiceTypeId = @SpidOTPTypeId
	delete SpidOTPTypes where Id = @SpidOTPTypeId
end

-- wipe old --

--SpidIdentificationTypes
set @SpidIdentificationTypeId = 1
set @SpidIdentificationTypeCode = 'SPID_IDENTIFICATION_PERSON'
set @SpidIdentificationTypeDes = 'SPID Identity Person' 
if not exists (select 1 from SpidIdentificationTypes where code=@SpidIdentificationTypeCode)
begin

	insert into SpidIdentificationTypes
		(Id,Code,Description)
	values 
		(@SpidIdentificationTypeId,@SpidIdentificationTypeCode,@SpidIdentificationTypeDes)

end

set @SpidIdentificationTypeId = 2
set @SpidIdentificationTypeCode = 'SPID_IDENTIFICATION_TS_CNS'
set @SpidIdentificationTypeDes = 'SPID Identity Ts Cns' 
if not exists (select 1 from SpidIdentificationTypes where code=@SpidIdentificationTypeCode)
begin

	insert into SpidIdentificationTypes
		(Id,Code,Description)
	values 
		(@SpidIdentificationTypeId,@SpidIdentificationTypeCode,@SpidIdentificationTypeDes)

end

set @SpidIdentificationTypeId = 3
set @SpidIdentificationTypeCode = 'SPID_IDENTIFICATION_SIGNATURE'
set @SpidIdentificationTypeDes = 'SPID Identity Signature' 
if not exists (select 1 from SpidIdentificationTypes where code=@SpidIdentificationTypeCode)
begin

	insert into SpidIdentificationTypes
		(Id,Code,Description)
	values 
		(@SpidIdentificationTypeId,@SpidIdentificationTypeCode,@SpidIdentificationTypeDes)

end

set @SpidIdentificationTypeId = 4
set @SpidIdentificationTypeCode = 'SPID_IDENTIFICATION_DEVISU_ONLINE'
set @SpidIdentificationTypeDes = 'SPID Identification devisu Online' 
if not exists (select 1 from SpidIdentificationTypes where code=@SpidIdentificationTypeCode)
begin

	insert into SpidIdentificationTypes
		(Id,Code,Description)
	values 
		(@SpidIdentificationTypeId,@SpidIdentificationTypeCode,@SpidIdentificationTypeDes)

end

--SpidOTPTypes
set @SpidOTPTypeId = 1
set @SpidOTPTypeCode = 'SPID_OTP_MOBILE'
set @SpidOTPTypeDes = 'SPID OTP mobile' 
if not exists (select 1 from SpidOTPTypes where code=@SpidOTPTypeCode)
begin

	insert into SpidOTPTypes
		(Id,Code,Description)
	values 
		(@SpidOTPTypeId,@SpidOTPTypeCode,@SpidOTPTypeDes)

end

set @SpidOTPTypeId = 2
set @SpidOTPTypeCode = 'SPID_OTP_DISPLAY'
set @SpidOTPTypeDes = 'SPID OTP Display' 
if not exists (select 1 from SpidOTPTypes where code=@SpidOTPTypeCode)
begin

	insert into SpidOTPTypes
		(Id,Code,Description)
	values 
		(@SpidOTPTypeId,@SpidOTPTypeCode,@SpidOTPTypeDes)

end

set @SpidOTPTypeId = 3
set @SpidOTPTypeCode = 'SPID_OTP_USB'
set @SpidOTPTypeDes = 'SPID OTP USB' 
if not exists (select 1 from SpidOTPTypes where code=@SpidOTPTypeCode)
begin

	insert into SpidOTPTypes
		(Id,Code,Description)
	values 
		(@SpidOTPTypeId,@SpidOTPTypeCode,@SpidOTPTypeDes)

end

set @SpidOTPTypeId = 4
set @SpidOTPTypeCode = 'SPID_OTP_DISPLAY_CARD'
set @SpidOTPTypeDes = 'SPID OTP Display Card' 
if not exists (select 1 from SpidOTPTypes where code=@SpidOTPTypeCode)
begin

	insert into SpidOTPTypes
		(Id,Code,Description)
	values 
		(@SpidOTPTypeId,@SpidOTPTypeCode,@SpidOTPTypeDes)

end

set @SpidIdentityTypeId = 1
set @SpidIdentityTypeCode = 'SPID_IDENTITY_INDIVIDUAL'
set @SpidIdentityTypeDes = 'SPID Identity Individual person' 
if not exists (select 1 from SpidIdentityTypes where code=@SpidIdentityTypeCode)
begin

	insert into SpidIdentityTypes
		(Id,Code,Description)
	values 
		(@SpidIdentityTypeId,@SpidIdentityTypeCode,@SpidIdentityTypeDes)

end

set @SpidIdentityTypeId = 2
set @SpidIdentityTypeCode = 'SPID_IDENTITY_LEGAL'
set @SpidIdentityTypeDes = 'SPID Identity Legal person' 
if not exists (select 1 from SpidIdentityTypes where code=@SpidIdentityTypeCode)
begin

	insert into SpidIdentityTypes
		(Id,Code,Description)
	values 
		(@SpidIdentityTypeId,@SpidIdentityTypeCode,@SpidIdentityTypeDes)

end