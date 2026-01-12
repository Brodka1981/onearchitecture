use ArubaConfig  

  if not exists (select 1 from SSODestinationServices where ServiceName='office365Renew')
	insert into SSODestinationServices
		([ServiceName],[CompanyID],[CompanyCode],[BrandID],[BrandCode],[DestinationHttpMethod],
		 [DestinationUrl],[RequiredBrandCodes],[RequiredSubjectTypes],[RequiredRoles]) 
	values ('office365Renew',1,'ARUBA',2,'Aruba','POST','https://cart.aruba.it/start/Aruba/Office365Renew/IT',null,null,null)	 

	
	
if not exists (select 1 from SSODestinationParameters where ServiceName='office365Renew' AND ParameterName='RenewInfo')
	insert into SSODestinationParameters
		([ServiceName],[CompanyID],[CompanyCode],[BrandID],[BrandCode],[ParameterName],[ParameterValue]) 
	values ('office365Renew',1,'ARUBA',2,'Aruba','RenewInfo','%renewInfo%')	 
	
if not exists (select 1 from SSODestinationParameters where ServiceName='office365Renew' AND ParameterName='AuthenticationInfo')
	insert into SSODestinationParameters
		([ServiceName],[CompanyID],[CompanyCode],[BrandID],[BrandCode],[ParameterName],[ParameterValue]) 
	values ('office365Renew',1,'ARUBA',2,'Aruba','AuthenticationInfo','%authenticationInfo%')	 