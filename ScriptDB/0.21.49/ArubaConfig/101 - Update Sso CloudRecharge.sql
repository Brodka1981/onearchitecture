use ArubaConfig  

  if not exists (select 1 from SSODestinationServices where ServiceName='cloudRecharge')
	insert into SSODestinationServices
		([ServiceName],[CompanyID],[CompanyCode],[BrandID],[BrandCode],[DestinationHttpMethod],
		 [DestinationUrl],[RequiredBrandCodes],[RequiredSubjectTypes],[RequiredRoles]) 
	values ('cloudRecharge',1,'ARUBA',2,'Aruba','POST','http://cart.cloud.it/Sso/Request',null,null,null)	 
	else
	UPDATE [dbo].SSODestinationServices
	SET [ServiceName] = 'cloudRecharge'
      ,[CompanyID] = 1
      ,[CompanyCode] = 'ARUBA'
      ,[BrandID] = 2
      ,[BrandCode] = 'Aruba'
      ,[DestinationHttpMethod] = 'POST'
      ,[DestinationUrl] = 'http://cart.cloud.it/Sso/Request'
      ,[RequiredBrandCodes] = null
      ,[RequiredSubjectTypes] = null
      ,[RequiredRoles] = null
	where ServiceName = 'cloudRecharge'
	
	
if not exists (select 1 from SSODestinationParameters where ServiceName='cloudRecharge' AND ParameterName='AuthenticationInfo')
	insert into SSODestinationParameters
		([ServiceName],[CompanyID],[CompanyCode],[BrandID],[BrandCode],[ParameterName],[ParameterValue]) 
	values ('cloudRecharge',1,'ARUBA',2,'Aruba','AuthenticationInfo','%authenticationInfo%')	 
else
UPDATE [dbo].[SSODestinationParameters]
   SET [ServiceName] = 'cloudRecharge'
      ,[CompanyID] = 1
      ,[CompanyCode] = 'ARUBA'
      ,[BrandID] = 2
      ,[BrandCode] = 'Aruba'
      ,[ParameterName] = 'AuthenticationInfo'
      ,[ParameterValue] = '%authenticationInfo%'
	 where ServiceName='cloudRecharge' AND ParameterName='AuthenticationInfo'
	 
	 
 if not exists (select 1 from SSODestinationParameters where ServiceName='cloudRecharge' AND ParameterName='areaName')
	insert into SSODestinationParameters
		([ServiceName],[CompanyID],[CompanyCode],[BrandID],[BrandCode],[ParameterName],[ParameterValue]) 
	values ('cloudRecharge',1,'ARUBA',2,'Aruba','areaName','%areaName%')	 
else
UPDATE [dbo].[SSODestinationParameters]
   SET [ServiceName] = 'cloudRecharge'
      ,[CompanyID] = 1
      ,[CompanyCode] = 'ARUBA'
      ,[BrandID] = 2
      ,[BrandCode] = 'Aruba'
      ,[ParameterName] = 'areaName'
      ,[ParameterValue] = '%areaName%'
	 where ServiceName='cloudRecharge' AND ParameterName='areaName'
	 
	 
	  if not exists (select 1 from SSODestinationParameters where ServiceName='cloudRecharge' AND ParameterName='workflowName')
	insert into SSODestinationParameters
		([ServiceName],[CompanyID],[CompanyCode],[BrandID],[BrandCode],[ParameterName],[ParameterValue]) 
	values ('cloudRecharge',1,'ARUBA',2,'Aruba','workflowName','%workflowName%')	 
else
UPDATE [dbo].[SSODestinationParameters]
   SET [ServiceName] = 'cloudRecharge'
      ,[CompanyID] = 1
      ,[CompanyCode] = 'ARUBA'
      ,[BrandID] = 2
      ,[BrandCode] = 'Aruba'
      ,[ParameterName] = 'workflowName'
      ,[ParameterValue] = '%workflowName%'
	 where ServiceName='cloudRecharge' AND ParameterName='workflowName'