use ArubaConfig  

  if not exists (select 1 from SSODestinationServices where ServiceName='freeinternet_reset_password')
	insert into SSODestinationServices
		([ServiceName],[CompanyID],[CompanyCode],[BrandID],[BrandCode],[DestinationHttpMethod],
		 [DestinationUrl],[RequiredBrandCodes],[RequiredSubjectTypes],[RequiredRoles]) 
	values ('freeinternet_reset_password',1,'ARUBA',2,'Aruba','GET','http://free.aruba.it/anagrafica/ResetPassword.aspx?k=%token%',null,null,null)	 
	