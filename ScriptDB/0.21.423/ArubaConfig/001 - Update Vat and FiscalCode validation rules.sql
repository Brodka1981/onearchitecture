use [ArubaConfig];

update [dbo].[ValidationRules] set IsMandatory = 1 
where EntityName = 'Aruba.Business.DTO.Customer' and PropertyName = 'ContactData.VatNumber1'
and ValidationRegex = '^(IT)?[0-9]{11,11}$'

  
update [dbo].[ValidationRules] set IsMandatory = 1 
where EntityName = 'Aruba.Business.DTO.Customer' and PropertyName = 'ContactData.FiscalCode'
and ValidationRegex = '^(IT)?[0-9]{11,11}$'

