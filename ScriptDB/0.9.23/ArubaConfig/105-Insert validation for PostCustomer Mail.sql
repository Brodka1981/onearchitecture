use ArubaConfig  

declare @PasswordErrorCode int 
select @PasswordErrorCode=ErrorCodeId 
  from ErrorCodes 
 where ErrorCode='15'

declare @InvalidFormatErrorCode int 
select @InvalidFormatErrorCode=ErrorCodeId 
  from ErrorCodes 
 where ErrorCode='12'

if not exists (select 1 from ValidationRules where EntityName='*' AND PropertyName='CreateNewMailbox')
begin
	INSERT INTO ValidationRules (EntityName, PropertyName, IsMandatory, ValidationRegex, ErrorCodeID, Description) 
		VALUES ('*', 'CreateNewMailbox', 0, '1', 17, 'Enable validations to create a new mailbox');

	DECLARE @ValidationID INT
	SET @ValidationID  = (SELECT ValidationRuleId from ValidationRules where EntityName='*' AND PropertyName='CreateNewMailbox')

	INSERT INTO ValidationRules (EntityName, PropertyName, IsMandatory, ValidationRegex, ErrorCodeID, ReferencePropertyValidationRuleID,CustomValidationKey) 
		VALUES ('Aruba.Business.DTO.Customer', 'NewMailbox.Email', 1, '^(?!.{33})\w+([-.]\w+)*$|^$', @InvalidFormatErrorCode, @ValidationID,'CheckMailBoxAvailability' );
	
	INSERT INTO ValidationRules (EntityName, PropertyName, IsMandatory, ValidationRegex, ErrorCodeID, ReferencePropertyValidationRuleID) 
		VALUES ('Aruba.Business.DTO.Customer', 'NewMailbox.Password', 1, '^(?=.*\d)(?=.*[a-zA-Z]).{8,50}$', @PasswordErrorCode, @ValidationID); 
end

