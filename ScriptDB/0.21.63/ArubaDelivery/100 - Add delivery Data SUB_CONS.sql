use ArubaDelivery

declare @ClassOfServiceName varchar(50) = 'SubConservation'
declare @ClassOfServiceId int = 24

declare @ProvisioningTypeName varchar(50) = 'SubConservation'
declare @ProvisioningTypeId int = 11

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

