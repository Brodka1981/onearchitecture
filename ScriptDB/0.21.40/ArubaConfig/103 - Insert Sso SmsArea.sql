use ArubaConfig  

  if not exists (select 1 from SSODestinationServices where ServiceName='smsArea')
	insert into SSODestinationServices
		([ServiceName],[CompanyID],[CompanyCode],[BrandID],[BrandCode],[DestinationHttpMethod],
		 [DestinationUrl],[RequiredBrandCodes],[RequiredSubjectTypes],[RequiredRoles]) 
	values ('smsArea',1,'ARUBA',2,'Aruba','POST','https://customerarea.aruba.it',null,null,null)	 
	else
	UPDATE [dbo].SSODestinationServices
		SET [ServiceName] = 'smsArea'
	      ,[CompanyID] = 1
	      ,[CompanyCode] = 'ARUBA'
	      ,[BrandID] = 2
	      ,[BrandCode] = 'Aruba'
	      ,[DestinationHttpMethod] = 'POST'
	      ,[DestinationUrl] = 'https://customerarea.aruba.it'
	      ,[RequiredBrandCodes] = null
	      ,[RequiredSubjectTypes] = null
	      ,[RequiredRoles] = null
	where ServiceName = 'smsArea'
