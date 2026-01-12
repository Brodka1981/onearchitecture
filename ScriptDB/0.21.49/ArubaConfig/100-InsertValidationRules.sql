use ArubaConfig  
go

if not exists (select 1 from ValidationRules where EntityName='Aruba.Business.DTO.CloudUserContacts' AND PropertyName='MobileNumber')
begin
	  INSERT INTO ValidationRules (EntityName, PropertyName, IsMandatory, ValidationRegex, ErrorCodeID) 
		VALUES ('Aruba.Business.DTO.CloudUserContacts', 'MobileNumber', 0, '^(\+)[0-9]{6,20}$|^$', 9);
end
else
begin
	update ValidationRules SET ValidationRegex='^(\+)[0-9]{6,20}$|^$', IsMandatory = 0 WHERE EntityName='Aruba.Business.DTO.CloudUserContacts' AND PropertyName='MobileNumber';
end

if not exists (select 1 from ValidationRules where EntityName='Aruba.Business.DTO.CloudUserContacts' AND PropertyName='Email')
begin
	  INSERT INTO ValidationRules (EntityName, PropertyName, IsMandatory, ValidationRegex, ErrorCodeID) 
		VALUES ('Aruba.Business.DTO.CloudUserContacts', 'Email', 1, '^\w+([-+.'']\w+)*@[A-Za-z0-9]+([-.][A-Za-z0-9]+)*\.[A-Za-z0-9]+([-.][A-Za-z0-9]+)*$|^$', 1030);
end
else
begin
	update ValidationRules SET ValidationRegex='^\w+([-+.'']\w+)*@[A-Za-z0-9]+([-.][A-Za-z0-9]+)*\.[A-Za-z0-9]+([-.][A-Za-z0-9]+)*$|^$' WHERE EntityName='Aruba.Business.DTO.CloudUserContacts' AND PropertyName='Email';
end



if not exists (select 1 from ValidationRules where EntityName='Aruba.Business.DTO.ChangePassword' AND PropertyName='Password')
begin
	  INSERT INTO ValidationRules (EntityName, PropertyName, IsMandatory, ValidationRegex, ErrorCodeID) 
		VALUES ('Aruba.Business.DTO.ChangePassword', 'Password', 0, '^(?=.*[0-9])(?=.*[a-zA-Z])(?=.*[!\-#_$%.])[0-9a-zA-Z!\-#_$%.]{8,30}$', 17);
end
else
begin
	update ValidationRules SET ValidationRegex='^(?=.*[0-9])(?=.*[a-zA-Z])(?=.*[!\-#_$%.])[0-9a-zA-Z!\-#_$%.]{8,30}$', IsMandatory = 0 WHERE EntityName='Aruba.Business.DTO.ChangePassword' AND PropertyName='Password';
end