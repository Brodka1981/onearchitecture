  use ArubaConfig  
 go
 
if not exists (select 1 from ValidationRules where EntityName='Aruba.Business.DTO.ToggleSmsTresholdLimitAlert' AND PropertyName='PhoneNumber')
begin
	  INSERT INTO ValidationRules (EntityName, PropertyName, IsMandatory, ValidationRegex, ErrorCodeID) 
		VALUES ('Aruba.Business.DTO.ToggleSmsTresholdLimitAlert', 'PhoneNumber', 1, '^(\+|\d)[0-9]{7,16}$', 9);
end
else
begin
	update ValidationRules SET ValidationRegex='^(\+|\d)[0-9]{7,16}$' WHERE EntityName='Aruba.Business.DTO.ToggleSmsTresholdLimitAlert' AND PropertyName='PhoneNumber';
end

if not exists (select 1 from ValidationRules where EntityName='Aruba.Business.DTO.CloudUserContacts' AND PropertyName='MobileNumber')
begin
	  INSERT INTO ValidationRules (EntityName, PropertyName, IsMandatory, ValidationRegex, ErrorCodeID) 
		VALUES ('Aruba.Business.DTO.CloudUserContacts', 'MobileNumber', 0, '^(\+|\d)[0-9]{7,16}$|^$', 9);
end
else
begin
	update ValidationRules SET ValidationRegex='^(\+|\d)[0-9]{7,16}$|^$', IsMandatory = 0 WHERE EntityName='Aruba.Business.DTO.CloudUserContacts' AND PropertyName='MobileNumber';
end

if not exists (select 1 from ValidationRules where EntityName='Aruba.Business.DTO.CloudUserContacts' AND PropertyName='Email')
begin
	  INSERT INTO ValidationRules (EntityName, PropertyName, IsMandatory, ValidationRegex, ErrorCodeID) 
		VALUES ('Aruba.Business.DTO.CloudUserContacts', 'Email', 1, '^\w+([-+.'']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*$|^$', 1030);
end
else
begin
	update ValidationRules SET ValidationRegex='^\w+([-+.'']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*$|^$' WHERE EntityName='Aruba.Business.DTO.CloudUserContacts' AND PropertyName='Email';
end

if not exists (select 1 from ValidationRules where EntityName='Aruba.Business.DTO.CloudTresholdLimitAmount' AND PropertyName='AmountLimit')
begin
	  INSERT INTO ValidationRules (EntityName, PropertyName, IsMandatory, MinValue, ErrorCodeID) 
		VALUES ('Aruba.Business.DTO.CloudTresholdLimitAmount', 'AmountLimit', 1, 5, 2);
end
else
begin
	update ValidationRules SET MinValue=5 WHERE EntityName='Aruba.Business.DTO.CloudTresholdLimitAmount' AND PropertyName='AmountLimit';
end

if not exists (select 1 from ValidationRules where EntityName='Aruba.Business.DTO.ChangePassword' AND PropertyName='Password')
begin
	  INSERT INTO ValidationRules (EntityName, PropertyName, IsMandatory, ValidationRegex, ErrorCodeID) 
		VALUES ('Aruba.Business.DTO.ChangePassword', 'Password', 1, '^(?=.*[a-zA-Z0-9])(?=.*[!\-#_$%.])[0-9a-zA-Z!\-#_$%.]{8,30}$', 17);
end
else
begin
	update ValidationRules SET ValidationRegex='^(?=.*[a-zA-Z0-9])(?=.*[!\-#_$%.])[0-9a-zA-Z!\-#_$%.]{8,30}$' WHERE EntityName='Aruba.Business.DTO.ChangePassword' AND PropertyName='Password';
end