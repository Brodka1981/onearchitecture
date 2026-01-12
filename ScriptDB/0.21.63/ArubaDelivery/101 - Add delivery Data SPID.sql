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

--SpidIdentificationTypes
set @SpidIdentificationTypeId = 1
set @SpidIdentificationTypeCode = 'SPID_IDENTITY_PERSON'
set @SpidIdentificationTypeDes = 'SPID Identity Person' 
if not exists (select 1 from SpidIdentificationTypes where code=@SpidIdentificationTypeCode)
begin

	insert into SpidIdentificationTypes
		(Id,Code,Description)
	values 
		(@SpidIdentificationTypeId,@SpidIdentificationTypeCode,@SpidIdentificationTypeDes)

end

set @SpidIdentificationTypeId = 2
set @SpidIdentificationTypeCode = 'SPID_IDENTITY_TS_CNS'
set @SpidIdentificationTypeDes = 'SPID Identity Ts Cns' 
if not exists (select 1 from SpidIdentificationTypes where code=@SpidIdentificationTypeCode)
begin

	insert into SpidIdentificationTypes
		(Id,Code,Description)
	values 
		(@SpidIdentificationTypeId,@SpidIdentificationTypeCode,@SpidIdentificationTypeDes)

end

set @SpidIdentificationTypeId = 3
set @SpidIdentificationTypeCode = 'SPID_IDENTITY_SIGNATURE'
set @SpidIdentificationTypeDes = 'SPID Identity Signature' 
if not exists (select 1 from SpidIdentificationTypes where code=@SpidIdentificationTypeCode)
begin

	insert into SpidIdentificationTypes
		(Id,Code,Description)
	values 
		(@SpidIdentificationTypeId,@SpidIdentificationTypeCode,@SpidIdentificationTypeDes)

end

set @SpidIdentificationTypeId = 4
set @SpidIdentificationTypeCode = 'SPID_IDENTITY_ONLINE'
set @SpidIdentificationTypeDes = 'SPID Identity Online' 
if not exists (select 1 from SpidIdentificationTypes where code=@SpidIdentificationTypeCode)
begin

	insert into SpidIdentificationTypes
		(Id,Code,Description)
	values 
		(@SpidIdentificationTypeId,@SpidIdentificationTypeCode,@SpidIdentificationTypeDes)

end

--SpidOTPTypes
set @SpidOTPTypeId = 1
set @SpidOTPTypeCode = 'SPID_OTP_MOBILE_INDIVIDUAL'
set @SpidOTPTypeDes = 'SPID OTP mobile Individual' 
if not exists (select 1 from SpidOTPTypes where code=@SpidOTPTypeCode)
begin

	insert into SpidOTPTypes
		(Id,Code,Description)
	values 
		(@SpidOTPTypeId,@SpidOTPTypeCode,@SpidOTPTypeDes)

end

set @SpidOTPTypeId = 2
set @SpidOTPTypeCode = 'SPID_OTP_MOBILE_LEGAL'
set @SpidOTPTypeDes = 'SPID OTP mobile Legal' 
if not exists (select 1 from SpidOTPTypes where code=@SpidOTPTypeCode)
begin

	insert into SpidOTPTypes
		(Id,Code,Description)
	values 
		(@SpidOTPTypeId,@SpidOTPTypeCode,@SpidOTPTypeDes)

end

set @SpidOTPTypeId = 3
set @SpidOTPTypeCode = 'SPID_OTP_DISPLAY'
set @SpidOTPTypeDes = 'SPID OTP Display' 
if not exists (select 1 from SpidOTPTypes where code=@SpidOTPTypeCode)
begin

	insert into SpidOTPTypes
		(Id,Code,Description)
	values 
		(@SpidOTPTypeId,@SpidOTPTypeCode,@SpidOTPTypeDes)

end

set @SpidOTPTypeId = 4
set @SpidOTPTypeCode = 'SPID_OTP_USB'
set @SpidOTPTypeDes = 'SPID OTP USB' 
if not exists (select 1 from SpidOTPTypes where code=@SpidOTPTypeCode)
begin

	insert into SpidOTPTypes
		(Id,Code,Description)
	values 
		(@SpidOTPTypeId,@SpidOTPTypeCode,@SpidOTPTypeDes)

end

set @SpidOTPTypeId = 5
set @SpidOTPTypeCode = 'SPID_OTP_DISPLAY_CARD'
set @SpidOTPTypeDes = 'SPID OTP Display Card' 
if not exists (select 1 from SpidOTPTypes where code=@SpidOTPTypeCode)
begin

	insert into SpidOTPTypes
		(Id,Code,Description)
	values 
		(@SpidOTPTypeId,@SpidOTPTypeCode,@SpidOTPTypeDes)

end