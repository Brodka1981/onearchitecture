use ArubaConfig

UPDATE [ValidationRules] 
SET [CustomValidationKey] = 'FiscalCodeValidatorLite{validateCheck:true, remoteCheck:true, name: #ContactData.FirstName, surname: #ContactData.LastName, birthDate: #ContactData.BirthDate, sex: #ContactData.Gender, city: #ContactData.BirthCityCode, province: #ContactData.BirthProvinceCode, countryCode:#ContactData.BirthCountryCode, legalEntity:#ContactData.SubjectLegalTypeID}'
WHERE [EntityName] = 'Aruba.Business.DTO.Customer'
AND [PropertyName] = 'ContactData.FiscalCode'
AND [IsMandatory] = 1
AND [ValidationRegex] = '^([A-Za-z]{6}[0-9LMNPQRSTUVlmnpqrstuv]{2}[A-Za-z]{1}[0-9LMNPQRSTUVlmnpqrstuv]{2}[A-Za-z]{1}[0-9LMNPQRSTUVlmnpqrstuv]{3}[A -Za-z]{1})$'
AND [CustomValidationKey] IS NOT NULL