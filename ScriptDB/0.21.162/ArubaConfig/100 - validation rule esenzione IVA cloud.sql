use ArubaConfig

update [ArubaConfig].[dbo].[ValidationRules]
   set IsMandatory = 0
 where EntityName = 'Aruba.Business.DTO.Customer'
   and PropertyName = 'ContactData.VatNumber1'
   and ErrorCodeID = (SELECT ErrorCodeId FROM [ArubaConfig].[dbo].[ErrorCodes] where ErrorCode = '17')
   and CustomValidationKey = 'VatValidator{validateCheck:true, remoteCheck:true, countryCode:#ContactData.CountryCode, legalEntity:#ContactData.SubjectLegalTypeID}'
   and IsMandatory = 1

update [ArubaConfig].[dbo].[ValidationRules]
   set IsMandatory = 0
where EntityName = 'Aruba.Business.DTO.Customer'
   and PropertyName = 'ContactData.FiscalCode'
   and ErrorCodeID = (SELECT ErrorCodeId FROM [ArubaConfig].[dbo].[ErrorCodes] where ErrorCode = '16')   
   and IsMandatory = 1
