use ArubaConfig  

  if not exists (select 1 from SSODestinationServices where ServiceName='smsAddOrRecharge')
	insert into SSODestinationServices
		([ServiceName],[CompanyID],[CompanyCode],[BrandID],[BrandCode],[DestinationHttpMethod],
		 [DestinationUrl],[RequiredBrandCodes],[RequiredSubjectTypes],[RequiredRoles]) 
	values ('smsAddOrRecharge',1,'ARUBA',2,'Aruba','POST','https://cart.aruba.it/Sso/Request',null,null,null)	 
	else
	UPDATE [dbo].SSODestinationServices
	SET [ServiceName] = 'smsAddOrRecharge'
      ,[CompanyID] = 1
      ,[CompanyCode] = 'ARUBA'
      ,[BrandID] = 2
      ,[BrandCode] = 'Aruba'
      ,[DestinationHttpMethod] = 'POST'
      ,[DestinationUrl] = 'https://cart.aruba.it/Sso/Request'
      ,[RequiredBrandCodes] = null
      ,[RequiredSubjectTypes] = null
      ,[RequiredRoles] = null
	where ServiceName = 'smsAddOrRecharge'
	
	
if not exists (select 1 from SSODestinationParameters where ServiceName='smsAddOrRecharge' AND ParameterName='AuthenticationInfo')
	insert into SSODestinationParameters
		([ServiceName],[CompanyID],[CompanyCode],[BrandID],[BrandCode],[ParameterName],[ParameterValue]) 
	values ('smsAddOrRecharge',1,'ARUBA',2,'Aruba','AuthenticationInfo','%authenticationInfo%')	 
else
UPDATE [dbo].[SSODestinationParameters]
   SET [ServiceName] = 'smsAddOrRecharge'
      ,[CompanyID] = 1
      ,[CompanyCode] = 'ARUBA'
      ,[BrandID] = 2
      ,[BrandCode] = 'Aruba'
      ,[ParameterName] = 'AuthenticationInfo'
      ,[ParameterValue] = '%authenticationInfo%'
	 where ServiceName='smsAddOrRecharge' AND ParameterName='AuthenticationInfo'
	 
	 
if not exists (select 1 from SSODestinationParameters where ServiceName='smsAddOrRecharge' AND ParameterName='areaName')
	insert into SSODestinationParameters
		([ServiceName],[CompanyID],[CompanyCode],[BrandID],[BrandCode],[ParameterName],[ParameterValue]) 
	values ('smsAddOrRecharge',1,'ARUBA',2,'Aruba','areaName','%areaName%')	 
else
UPDATE [dbo].[SSODestinationParameters]
   SET [ServiceName] = 'smsAddOrRecharge'
      ,[CompanyID] = 1
      ,[CompanyCode] = 'ARUBA'
      ,[BrandID] = 2
      ,[BrandCode] = 'Aruba'
      ,[ParameterName] = 'areaName'
      ,[ParameterValue] = '%areaName%'
	 where ServiceName='smsAddOrRecharge' AND ParameterName='areaName'
	 
	 
if not exists (select 1 from SSODestinationParameters where ServiceName='smsAddOrRecharge' AND ParameterName='workflowName')
	insert into SSODestinationParameters
		([ServiceName],[CompanyID],[CompanyCode],[BrandID],[BrandCode],[ParameterName],[ParameterValue]) 
	values ('smsAddOrRecharge',1,'ARUBA',2,'Aruba','workflowName','%workflowName%')	 
else
UPDATE [dbo].[SSODestinationParameters]
   SET [ServiceName] = 'smsAddOrRecharge'
      ,[CompanyID] = 1
      ,[CompanyCode] = 'ARUBA'
      ,[BrandID] = 2
      ,[BrandCode] = 'Aruba'
      ,[ParameterName] = 'workflowName'
      ,[ParameterValue] = '%workflowName%'
	 where ServiceName='smsAddOrRecharge' AND ParameterName='workflowName'
	 
if not exists (select 1 from SSODestinationParameters where ServiceName='smsAddOrRecharge' AND ParameterName='data')
	insert into SSODestinationParameters
		([ServiceName],[CompanyID],[CompanyCode],[BrandID],[BrandCode],[ParameterName],[ParameterValue]) 
	values ('smsAddOrRecharge',1,'ARUBA',2,'Aruba','data','%data%')	 
else
UPDATE [dbo].[SSODestinationParameters]
   SET [ServiceName] = 'smsAddOrRecharge'
      ,[CompanyID] = 1
      ,[CompanyCode] = 'ARUBA'
      ,[BrandID] = 2
      ,[BrandCode] = 'Aruba'
      ,[ParameterName] = 'data'
      ,[ParameterValue] = '%data%'
	 where ServiceName='smsAddOrRecharge' AND ParameterName='data'