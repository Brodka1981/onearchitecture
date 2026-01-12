  use ArubaConfig  
 
if not exists (select 1 from ValidationRules where EntityName='Aruba.Business.DTO.CreateLogin' AND PropertyName='Password')
begin
	  INSERT INTO ValidationRules (EntityName, PropertyName, IsMandatory, ValidationRegex, ErrorCodeID) 
		VALUES ('Aruba.Business.DTO.CreateLogin', 'Password', 1, '^(?=.*\d)(?=.*[a-z])[a-z0-9]{8,13}$', 17);
end
else
begin
	update ValidationRules SET ValidationRegex='^(?=.*\d)(?=.*[a-z])[a-z0-9]{8,13}$' WHERE EntityName='Aruba.Business.DTO.CreateLogin' AND PropertyName='Password';
end
