  use ArubaConfig  
 
if not exists (select 1 from ValidationRules where EntityName='Aruba.Business.DTO.CreateLogin' AND PropertyName='Password')
begin
	  INSERT INTO ValidationRules (EntityName, PropertyName, IsMandatory, ValidationRegex, ErrorCodeID) 
		VALUES ('Aruba.Business.DTO.CreateLogin', 'Password', 1, '^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[!#$@()+.\-:?[\]_|*])[A-Za-z\d!#$@()+.\-:?[\]_|*]{10,50}$', 17);
end
else
begin
	update ValidationRules SET ValidationRegex='^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[!#$@()+.\-:?[\]_|*])[A-Za-z\d!#$@()+.\-:?[\]_|*]{10,50}$' WHERE EntityName='Aruba.Business.DTO.CreateLogin' AND PropertyName='Password';
end
