use ArubaConfig  

  if not exists (select 1 from SSODestinationServices where ServiceName='smsCart')
	insert into SSODestinationServices
		([ServiceName],[CompanyID],[CompanyCode],[BrandID],[BrandCode],[DestinationHttpMethod],
		 [DestinationUrl],[RequiredBrandCodes],[RequiredSubjectTypes],[RequiredRoles]) 
	values ('smsCart',1,'ARUBA',2,'Aruba','POST','https://cart.aruba.it/Sso/SmsCartRequest',null,null,null)	 
	else
	UPDATE [dbo].SSODestinationServices
		SET [ServiceName] = 'smsCart'
	      ,[CompanyID] = 1
	      ,[CompanyCode] = 'ARUBA'
	      ,[BrandID] = 2
	      ,[BrandCode] = 'Aruba'
	      ,[DestinationHttpMethod] = 'POST'
	      ,[DestinationUrl] = 'https://cart.aruba.it/Sso/SmsCartRequest'
	      ,[RequiredBrandCodes] = null
	      ,[RequiredSubjectTypes] = null
	      ,[RequiredRoles] = null
	where ServiceName = 'smsCart'
