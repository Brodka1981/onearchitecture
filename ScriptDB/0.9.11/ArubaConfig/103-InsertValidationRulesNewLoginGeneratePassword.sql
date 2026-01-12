use ArubaConfig  
 
if not exists (select 1 from ValidationRules where EntityName='*' AND PropertyName='GeneratePassword' and ValidationRegex = '0')
BEGIN
	  DECLARE @Id int
	  INSERT INTO ValidationRules 
		(EntityName, PropertyName, IsMandatory, ValidationRegex, ErrorCodeID) 
		VALUES ('*', 'GeneratePassword', 0, '0', 2);	   
	  
	  SELECT @Id = SCOPE_IDENTITY();
	  UPDATE ValidationRules SET ReferencePropertyValidationRuleID = @Id WHERE EntityName='Aruba.Business.DTO.CreateLogin' AND PropertyName='Password'
END	