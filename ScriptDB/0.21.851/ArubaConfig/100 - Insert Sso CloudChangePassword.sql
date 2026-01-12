use ArubaConfig  

  if not exists (select 1 from SSODestinationServices where ServiceName='cloudChangePassword')
	insert into SSODestinationServices
		([ServiceName],[CompanyID],[CompanyCode],[BrandID],[BrandCode],[DestinationHttpMethod],
		 [DestinationUrl],[RequiredBrandCodes],[RequiredSubjectTypes],[RequiredRoles]) 
	values ('cloudChangePassword',1,'ARUBA',2,'Aruba','GET','https://admin.services.cloud.it/ChangePasswordByResetCode.aspx',null,null,null)	 
	else
	UPDATE [dbo].SSODestinationServices
	SET [ServiceName] = 'cloudChangePassword'
      ,[CompanyID] = 1
      ,[CompanyCode] = 'ARUBA'
      ,[BrandID] = 2
      ,[BrandCode] = 'Aruba'
      ,[DestinationHttpMethod] = 'GET'
      ,[DestinationUrl] = 'https://admin.services.cloud.it/ChangePasswordByResetCode.aspx'
      ,[RequiredBrandCodes] = null
      ,[RequiredSubjectTypes] = null
      ,[RequiredRoles] = null
	where ServiceName = 'cloudChangePassword'
      

	