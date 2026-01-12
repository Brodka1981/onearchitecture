use ArubaConfig  

  if not exists (select 1 from SSODestinationServices where ServiceName='cloudTechnicPanel')
	insert into SSODestinationServices
		([ServiceName],[CompanyID],[CompanyCode],[BrandID],[BrandCode],[DestinationHttpMethod],
		 [DestinationUrl],[RequiredBrandCodes],[RequiredSubjectTypes],[RequiredRoles]) 
	values ('cloudTechnicPanel',1,'ARUBA',2,'Aruba','POST','',null,null,null)	 
	else
	UPDATE [dbo].SSODestinationServices
	SET [ServiceName] = 'cloudTechnicPanel'
      ,[CompanyID] = 1
      ,[CompanyCode] = 'ARUBA'
      ,[BrandID] = 2
      ,[BrandCode] = 'Aruba'
      ,[DestinationHttpMethod] = 'POST'
      ,[DestinationUrl] = ''
      ,[RequiredBrandCodes] = null
      ,[RequiredSubjectTypes] = null
      ,[RequiredRoles] = null
	where ServiceName = 'cloudTechnicPanel'
	