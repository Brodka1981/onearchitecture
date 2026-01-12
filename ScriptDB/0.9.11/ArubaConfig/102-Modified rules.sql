use ArubaConfig
    
update [ValidationRules]
   set IsMandatory = 0, ValidationRegex = '^(?=.*\d)([0-9./\\\-_: 0-9]){6,17}$|^$'
 where PropertyName like '%mobile%'
   and (EntityName = 'Aruba.Business.DTO.Customer' or 
	EntityName = 'Aruba.Business.DTO.ModifiedCustomer')

 update ValidationRules
 set IsMandatory = 0
 where PropertyName like '%birth%'
 and EntityName = 'Aruba.Business.DTO.Customer'
 
 update ValidationRules
    set ErrorCodeID=12
  where EntityName like 'Aruba.Business.DTO.Customer'
    and PropertyName = 'ContactData.Email'
 
 update ValidationRules
    set IsMandatory = 0,
	    ValidationRegex = '^(?=.*\d)([0-9./\\_:0-9]){6,17}$|^$'
  where PropertyName='ContactData.PhoneNumber'
    and EntityName = 'Aruba.Business.DTO.Customer'

 update ValidationRules
    set IsMandatory = 0,
	    ValidationRegex = '^(?=.*\d)([0-9./\\_:0-9]){6,17}$|^$'
  where PropertyName='ContactData.PhoneNumber'
    and EntityName = 'Aruba.Business.DTO.ModifiedCustomer'