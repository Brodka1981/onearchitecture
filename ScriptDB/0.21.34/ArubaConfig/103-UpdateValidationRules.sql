  use ArubaConfig  
 go
 
if not exists (select 1 from ValidationRules where EntityName='Aruba.Business.DTO.Customer' AND PropertyName='ContactData.Email')
begin
	  INSERT INTO ValidationRules (EntityName, PropertyName, IsMandatory, ValidationRegex, ErrorCodeID,ReferencePropertyValidationRuleID) 
		VALUES ('Aruba.Business.DTO.Customer', 'ContactData.Email', 1, '^\w+([-+.'']\w+)*@[a-zA-Z0-9]+([-.][a-zA-Z0-9]+)*\.[a-zA-Z0-9]+([-.][a-zA-Z0-9]+)*$|^$', 12, 63);
end
else
begin
	update [ArubaConfig].[dbo].[ValidationRules] SET ValidationRegex='^\w+([-+.'']\w+)*@[a-zA-Z0-9]+([-.][a-zA-Z0-9]+)*\.[a-zA-Z0-9]+([-.][a-zA-Z0-9]+)*$|^$' WHERE EntityName='Aruba.Business.DTO.Customer' AND PropertyName='ContactData.Email';
end

if not exists (select 1 from ValidationRules where EntityName='Aruba.Business.DTO.ModifiedCustomer' AND PropertyName='ContactData.Email')
begin
	  INSERT INTO ValidationRules (EntityName, PropertyName, IsMandatory, ValidationRegex, ErrorCodeID,ReferencePropertyValidationRuleID) 
		VALUES ('Aruba.Business.DTO.ModifiedCustomer', 'ContactData.Email', 1, '^\w+([-+.'']\w+)*@[a-zA-Z0-9]+([-.][a-zA-Z0-9]+)*\.[a-zA-Z0-9]+([-.][a-zA-Z0-9]+)*$|^$', 2, 63);
end
else
begin
	update [ArubaConfig].[dbo].[ValidationRules] SET ValidationRegex='^\w+([-+.'']\w+)*@[a-zA-Z0-9]+([-.][a-zA-Z0-9]+)*\.[a-zA-Z0-9]+([-.][a-zA-Z0-9]+)*$|^$' WHERE EntityName='Aruba.Business.DTO.ModifiedCustomer' AND PropertyName='ContactData.Email';
end
