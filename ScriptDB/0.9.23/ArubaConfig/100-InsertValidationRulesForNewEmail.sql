use ArubaConfig  
go

if not exists(select 1 from ErrorCodes where ErrorCode = 18) begin
	insert into ErrorCodes (ErrorCodeFamilyID, ErrorCode, Description)
	values (1, 18, 'Caratteri speciali non ammessi')
end
go

declare @ErrorCodeID_InvalidFormat int = (select ErrorCodeID from ErrorCodes where ErrorCode = 12)
declare @ErrorCodeID_InvalidPwd int = (select ErrorCodeID from ErrorCodes where ErrorCode = 15)
declare @ErrorCodeID_SpecialChars int = (select ErrorCodeID from ErrorCodes where ErrorCode = 18)

if not exists (select 1 from ValidationRules where EntityName='*' AND PropertyName='CreateMailbox')
begin
	INSERT INTO ValidationRules (EntityName, PropertyName, IsMandatory, ValidationRegex, ErrorCodeID, Description) 
		VALUES ('*', 'CreateMailbox', 0, '1', @ErrorCodeID_SpecialChars, 'Enable validations to create a new mailbox');
end

DECLARE @ValidationID INT
SET @ValidationID  = (SELECT ValidationRuleId from ValidationRules where EntityName='*' AND PropertyName='CreateMailbox')
 
 UPDATE ValidationRules SET ReferencePropertyValidationRuleID = @ValidationID WHERE EntityName='Aruba.Business.DTO.MailboxData'
 
if not exists (select 1 from ValidationRules where EntityName='Aruba.Business.DTO.MailboxData' AND PropertyName='Password')
begin
	INSERT INTO ValidationRules (EntityName, PropertyName, IsMandatory, ValidationRegex, ErrorCodeID, ReferencePropertyValidationRuleID) 
		VALUES ('Aruba.Business.DTO.MailboxData', 'Password', 1, '^(?=.*\d)(?=.*[a-zA-Z]).{8,50}$', @ErrorCodeID_InvalidPwd, @ValidationID);	
end

if not exists (select 1 from ValidationRules where EntityName='Aruba.Business.DTO.MailboxData' AND PropertyName='Email')
begin
	INSERT INTO ValidationRules (EntityName, PropertyName, IsMandatory, ValidationRegex, ErrorCodeID, ReferencePropertyValidationRuleID) 
		VALUES ('Aruba.Business.DTO.MailboxData', 'Email', 1, '^\w+([-.]\w+)*$|^$', @ErrorCodeID_InvalidFormat, @ValidationID);
	INSERT INTO ValidationRules (EntityName, PropertyName, IsMandatory, ValidationRegex, ErrorCodeID, ReferencePropertyValidationRuleID) 
		VALUES ('Aruba.Business.DTO.MailboxData', 'Email', 1, '^.{1,32}$', @ErrorCodeID_InvalidFormat, @ValidationID); 
end
go

