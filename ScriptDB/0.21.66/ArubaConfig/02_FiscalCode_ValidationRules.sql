use ArubaConfig  
go

if not exists (select 1 FROM ErrorCodes WHERE ErrorCodeID IN (21,22))
begin
SET IDENTITY_INSERT [dbo].[ErrorCodes] ON 

INSERT ErrorCodes ([ErrorCodeID], [ErrorCodeFamilyID], [ErrorCode], [Description]) VALUES (21, 1, N'19', N'Invalid fiscal code format for foreigner')
INSERT ErrorCodes ([ErrorCodeID], [ErrorCodeFamilyID], [ErrorCode], [Description]) VALUES (22, 1, N'20', N'Length of the fiscal code must be between 1-14 characters')

SET IDENTITY_INSERT [dbo].[ErrorCodes] OFF
end

  if not exists (select 1 from ValidationRules where EntityName='Aruba.Business.DTO.FiscalCodeValidationData' AND PropertyName='FiscalCode' AND ErrorCodeID = 22) 
	begin
	  INSERT INTO ValidationRules (EntityName, PropertyName, IsMandatory, ValidationRegex, ErrorCodeID) 
   	    VALUES ('Aruba.Business.DTO.FiscalCodeValidationData', 'FiscalCode', 1, '^.{1,14}$', 22);
	end
  else
	begin
	  update ValidationRules SET ValidationRegex='^.{1,14}$' 
		WHERE EntityName='Aruba.Business.DTO.FiscalCodeValidationData' AND PropertyName='FiscalCode' AND ErrorCodeID = 22;
	end  
	
CREATE TABLE #REG_DICTIONARY (
	CountryCode varchar(10) not null,
	ReqExp varchar(100) not null
)

INSERT INTO #REG_DICTIONARY (CountryCode, ReqExp) VALUES ('AT','^(AT)?U[0-9]{8}$');
INSERT INTO #REG_DICTIONARY (CountryCode, ReqExp) VALUES ('BE','^(BE)?0[0-9]{9}$');
INSERT INTO #REG_DICTIONARY (CountryCode, ReqExp) VALUES ('CY','^(CY)?[0-9]{8}[a-zA-Z]?$');
INSERT INTO #REG_DICTIONARY (CountryCode, ReqExp) VALUES ('DK','^(DK)?[0-9]{8}$');
INSERT INTO #REG_DICTIONARY (CountryCode, ReqExp) VALUES ('EE','^(EE)?[0-9]{9}$');
INSERT INTO #REG_DICTIONARY (CountryCode, ReqExp) VALUES ('FI','^(FI)?[0-9]{8}$');
INSERT INTO #REG_DICTIONARY (CountryCode, ReqExp) VALUES ('FR','^(FR)?[0-9A-Za-z]{2}[0-9]{9}$');
INSERT INTO #REG_DICTIONARY (CountryCode, ReqExp) VALUES ('DE','^(DE)?[0-9]{9}$');
INSERT INTO #REG_DICTIONARY (CountryCode, ReqExp) VALUES ('GR','^(EL)?[0-9]{9}$');
INSERT INTO #REG_DICTIONARY (CountryCode, ReqExp) VALUES ('IE','^(IE)?([0-9][A-Za-z0-9][0-9]{5}[A-Za-z]|[0-9]{7}[A-Za-z]{2})$');
INSERT INTO #REG_DICTIONARY (CountryCode, ReqExp) VALUES ('LV','^(LV)?[0-9]{11}$');
INSERT INTO #REG_DICTIONARY (CountryCode, ReqExp) VALUES ('LT','^(LT)?([0-9]{9}|[0-9]{12})$');
INSERT INTO #REG_DICTIONARY (CountryCode, ReqExp) VALUES ('LU','^(LU)?[0-9]{8}$');
INSERT INTO #REG_DICTIONARY (CountryCode, ReqExp) VALUES ('MT','^(MT)?[0-9]{8}$');
INSERT INTO #REG_DICTIONARY (CountryCode, ReqExp) VALUES ('NL','^(NL)?[0-9]{9}B[0-9]{2}$');
INSERT INTO #REG_DICTIONARY (CountryCode, ReqExp) VALUES ('PL','^(PL)?[0-9]{10}$');
INSERT INTO #REG_DICTIONARY (CountryCode, ReqExp) VALUES ('PT','^(PT)?[0-9]{9}$');
INSERT INTO #REG_DICTIONARY (CountryCode, ReqExp) VALUES ('GB','^(GB)?([0-9]{9}([0-9]{3})?|GD[0-9]{3}|HA[0-9]{3})$');
INSERT INTO #REG_DICTIONARY (CountryCode, ReqExp) VALUES ('CZ','^(CZ)?[0-9]{8,10}$');
INSERT INTO #REG_DICTIONARY (CountryCode, ReqExp) VALUES ('RO','^(RO)?[0-9]{2,10}$"');
INSERT INTO #REG_DICTIONARY (CountryCode, ReqExp) VALUES ('SK','^(SK)?[0-9]{10}$');
INSERT INTO #REG_DICTIONARY (CountryCode, ReqExp) VALUES ('SI','^(SI)?[0-9]{8}$');
INSERT INTO #REG_DICTIONARY (CountryCode, ReqExp) VALUES ('ES','^((ES)?[a-zA-Z][0-9]{7}[a-zA-Z-0-9]$)|((ES)?[a-zA-Z][0-9]{7}[a-zA-Z]$)|((ES)?[0-9]{8}[a-zA-Z]$)');
INSERT INTO #REG_DICTIONARY (CountryCode, ReqExp) VALUES ('SE','^(SE)?[0-9]{12}$');
INSERT INTO #REG_DICTIONARY (CountryCode, ReqExp) VALUES ('HU','^(HU)?[0-9]{8}$');
INSERT INTO #REG_DICTIONARY (CountryCode, ReqExp) VALUES ('BG','^(BG)?[0-9]{9,10}$');
INSERT INTO #REG_DICTIONARY (CountryCode, ReqExp) VALUES ('HR','^(HR)?[0-9]{11}$');

DECLARE @CountryCode varchar(10), @ReqExp varchar(100);
DECLARE RegExp_Cursor CURSOR FOR
	SELECT CountryCode, ReqExp FROM #REG_DICTIONARY;
OPEN RegExp_Cursor;
FETCH NEXT FROM RegExp_Cursor INTO @CountryCode, @ReqExp
WHILE @@FETCH_STATUS = 0
   BEGIN
      if not exists (select 1 from ValidationRules vr1, ValidationRules vr2  where vr1.EntityName='Aruba.Business.DTO.FiscalCodeValidationData' AND vr1.PropertyName='FiscalCode' 
				AND vr1.ReferencePropertyValidationRuleID = vr2.ValidationRuleID AND vr2.ValidationRegex = @CountryCode)
			begin
				  INSERT INTO ValidationRules (EntityName, PropertyName, IsMandatory, ValidationRegex, ErrorCodeID) 
					VALUES ('*', 'CountryCode', 0, @CountryCode, 21);
				  DECLARE @ValidationID INT = (SELECT ValidationRuleId from ValidationRules where EntityName='*' AND PropertyName='CountryCode' AND ValidationRegex = @CountryCode)
				  INSERT INTO ValidationRules (EntityName, PropertyName, IsMandatory, ValidationRegex, ErrorCodeID, ReferencePropertyValidationRuleID) 
					VALUES ('Aruba.Business.DTO.FiscalCodeValidationData', 'FiscalCode', 1, @ReqExp, 21, @ValidationID);
			end
	  else
			begin
				update ValidationRules SET ValidationRegex=@ReqExp WHERE ValidationRuleID = 
						(select vr1.ValidationRuleID from ValidationRules vr1, ValidationRules vr2  
							where vr1.EntityName='Aruba.Business.DTO.FiscalCodeValidationData' AND vr1.PropertyName='FiscalCode' 
							AND vr1.ReferencePropertyValidationRuleID = vr2.ValidationRuleID AND vr2.ValidationRegex = @CountryCode );
			end       
      FETCH NEXT FROM RegExp_Cursor INTO @CountryCode, @ReqExp;
   END;

CLOSE RegExp_Cursor;
DEALLOCATE RegExp_Cursor;
DROP TABLE #REG_DICTIONARY 
