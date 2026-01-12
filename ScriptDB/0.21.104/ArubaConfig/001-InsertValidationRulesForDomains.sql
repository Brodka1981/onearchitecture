use ArubaConfig
go

DECLARE @ValidationID INT;

if not exists (select 1 FROM ErrorCodes WHERE ErrorCodeID = 23)
begin
SET IDENTITY_INSERT [dbo].[ErrorCodes] ON 
INSERT ErrorCodes ([ErrorCodeID], [ErrorCodeFamilyID], [ErrorCode], [Description]) VALUES (23, 1, N'21', N'Invalid domain name')
SET IDENTITY_INSERT [dbo].[ErrorCodes] OFF
end

if not exists (select 1 FROM ErrorCodes WHERE ErrorCodeID = 24)
begin
SET IDENTITY_INSERT [dbo].[ErrorCodes] ON 
INSERT ErrorCodes ([ErrorCodeID], [ErrorCodeFamilyID], [ErrorCode], [Description]) VALUES (24, 1, N'22', N'Domain name is not allowed')
SET IDENTITY_INSERT [dbo].[ErrorCodes] OFF
end

if not exists (select 1 FROM ErrorCodes WHERE ErrorCodeID = 25)
begin
SET IDENTITY_INSERT [dbo].[ErrorCodes] ON 
INSERT ErrorCodes ([ErrorCodeID], [ErrorCodeFamilyID], [ErrorCode], [Description]) VALUES (25, 1, N'23', N'Invalid admin name')
SET IDENTITY_INSERT [dbo].[ErrorCodes] OFF
end

if not exists (select 1 FROM ErrorCodes WHERE ErrorCodeID = 26)
begin
SET IDENTITY_INSERT [dbo].[ErrorCodes] ON 
INSERT ErrorCodes ([ErrorCodeID], [ErrorCodeFamilyID], [ErrorCode], [Description]) VALUES (26, 1, N'24', N'Domain name and Id are not allowed')
SET IDENTITY_INSERT [dbo].[ErrorCodes] OFF
end

if not exists (select 1 from ValidationRules where EntityName='Aruba.Business.DTO.ChangeServiceDomain' AND PropertyName='AdminName' AND ValidationRegex = '^.{1,27}$') 
	begin
	  INSERT INTO ValidationRules (EntityName, PropertyName, IsMandatory, ValidationRegex, ErrorCodeID) 
		VALUES ('Aruba.Business.DTO.ChangeServiceDomain', 'AdminName', 0, '^.{1,27}$', 25);	  
	end
  else
	begin
		update ValidationRules SET ValidationRegex='^.{1,27}$', ErrorCodeID = 25, IsMandatory = 1 
		WHERE EntityName='Aruba.Business.DTO.ChangeServiceDomain' AND PropertyName='AdminName' AND ValidationRegex = '^.{1,27}$';	 
	end  

if not exists (select 1 from ValidationRules where EntityName='Aruba.Business.DTO.ChangeServiceDomain' AND PropertyName='AdminName' AND ValidationRegex = '^[^_\W]+([-_.][^_\W]+)*$') 
	begin	  
	  INSERT INTO ValidationRules (EntityName, PropertyName, IsMandatory, ValidationRegex, ErrorCodeID, ReferencePropertyValidationRuleID) 
		VALUES ('Aruba.Business.DTO.ChangeServiceDomain', 'AdminName', 1, '^[^_\W]+([-_.][^_\W]+)*$', 25, @ValidationID);
	end
  else
	begin
		update ValidationRules SET ValidationRegex='^[^_\W]+([-_.][^_\W]+)*$', ErrorCodeID = 25, IsMandatory = 1
		WHERE EntityName='Aruba.Business.DTO.ChangeServiceDomain' AND PropertyName='AdminName' AND ValidationRegex = '^[^_\W]+([-_.][^_\W]+)*$';	  
	end  
	
if not exists (select 1 from ValidationRules where EntityName='Aruba.Business.DTO.ChangeServiceDomain' AND PropertyName='ServiceId') 
	begin
	  INSERT INTO ValidationRules (EntityName, PropertyName, IsMandatory, ValidationRegex, ErrorCodeID) 
   	    VALUES ('Aruba.Business.DTO.ChangeServiceDomain', 'ServiceId', 1, '^([1-9][0-9]+|[1-9])$', 2);
	end
  else
	begin
	  update ValidationRules SET ValidationRegex='^([1-9][0-9]+|[1-9])$' 
		WHERE EntityName='Aruba.Business.DTO.ChangeServiceDomain' AND PropertyName='ServiceId';
	end  
	
if not exists (select 1 from ValidationRules where EntityName='Aruba.Business.DTO.ChangeServiceDomain' AND PropertyName='Variant') 
	begin
	  INSERT INTO ValidationRules (EntityName, PropertyName, IsMandatory, ValidationRegex, ErrorCodeID) 
   	    VALUES ('Aruba.Business.DTO.ChangeServiceDomain', 'Variant', 1, '1|2|3', 2);
	end
  else
	begin
	  update ValidationRules SET ValidationRegex='1|2|3' 
		WHERE EntityName='Aruba.Business.DTO.ChangeServiceDomain' AND PropertyName='Variant';
	end

DECLARE @VR1 int, @VR2 int;
	select @VR1 = v1.ValidationRuleID, @VR2 = v2.ValidationRuleID from ValidationRules v1
		INNER JOIN ValidationRules v2 ON v1.ValidationRuleID = v2.ReferencePropertyValidationRuleID
		INNER JOIN ValidationRules v3 ON v2.ValidationRuleID = v3.ReferencePropertyValidationRuleID
		WHERE v1.PropertyName='Variant' AND v1.ValidationRegex = '2|3'  AND v2.PropertyName = 'DomainName' AND v3.PropertyName = 'DomainId'
	if (@VR2 is not null AND @VR1 is not null)
		begin
			DELETE FROM ValidationRules WHERE ReferencePropertyValidationRuleID = @VR2;
			DELETE FROM ValidationRules WHERE ValidationRuleID = @VR2;
			DELETE FROM ValidationRules WHERE ValidationRuleID = @VR1;
		end		
	
	INSERT INTO ValidationRules (EntityName, PropertyName, IsMandatory, ValidationRegex, ErrorCodeID) 
		VALUES ('*', 'Variant', 0, '2|3', 2);
	SELECT @ValidationID = ValidationRuleId from ValidationRules where EntityName='*' AND PropertyName='Variant' AND ValidationRegex = '2|3'
	INSERT INTO ValidationRules (EntityName, PropertyName, IsMandatory, ValidationRegex, ErrorCodeID, ReferencePropertyValidationRuleID) 
		VALUES ('*', 'DomainName', 0, '^$', 2, @ValidationID);
	SELECT @ValidationID = ValidationRuleId from ValidationRules where EntityName='*' AND PropertyName='DomainName' AND ValidationRegex = '^$'
	INSERT INTO ValidationRules (EntityName, PropertyName, IsMandatory, ValidationRegex, ErrorCodeID, ReferencePropertyValidationRuleID) 
		VALUES ('Aruba.Business.DTO.ChangeServiceDomain', 'DomainId', 1, '^([1-9][0-9]+|[1-9])$', 2, @ValidationID);
	
	
	select @VR1 = v1.ValidationRuleID, @VR2 = v2.ValidationRuleID from ValidationRules v1
		INNER JOIN ValidationRules v2 ON v1.ValidationRuleID = v2.ReferencePropertyValidationRuleID
		INNER JOIN ValidationRules v3 ON v2.ValidationRuleID = v3.ReferencePropertyValidationRuleID
		WHERE v1.PropertyName='Variant' AND v1.ValidationRegex = '3'  AND v2.PropertyName = 'DomainId' AND v3.PropertyName = 'DomainName'
	if (@VR2 is not null AND @VR1 is not null)
		begin
			DELETE FROM ValidationRules WHERE ReferencePropertyValidationRuleID = @VR2;
			DELETE FROM ValidationRules WHERE ValidationRuleID = @VR2;
			DELETE FROM ValidationRules WHERE ValidationRuleID = @VR1;
		end	
		
	INSERT INTO ValidationRules (EntityName, PropertyName, IsMandatory, ValidationRegex, ErrorCodeID) 
		VALUES ('*', 'Variant', 0, '3', 2);
	SELECT @ValidationID = ValidationRuleId from ValidationRules where EntityName='*' AND PropertyName='Variant' AND ValidationRegex = '3'
	INSERT INTO ValidationRules (EntityName, PropertyName, IsMandatory, ValidationRegex, ErrorCodeID, ReferencePropertyValidationRuleID) 
		VALUES ('*', 'DomainId', 0, '^$', 2, @ValidationID);
	SELECT @ValidationID = ValidationRuleId from ValidationRules where EntityName='*' AND PropertyName='DomainId' AND ValidationRegex = '^$'
	INSERT INTO ValidationRules (EntityName, PropertyName, IsMandatory, ValidationRegex, ErrorCodeID, ReferencePropertyValidationRuleID) 
		VALUES ('Aruba.Business.DTO.ChangeServiceDomain', 'DomainName', 1, '(?=^.{4,48}$)(^((?!-)[a-zA-Z0-9-]{0,62}[a-zA-Z0-9]\.)+[a-zA-Z]{2,63}$)', 23, @ValidationID);
	
	select @VR1 = v1.ValidationRuleID, @VR2 = v2.ValidationRuleID from ValidationRules v1
		INNER JOIN ValidationRules v2 ON v1.ValidationRuleID = v2.ReferencePropertyValidationRuleID
		INNER JOIN ValidationRules v3 ON v2.ValidationRuleID = v3.ReferencePropertyValidationRuleID
		WHERE v1.PropertyName='Variant' AND v1.ValidationRegex = '2|3'  AND v2.PropertyName = 'DomainId' AND v3.PropertyName = 'DomainName'
	if (@VR2 is not null AND @VR1 is not null)
		begin
			DELETE FROM ValidationRules WHERE ReferencePropertyValidationRuleID = @VR2;
			DELETE FROM ValidationRules WHERE ValidationRuleID = @VR2;
			DELETE FROM ValidationRules WHERE ValidationRuleID = @VR1;
		end	

	INSERT INTO ValidationRules (EntityName, PropertyName, IsMandatory, ValidationRegex, ErrorCodeID) 
		VALUES ('*', 'Variant', 0, '2|3', 2);
	SELECT @ValidationID = ValidationRuleId from ValidationRules where EntityName='*' AND PropertyName='Variant' AND ValidationRegex = '2|3'
	INSERT INTO ValidationRules (EntityName, PropertyName, IsMandatory, ValidationRegex, ErrorCodeID, ReferencePropertyValidationRuleID) 
		VALUES ('*', 'DomainId', 1, '^.+$', 2, @ValidationID);
	SELECT @ValidationID = ValidationRuleId from ValidationRules where EntityName='*' AND PropertyName='DomainId' AND ValidationRegex = '^.+$'
	
	INSERT INTO ValidationRules (EntityName, PropertyName, IsMandatory, ValidationRegex, ErrorCodeID, ReferencePropertyValidationRuleID) 
	  VALUES ('Aruba.Business.DTO.ChangeServiceDomain', 'DomainName', 0, '^$', 26, @ValidationID);
    
	
	DELETE from ValidationRules WHERE ReferencePropertyValidationRuleID = 
		(select ValidationRuleID from ValidationRules WHERE EntityName = '*' AND PropertyName = 'Variant' AND ValidationRegex = '1')
	DELETE FROM ValidationRules WHERE EntityName = '*' AND PropertyName = 'Variant' AND ValidationRegex = '1'

	INSERT INTO ValidationRules (EntityName, PropertyName, IsMandatory, ValidationRegex, ErrorCodeID) 
		VALUES ('*', 'Variant', 0, '1', 2);
	SELECT @ValidationID = ValidationRuleId from ValidationRules where EntityName='*' AND PropertyName='Variant' AND ValidationRegex = '1'
	INSERT INTO ValidationRules (EntityName, PropertyName, IsMandatory, ValidationRegex, ErrorCodeID, ReferencePropertyValidationRuleID) 
		VALUES ('Aruba.Business.DTO.ChangeServiceDomain', 'SubDomainName', 1, '^[a-zA-Z0-9]+[a-zA-Z0-9-]*[a-zA-Z0-9]+$|^[a-zA-Z0-9]+$', 23, @ValidationID);
	INSERT INTO ValidationRules (EntityName, PropertyName, IsMandatory, ValidationRegex, ErrorCodeID, ReferencePropertyValidationRuleID) 
		VALUES ('Aruba.Business.DTO.ChangeServiceDomain', 'SubDomainName', 0, '\b(?!smtp\b)\w+', 24, @ValidationID);
	INSERT INTO ValidationRules (EntityName, PropertyName, IsMandatory, ValidationRegex, ErrorCodeID, ReferencePropertyValidationRuleID) 
		VALUES ('Aruba.Business.DTO.ChangeServiceDomain', 'SubDomainName', 0, '\b(?!www\b)\w+', 24, @ValidationID);
	INSERT INTO ValidationRules (EntityName, PropertyName, IsMandatory, ValidationRegex, ErrorCodeID, ReferencePropertyValidationRuleID) 
		VALUES ('Aruba.Business.DTO.ChangeServiceDomain', 'SubDomainName', 0, '\b(?!mx\b)\w+', 24, @ValidationID);
	INSERT INTO ValidationRules (EntityName, PropertyName, IsMandatory, ValidationRegex, ErrorCodeID, ReferencePropertyValidationRuleID) 
		VALUES ('Aruba.Business.DTO.ChangeServiceDomain', 'SubDomainName', 0, '\b(?!pop3\b)\w+', 24, @ValidationID);
	INSERT INTO ValidationRules (EntityName, PropertyName, IsMandatory, ValidationRegex, ErrorCodeID, ReferencePropertyValidationRuleID) 
		VALUES ('Aruba.Business.DTO.ChangeServiceDomain', 'SubDomainName', 0, '\b(?!statistiche\b)\w+', 24, @ValidationID);
	INSERT INTO ValidationRules (EntityName, PropertyName, IsMandatory, ValidationRegex, ErrorCodeID, ReferencePropertyValidationRuleID) 
		VALUES ('Aruba.Business.DTO.ChangeServiceDomain', 'SubDomainName', 0, '\b(?!mail\b)\w+', 24, @ValidationID);
	INSERT INTO ValidationRules (EntityName, PropertyName, IsMandatory, ValidationRegex, ErrorCodeID, ReferencePropertyValidationRuleID) 
		VALUES ('Aruba.Business.DTO.ChangeServiceDomain', 'SubDomainName', 0, '\b(?!fotoalbum\b)\w+', 24, @ValidationID);
	INSERT INTO ValidationRules (EntityName, PropertyName, IsMandatory, ValidationRegex, ErrorCodeID, ReferencePropertyValidationRuleID) 
		VALUES ('Aruba.Business.DTO.ChangeServiceDomain', 'SubDomainName', 0, '\b(?!ftp\b)\w+', 24, @ValidationID);
	INSERT INTO ValidationRules (EntityName, PropertyName, IsMandatory, ValidationRegex, ErrorCodeID, ReferencePropertyValidationRuleID) 
		VALUES ('Aruba.Business.DTO.ChangeServiceDomain', 'SubDomainName', 0, '\b(?!ftplnx\b)\w+', 24, @ValidationID);
	INSERT INTO ValidationRules (EntityName, PropertyName, IsMandatory, ValidationRegex, ErrorCodeID, ReferencePropertyValidationRuleID) 
		VALUES ('Aruba.Business.DTO.ChangeServiceDomain', 'SubDomainName', 0, '\b(?!localhost\b)\w+', 24, @ValidationID);
	INSERT INTO ValidationRules (EntityName, PropertyName, IsMandatory, ValidationRegex, ErrorCodeID, ReferencePropertyValidationRuleID) 
		VALUES ('Aruba.Business.DTO.ChangeServiceDomain', 'SubDomainName', 0, '\b(?!sms\b)\w+', 24, @ValidationID);
	INSERT INTO ValidationRules (EntityName, PropertyName, IsMandatory, ValidationRegex, ErrorCodeID, ReferencePropertyValidationRuleID) 
		VALUES ('Aruba.Business.DTO.ChangeServiceDomain', 'SubDomainName', 0, '\b(?!admin\b)\w+', 24, @ValidationID);
	INSERT INTO ValidationRules (EntityName, PropertyName, IsMandatory, ValidationRegex, ErrorCodeID, ReferencePropertyValidationRuleID) 
		VALUES ('Aruba.Business.DTO.ChangeServiceDomain', 'SubDomainName', 0, '\b(?!webmail\b)\w+', 24, @ValidationID);
	INSERT INTO ValidationRules (EntityName, PropertyName, IsMandatory, ValidationRegex, ErrorCodeID, ReferencePropertyValidationRuleID) 
		VALUES ('Aruba.Business.DTO.ChangeServiceDomain', 'SubDomainName', 0, '\b(?!pannello\b)\w+', 24, @ValidationID);
	INSERT INTO ValidationRules (EntityName, PropertyName, IsMandatory, ValidationRegex, ErrorCodeID, ReferencePropertyValidationRuleID) 
		VALUES ('Aruba.Business.DTO.ChangeServiceDomain', 'SubDomainName', 0, '\b(?!lnx\b)\w+', 24, @ValidationID);
	INSERT INTO ValidationRules (EntityName, PropertyName, IsMandatory, ValidationRegex, ErrorCodeID, ReferencePropertyValidationRuleID) 
		VALUES ('Aruba.Business.DTO.ChangeServiceDomain', 'SubDomainName', 0, '\b(?!win\b)\w+', 24, @ValidationID);
	INSERT INTO ValidationRules (EntityName, PropertyName, IsMandatory, ValidationRegex, ErrorCodeID, ReferencePropertyValidationRuleID) 
		VALUES ('Aruba.Business.DTO.ChangeServiceDomain', 'SubDomainName', 0, '\b(?!nuke\b)\w+', 24, @ValidationID);
	INSERT INTO ValidationRules (EntityName, PropertyName, IsMandatory, ValidationRegex, ErrorCodeID, ReferencePropertyValidationRuleID) 
		VALUES ('Aruba.Business.DTO.ChangeServiceDomain', 'SubDomainName', 0, '\b(?!pec\b)\w+', 24, @ValidationID);
	INSERT INTO ValidationRules (EntityName, PropertyName, IsMandatory, ValidationRegex, ErrorCodeID, ReferencePropertyValidationRuleID) 
		VALUES ('Aruba.Business.DTO.ChangeServiceDomain', 'SubDomainName', 0, '\b(?!blog\b)\w+', 24, @ValidationID);
	INSERT INTO ValidationRules (EntityName, PropertyName, IsMandatory, ValidationRegex, ErrorCodeID, ReferencePropertyValidationRuleID) 
		VALUES ('Aruba.Business.DTO.ChangeServiceDomain', 'SubDomainName', 0, '\b(?!albumdigital\b)\w+', 24, @ValidationID);
	INSERT INTO ValidationRules (EntityName, PropertyName, IsMandatory, ValidationRegex, ErrorCodeID, ReferencePropertyValidationRuleID) 
		VALUES ('Aruba.Business.DTO.ChangeServiceDomain', 'SubDomainName', 0, '\b(?!stat\b)\w+', 24, @ValidationID);
	INSERT INTO ValidationRules (EntityName, PropertyName, IsMandatory, ValidationRegex, ErrorCodeID, ReferencePropertyValidationRuleID) 
		VALUES ('Aruba.Business.DTO.ChangeServiceDomain', 'SubDomainName', 0, '\b(?!statwin\b)\w+', 24, @ValidationID);
	INSERT INTO ValidationRules (EntityName, PropertyName, IsMandatory, ValidationRegex, ErrorCodeID, ReferencePropertyValidationRuleID) 
		VALUES ('Aruba.Business.DTO.ChangeServiceDomain', 'SubDomainName', 0, '\b(?!statlnx\b)\w+', 24, @ValidationID);						
			