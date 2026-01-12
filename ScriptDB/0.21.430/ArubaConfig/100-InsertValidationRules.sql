use ArubaConfig  

DECLARE @ValidationRuleId INT = null
DECLARE @ValidationRuleIdIt INT = null
DECLARE @ValidationRuleIdNotIt INT = null

-- Customer type

SET @ValidationRuleId = (select top 1 ReferencePropertyValidationRuleID from ValidationRules where EntityName='Aruba.Business.DTO.SetCustomerAreaInvoiceData' AND PropertyName='Firstname' AND ReferencePropertyValidationRuleID IS NOT NULL)
if (@ValidationRuleId is NULL)
begin
	INSERT INTO ValidationRules (EntityName, PropertyName, IsMandatory, ValidationRegex, ErrorCodeID) 
		VALUES ('*', 'CustomerType', 0, '1|2|4', 2);
	PRINT N'Add validation rule'
	SELECT @ValidationRuleId = SCOPE_IDENTITY();

end

if not exists (select 1 from ValidationRules where EntityName='Aruba.Business.DTO.SetCustomerAreaInvoiceData' AND PropertyName='Firstname')
	  INSERT INTO ValidationRules (EntityName, PropertyName, IsMandatory, ValidationRegex, ReferencePropertyValidationRuleID, ErrorCodeID) 
		VALUES ('Aruba.Business.DTO.SetCustomerAreaInvoiceData', 'Firstname', 1, '^[^!#$%^*()+=\\\-[\\\];,{}|\\\":<>?&£§°_@/\\.€0-9]{1,200}$', @ValidationRuleId, 2);
else
	UPDATE ValidationRules SET IsMandatory = 1, ValidationRegex = '^[^!#$%^*()+=\\\-[\\\];,{}|\\\":<>?&£§°_@/\\.€0-9]{1,200}$', ErrorCodeID = 2, ReferencePropertyValidationRuleID = @ValidationRuleId WHERE EntityName='Aruba.Business.DTO.SetCustomerAreaInvoiceData' AND PropertyName='Firstname'

if not exists (select 1 from ValidationRules where EntityName='Aruba.Business.DTO.SetCustomerAreaInvoiceData' AND PropertyName='Surname')
	  INSERT INTO ValidationRules (EntityName, PropertyName, IsMandatory, ValidationRegex, ReferencePropertyValidationRuleID, ErrorCodeID) 
		VALUES ('Aruba.Business.DTO.SetCustomerAreaInvoiceData', 'Surname', 1, '^[^!#$%^*()+=\\\-[\\\];,{}|\\\":<>?&£§°_@/\\.€0-9]{1,255}$', @ValidationRuleId, 2);
else
	UPDATE ValidationRules SET IsMandatory = 1, ValidationRegex = '^[^!#$%^*()+=\\\-[\\\];,{}|\\\":<>?&£§°_@/\\.€0-9]{1,255}$', ErrorCodeID = 2, ReferencePropertyValidationRuleID = @ValidationRuleId WHERE EntityName='Aruba.Business.DTO.SetCustomerAreaInvoiceData' AND PropertyName='Surname'

SET @ValidationRuleId = (select top 1 ReferencePropertyValidationRuleID from ValidationRules where EntityName='Aruba.Business.DTO.SetCustomerAreaInvoiceData' AND PropertyName='BusinessName' AND ReferencePropertyValidationRuleID IS NOT NULL)
if (@ValidationRuleId is NULL)
begin
	INSERT INTO ValidationRules (EntityName, PropertyName, IsMandatory, ValidationRegex, ErrorCodeID) 
		VALUES ('*', 'CustomerType', 0, '3|4|5', 2);
	PRINT N'Add validation rule'
	SELECT @ValidationRuleId = SCOPE_IDENTITY();

end

if not exists (select 1 from ValidationRules where EntityName='Aruba.Business.DTO.SetCustomerAreaInvoiceData' AND PropertyName='BusinessName')
	  INSERT INTO ValidationRules (EntityName, PropertyName, IsMandatory, ValidationRegex, ReferencePropertyValidationRuleID, ErrorCodeID) 
		VALUES ('Aruba.Business.DTO.SetCustomerAreaInvoiceData', 'BusinessName', 1, '^.{1,100}$', @ValidationRuleId, 2);
else
	UPDATE ValidationRules SET IsMandatory = 1, ValidationRegex = '^.{1,100}$', ErrorCodeID = 2, ReferencePropertyValidationRuleID = @ValidationRuleId WHERE EntityName='Aruba.Business.DTO.SetCustomerAreaInvoiceData' AND PropertyName='BusinessName'

--Invoice value for type 2|3

SET @ValidationRuleId = (select top 1 v1.ValidationRuleID 
						from ValidationRules v1 
							INNER JOIN ValidationRules v2 ON v1.ReferencePropertyValidationRuleID = v2.ValidationRuleID
							INNER JOIN ValidationRules v3 ON v2.ReferencePropertyValidationRuleID = v3.ValidationRuleID
						where v1.EntityName='Aruba.Business.DTO.SetCustomerAreaInvoiceData' AND v1.PropertyName='InvoiceTypeValue'
						   AND v2.PropertyName='InvoiceType' AND v2.ValidationRegex = '2' AND v3.PropertyName='CustomerType' AND v3.ValidationRegex = '2|3|4')

if (@ValidationRuleId is NULL)
begin
	INSERT INTO ValidationRules (EntityName, PropertyName, IsMandatory, ValidationRegex, ErrorCodeID) 
		VALUES ('*', 'CustomerType', 0, '2|3|4', 2);
	PRINT N'Add validation rule'
	SELECT @ValidationRuleId = SCOPE_IDENTITY();
	INSERT INTO ValidationRules (EntityName, PropertyName, IsMandatory, ValidationRegex, ReferencePropertyValidationRuleID, ErrorCodeID) 
		VALUES ('*', 'InvoiceType', 0, '2', @ValidationRuleId, 2);
	PRINT N'Add validation rule'
	SELECT @ValidationRuleId = SCOPE_IDENTITY();
	INSERT INTO ValidationRules (EntityName, PropertyName, IsMandatory, ValidationRegex, ReferencePropertyValidationRuleID, ErrorCodeID) 
		VALUES ('Aruba.Business.DTO.SetCustomerAreaInvoiceData', 'InvoiceTypeValue', 1, '^[0-9a-zA-Z]{7}$', @ValidationRuleId, 2);
	PRINT N'Add validation rule'	

end

SET @ValidationRuleId = (select top 1 v1.ValidationRuleID 
						from ValidationRules v1 
							INNER JOIN ValidationRules v2 ON v1.ReferencePropertyValidationRuleID = v2.ValidationRuleID
							INNER JOIN ValidationRules v3 ON v2.ReferencePropertyValidationRuleID = v3.ValidationRuleID
						where v1.EntityName='Aruba.Business.DTO.SetCustomerAreaInvoiceData' AND v1.PropertyName='InvoiceTypeValue'
						   AND v2.PropertyName='InvoiceType' AND v2.ValidationRegex = '2' AND v3.PropertyName='CustomerType' AND v3.ValidationRegex = '5')

if (@ValidationRuleId is NULL)
begin
	INSERT INTO ValidationRules (EntityName, PropertyName, IsMandatory, ValidationRegex, ErrorCodeID) 
		VALUES ('*', 'CustomerType', 0, '5', 2);
	PRINT N'Add validation rule'
	SELECT @ValidationRuleId = SCOPE_IDENTITY();
	INSERT INTO ValidationRules (EntityName, PropertyName, IsMandatory, ValidationRegex, ReferencePropertyValidationRuleID, ErrorCodeID) 
		VALUES ('*', 'InvoiceType', 0, '2', @ValidationRuleId, 2);
	PRINT N'Add validation rule'
	SELECT @ValidationRuleId = SCOPE_IDENTITY();
	INSERT INTO ValidationRules (EntityName, PropertyName, IsMandatory, ValidationRegex, ReferencePropertyValidationRuleID, ErrorCodeID) 
		VALUES ('Aruba.Business.DTO.SetCustomerAreaInvoiceData', 'InvoiceTypeValue', 1, '^[0-9a-zA-Z]{6}$', @ValidationRuleId, 2);
	PRINT N'Add validation rule'	

end

SET @ValidationRuleId = (select top 1 v1.ValidationRuleID 
						from ValidationRules v1 
							INNER JOIN ValidationRules v2 ON v1.ReferencePropertyValidationRuleID = v2.ValidationRuleID
							INNER JOIN ValidationRules v3 ON v2.ReferencePropertyValidationRuleID = v3.ValidationRuleID
						where v1.EntityName='Aruba.Business.DTO.SetCustomerAreaInvoiceData' AND v1.PropertyName='InvoiceTypeValue'
						   AND v2.PropertyName='InvoiceType' AND v2.ValidationRegex = '3' AND v3.PropertyName='CustomerType' AND v3.ValidationRegex = '2|3|4|5')

if (@ValidationRuleId is NULL)
begin
	INSERT INTO ValidationRules (EntityName, PropertyName, IsMandatory, ValidationRegex, ErrorCodeID) 
		VALUES ('*', 'CustomerType', 0, '2|3|4|5', 2);
	PRINT N'Add validation rule'
	SELECT @ValidationRuleId = SCOPE_IDENTITY();
	INSERT INTO ValidationRules (EntityName, PropertyName, IsMandatory, ValidationRegex, ReferencePropertyValidationRuleID, ErrorCodeID) 
		VALUES ('*', 'InvoiceType', 0, '3', @ValidationRuleId, 2);
	PRINT N'Add validation rule'
	SELECT @ValidationRuleId = SCOPE_IDENTITY();
	INSERT INTO ValidationRules (EntityName, PropertyName, IsMandatory, ValidationRegex, ReferencePropertyValidationRuleID, ErrorCodeID) 
		VALUES ('Aruba.Business.DTO.SetCustomerAreaInvoiceData', 'InvoiceTypeValue', 1, '^(?(")(".+?(?<!\\)"@)|(([0-9a-z]((\.(?!\.))|[-!#\$%&''\*\+/=\?\^`\{\}\|~\w])*)(?<=[0-9a-z])@))(?(\[)(\[(\d{1,3}\.){3}\d{1,3}\])|(([0-9a-z][-\w]*[0-9a-z]*\.)+[a-z0-9][\-a-z0-9]{0,22}[a-z0-9]))$', @ValidationRuleId, 2);
	PRINT N'Add validation rule'	

end

--Province code for IT

SET @ValidationRuleId = (select top 1 ReferencePropertyValidationRuleID from ValidationRules where EntityName='Aruba.Business.DTO.SetCustomerAreaInvoiceData' AND PropertyName='ProvinceCode' AND ReferencePropertyValidationRuleID IS NOT NULL)
if (@ValidationRuleId is NULL)
begin
	INSERT INTO ValidationRules (EntityName, PropertyName, IsMandatory, ValidationRegex, ErrorCodeID) 
		VALUES ('*', 'CountryCode', 0, 'IT', 2);
	PRINT N'Add validation rule'
	SELECT @ValidationRuleId = SCOPE_IDENTITY();

end

if not exists (select 1 from ValidationRules where EntityName='Aruba.Business.DTO.SetCustomerAreaInvoiceData' AND PropertyName='ProvinceCode')
	  INSERT INTO ValidationRules (EntityName, PropertyName, IsMandatory, ValidationRegex, ReferencePropertyValidationRuleID, ErrorCodeID) 
		VALUES ('Aruba.Business.DTO.SetCustomerAreaInvoiceData', 'ProvinceCode', 1, '^[a-zA-Z]{2}$', @ValidationRuleId, 2);
else
	UPDATE ValidationRules SET IsMandatory = 1, ValidationRegex = '^[a-zA-Z]{2}$', ErrorCodeID = 2, ReferencePropertyValidationRuleID = @ValidationRuleId WHERE EntityName='Aruba.Business.DTO.SetCustomerAreaInvoiceData' AND PropertyName='ProvinceCode'

--Fiscal code for customer type = 1

SET @ValidationRuleId = (select top 1 v3.ValidationRuleID 
						from ValidationRules v1 
							INNER JOIN ValidationRules v2 ON v1.ReferencePropertyValidationRuleID = v2.ValidationRuleID
							INNER JOIN ValidationRules v3 ON v2.ReferencePropertyValidationRuleID = v3.ValidationRuleID
						where v1.EntityName='Aruba.Business.DTO.SetCustomerAreaInvoiceData' AND v1.PropertyName='FiscalCode'
						   AND v2.PropertyName='CountryCode' AND v3.PropertyName='CustomerType' AND v3.ValidationRegex = '1')
if (@ValidationRuleId is NULL)
begin
	INSERT INTO ValidationRules (EntityName, PropertyName, IsMandatory, ValidationRegex, ErrorCodeID) 
		VALUES ('*', 'CustomerType', 0, '1', 2);
	PRINT N'Add validation rule'
	SELECT @ValidationRuleId = SCOPE_IDENTITY();
	INSERT INTO ValidationRules (EntityName, PropertyName, IsMandatory, ValidationRegex, ReferencePropertyValidationRuleID, ErrorCodeID) 
		VALUES ('*', 'CountryCode', 0, 'IT', @ValidationRuleId, 2);
	PRINT N'Add validation rule'
	SELECT @ValidationRuleIdIt = SCOPE_IDENTITY();
	INSERT INTO ValidationRules (EntityName, PropertyName, IsMandatory, ValidationRegex, ReferencePropertyValidationRuleID, ErrorCodeID) 
		VALUES ('*', 'CountryCode', 0, '^((?!IT).)*$', @ValidationRuleId, 2);
	PRINT N'Add validation rule'
	SELECT @ValidationRuleIdNotIt = SCOPE_IDENTITY();
	
	INSERT INTO ValidationRules (EntityName, PropertyName, IsMandatory, ValidationRegex, ReferencePropertyValidationRuleID, ErrorCodeID) 
		VALUES ('Aruba.Business.DTO.SetCustomerAreaInvoiceData', 'FiscalCode', 1, '^.{1,20}$', @ValidationRuleIdIt, 2);

	INSERT INTO ValidationRules (EntityName, PropertyName, IsMandatory, ValidationRegex, ReferencePropertyValidationRuleID, ErrorCodeID) 
		VALUES ('Aruba.Business.DTO.SetCustomerAreaInvoiceData', 'FiscalCode', 0, '^.{1,20}$', @ValidationRuleIdNotIt, 2);

end
else
begin
	UPDATE ValidationRules SET ValidationRegex = '^.{1,20}$' WHERE ValidationRuleID = (select v1.ValidationRuleID 
						from ValidationRules v1 
							INNER JOIN ValidationRules v2 ON v1.ReferencePropertyValidationRuleID = v2.ValidationRuleID
							INNER JOIN ValidationRules v3 ON v2.ReferencePropertyValidationRuleID = v3.ValidationRuleID
						where v1.EntityName='Aruba.Business.DTO.SetCustomerAreaInvoiceData' AND v1.PropertyName='FiscalCode'
						   AND v2.PropertyName='CountryCode' AND v3.PropertyName='CustomerType' AND v3.ValidationRegex = '1'
						   AND v2.ValidationRegex = 'IT')
	
	UPDATE ValidationRules SET ValidationRegex = '^.{1,20}$' WHERE ValidationRuleID = (select v1.ValidationRuleID 
						from ValidationRules v1 
							INNER JOIN ValidationRules v2 ON v1.ReferencePropertyValidationRuleID = v2.ValidationRuleID
							INNER JOIN ValidationRules v3 ON v2.ReferencePropertyValidationRuleID = v3.ValidationRuleID
						where v1.EntityName='Aruba.Business.DTO.SetCustomerAreaInvoiceData' AND v1.PropertyName='FiscalCode'
						   AND v2.PropertyName='CountryCode' AND v3.PropertyName='CustomerType' AND v3.ValidationRegex = '1'
						   AND v2.ValidationRegex = '^((?!IT).)*$')
end

--Fiscal code and Vat for IT and customer type 2|3|4|5

SET @ValidationRuleId = (select top 1 v3.ValidationRuleID 
						from ValidationRules v1 
							INNER JOIN ValidationRules v2 ON v1.ReferencePropertyValidationRuleID = v2.ValidationRuleID
							INNER JOIN ValidationRules v3 ON v2.ReferencePropertyValidationRuleID = v3.ValidationRuleID
						where v1.EntityName='Aruba.Business.DTO.SetCustomerAreaInvoiceData' AND v1.PropertyName='FiscalCode'
						   AND v2.PropertyName='CountryCode' AND v3.PropertyName='CustomerType' AND v3.ValidationRegex = '2|3|4|5')
if (@ValidationRuleId is NULL)
begin
	INSERT INTO ValidationRules (EntityName, PropertyName, IsMandatory, ValidationRegex, ErrorCodeID) 
		VALUES ('*', 'CustomerType', 0, '2|3|4|5', 2);
	PRINT N'Add validation rule'
	SELECT @ValidationRuleId = SCOPE_IDENTITY();
	INSERT INTO ValidationRules (EntityName, PropertyName, IsMandatory, ValidationRegex, ReferencePropertyValidationRuleID, ErrorCodeID) 
		VALUES ('*', 'CountryCode', 0, 'IT', @ValidationRuleId, 2);
	PRINT N'Add validation rule'
	SELECT @ValidationRuleIdIt = SCOPE_IDENTITY();
	
	INSERT INTO ValidationRules (EntityName, PropertyName, IsMandatory, ValidationRegex, ReferencePropertyValidationRuleID, ErrorCodeID) 
		VALUES ('Aruba.Business.DTO.SetCustomerAreaInvoiceData', 'FiscalCode', 1, '^.{1,20}$', @ValidationRuleIdIt, 2);

	INSERT INTO ValidationRules (EntityName, PropertyName, IsMandatory, ValidationRegex, ReferencePropertyValidationRuleID, ErrorCodeID) 
		VALUES ('Aruba.Business.DTO.SetCustomerAreaInvoiceData', 'VatCode', 1, '^.{1,50}$', @ValidationRuleIdIt, 2);

end
else
begin
	UPDATE ValidationRules SET ValidationRegex = '^.{1,20}$' WHERE ValidationRuleID = (select  v1.ValidationRuleID 
						from ValidationRules v1 
							INNER JOIN ValidationRules v2 ON v1.ReferencePropertyValidationRuleID = v2.ValidationRuleID
							INNER JOIN ValidationRules v3 ON v2.ReferencePropertyValidationRuleID = v3.ValidationRuleID
						where v1.EntityName='Aruba.Business.DTO.SetCustomerAreaInvoiceData' AND v1.PropertyName='FiscalCode'
						   AND v2.PropertyName='CountryCode' AND v3.PropertyName='CustomerType' AND v3.ValidationRegex = '2|3|4|5')
						   
	UPDATE ValidationRules SET ValidationRegex = '^.{1,50}$' WHERE ValidationRuleID = (select  v1.ValidationRuleID 
						from ValidationRules v1 
							INNER JOIN ValidationRules v2 ON v1.ReferencePropertyValidationRuleID = v2.ValidationRuleID
							INNER JOIN ValidationRules v3 ON v2.ReferencePropertyValidationRuleID = v3.ValidationRuleID
						where v1.EntityName='Aruba.Business.DTO.SetCustomerAreaInvoiceData' AND v1.PropertyName='VatCode'
						   AND v2.PropertyName='CountryCode' AND v3.PropertyName='CustomerType' AND v3.ValidationRegex = '2|3|4|5')
end

--Vat for not IT and customer type 2|3|4

SET @ValidationRuleId = (select top 1 v3.ValidationRuleID 
						from ValidationRules v1 
							INNER JOIN ValidationRules v2 ON v1.ReferencePropertyValidationRuleID = v2.ValidationRuleID
							INNER JOIN ValidationRules v3 ON v2.ReferencePropertyValidationRuleID = v3.ValidationRuleID
						where v1.EntityName='Aruba.Business.DTO.SetCustomerAreaInvoiceData' AND v1.PropertyName='VatCode'
						   AND v2.PropertyName='CountryCode' AND v3.PropertyName='CustomerType' AND v3.ValidationRegex = '2|3|4')
if (@ValidationRuleId is NULL)
begin
	INSERT INTO ValidationRules (EntityName, PropertyName, IsMandatory, ValidationRegex, ErrorCodeID) 
		VALUES ('*', 'CustomerType', 0, '2|3|4', 2);
	PRINT N'Add validation rule'
	SELECT @ValidationRuleId = SCOPE_IDENTITY();
	INSERT INTO ValidationRules (EntityName, PropertyName, IsMandatory, ValidationRegex, ReferencePropertyValidationRuleID, ErrorCodeID) 
		VALUES ('*', 'CountryCode', 0, '^((?!IT).)*$', @ValidationRuleId, 2);
	PRINT N'Add validation rule'
	SELECT @ValidationRuleIdNotIt = SCOPE_IDENTITY();
		
	INSERT INTO ValidationRules (EntityName, PropertyName, IsMandatory, ValidationRegex, ReferencePropertyValidationRuleID, ErrorCodeID) 
		VALUES ('Aruba.Business.DTO.SetCustomerAreaInvoiceData', 'VatCode', 0, '^.{1,50}$', @ValidationRuleIdNotIt, 2);

end
else
begin
	UPDATE ValidationRules SET ValidationRegex = '^.{1,50}$' WHERE ValidationRuleID = (select v1.ValidationRuleID 
						from ValidationRules v1 
							INNER JOIN ValidationRules v2 ON v1.ReferencePropertyValidationRuleID = v2.ValidationRuleID
							INNER JOIN ValidationRules v3 ON v2.ReferencePropertyValidationRuleID = v3.ValidationRuleID
						where v1.EntityName='Aruba.Business.DTO.SetCustomerAreaInvoiceData' AND v1.PropertyName='VatCode'
						   AND v2.PropertyName='CountryCode' AND v3.PropertyName='CustomerType' AND v3.ValidationRegex = '2|3|4')
end

--other validations

if not exists (select 1 from ValidationRules where EntityName='Aruba.Business.DTO.SetCustomerAreaInvoiceData' AND PropertyName='Address')
	  INSERT INTO ValidationRules (EntityName, PropertyName, IsMandatory, ValidationRegex, ErrorCodeID) 
		VALUES ('Aruba.Business.DTO.SetCustomerAreaInvoiceData', 'Address', 1, '^.{1,150}$', 2);
else
	UPDATE ValidationRules SET IsMandatory = 1, ErrorCodeID = 2, ValidationRegex = '^.{1,150}$' WHERE EntityName='Aruba.Business.DTO.SetCustomerAreaInvoiceData' AND PropertyName='Address'

if not exists (select 1 from ValidationRules where EntityName='Aruba.Business.DTO.SetCustomerAreaInvoiceData' AND PropertyName='PostalCode')
	  INSERT INTO ValidationRules (EntityName, PropertyName, IsMandatory, ValidationRegex, ErrorCodeID) 
		VALUES ('Aruba.Business.DTO.SetCustomerAreaInvoiceData', 'PostalCode', 1, '^.{1,10}$', 2);
else
	UPDATE ValidationRules SET IsMandatory = 1, ErrorCodeID = 2, ValidationRegex = '^.{1,10}$'  WHERE EntityName='Aruba.Business.DTO.SetCustomerAreaInvoiceData' AND PropertyName='PostalCode'

if not exists (select 1 from ValidationRules where EntityName='Aruba.Business.DTO.SetCustomerAreaInvoiceData' AND PropertyName='City')
	  INSERT INTO ValidationRules (EntityName, PropertyName, IsMandatory, ValidationRegex, ErrorCodeID) 
		VALUES ('Aruba.Business.DTO.SetCustomerAreaInvoiceData', 'City', 1, '^.{1,150}$', 2);
else
	UPDATE ValidationRules SET IsMandatory = 1, ErrorCodeID = 2, ValidationRegex = '^.{1,150}$'  WHERE EntityName='Aruba.Business.DTO.SetCustomerAreaInvoiceData' AND PropertyName='City'

if not exists (select 1 from ValidationRules where EntityName='Aruba.Business.DTO.SetCustomerAreaInvoiceData' AND PropertyName='CountryCode')
	  INSERT INTO ValidationRules (EntityName, PropertyName, IsMandatory, ValidationRegex, ErrorCodeID) 
		VALUES ('Aruba.Business.DTO.SetCustomerAreaInvoiceData', 'CountryCode', 1, '^[a-zA-Z]{2}$', 2);
else
	UPDATE ValidationRules SET IsMandatory = 1, ErrorCodeID = 2, ValidationRegex = '^[a-zA-Z]{2}$' WHERE EntityName='Aruba.Business.DTO.SetCustomerAreaInvoiceData' AND PropertyName='CountryCode'


if not exists (select 1 from ValidationRules where EntityName='Aruba.Business.DTO.SetCustomerAreaInvoiceData' AND PropertyName='Phone')
	  INSERT INTO ValidationRules (EntityName, PropertyName, IsMandatory, ValidationRegex, ErrorCodeID) 
		VALUES ('Aruba.Business.DTO.SetCustomerAreaInvoiceData', 'Phone', 0, '^.{1,25}$', 2);
else
	UPDATE ValidationRules SET IsMandatory = 0, ErrorCodeID = 2, ValidationRegex = '^.{1,25}$'  WHERE EntityName='Aruba.Business.DTO.SetCustomerAreaInvoiceData' AND PropertyName='Phone'

if not exists (select 1 from ValidationRules where EntityName='Aruba.Business.DTO.SetCustomerAreaInvoiceData' AND PropertyName='Email')
	  INSERT INTO ValidationRules (EntityName, PropertyName, IsMandatory, ValidationRegex, ErrorCodeID) 
		VALUES ('Aruba.Business.DTO.SetCustomerAreaInvoiceData', 'Email', 1, '^.{1,255}$', 2);
else
	UPDATE ValidationRules SET IsMandatory = 1, ErrorCodeID = 2, ValidationRegex = '^.{1,255}$'  WHERE EntityName='Aruba.Business.DTO.SetCustomerAreaInvoiceData' AND PropertyName='Email'
	
if not exists (select 1 from ValidationRules where EntityName='Aruba.Business.DTO.SetCustomerAreaInvoiceData' AND PropertyName='HouseNumber')
	  INSERT INTO ValidationRules (EntityName, PropertyName, IsMandatory, ValidationRegex, ErrorCodeID) 
		VALUES ('Aruba.Business.DTO.SetCustomerAreaInvoiceData', 'HouseNumber', 0, '^.{1,8}$', 2);
else
	UPDATE ValidationRules SET IsMandatory = 0, ErrorCodeID = 2, ValidationRegex = '^.{1,8}$'  WHERE EntityName='Aruba.Business.DTO.SetCustomerAreaInvoiceData' AND PropertyName='HouseNumber'

if not exists (select 1 from ValidationRules where EntityName='Aruba.Business.DTO.SetCustomerAreaInvoiceData' AND PropertyName='Fax')
	  INSERT INTO ValidationRules (EntityName, PropertyName, IsMandatory, ValidationRegex, ErrorCodeID) 
		VALUES ('Aruba.Business.DTO.SetCustomerAreaInvoiceData', 'Fax', 0, '^.{1,25}$', 2);
else
	UPDATE ValidationRules SET IsMandatory = 0, ErrorCodeID = 2, ValidationRegex = '^.{1,25}$'  WHERE EntityName='Aruba.Business.DTO.SetCustomerAreaInvoiceData' AND PropertyName='Fax'

if not exists (select 1 from ValidationRules where EntityName='Aruba.Business.DTO.SetCustomerAreaInvoiceData' AND PropertyName='Cell')
	  INSERT INTO ValidationRules (EntityName, PropertyName, IsMandatory, ValidationRegex, ErrorCodeID) 
		VALUES ('Aruba.Business.DTO.SetCustomerAreaInvoiceData', 'Cell', 0, '^.{1,25}$', 2);
else
	UPDATE ValidationRules SET IsMandatory = 0, ErrorCodeID = 2, ValidationRegex = '^.{1,25}$'  WHERE EntityName='Aruba.Business.DTO.SetCustomerAreaInvoiceData' AND PropertyName='Cell'


