USE [ArubaConfig]
GO

IF EXISTS (SELECT * FROM [SSODestinationServices] WHERE ServiceName = 'mydatacenterspecificmoduleadd') BEGIN
	DELETE FROM [SSODestinationParameters] WHERE ServiceName = 'mydatacenterspecificmoduleadd'
	DELETE FROM [SSODestinationServices] WHERE ServiceName = 'mydatacenterspecificmoduleadd'
END
GO

INSERT INTO [dbo].[SSODestinationServices]
           ([ServiceName]
           ,[CompanyID]
           ,[CompanyCode]
           ,[BrandID]
           ,[BrandCode]
           ,[DestinationHttpMethod]
           ,[DestinationUrl]
           ,[RequiredBrandCodes]
           ,[RequiredSubjectTypes]
           ,[RequiredRoles]
           ,[CloudCompanyID])
     VALUES 
           ('mydatacenterspecificmoduleadd'
           ,1
           ,'Aruba'
           ,NULL
           ,NULL
           ,'POST'
           ,'https://cart.aruba.it/SSO/Request?areaName=OneCart.MyDatacenter&workflowName=MyDataCenter'
           ,NULL
           ,NULL
           ,NULL
           ,NULL)

	INSERT INTO [dbo].[SSODestinationParameters]
           ([ServiceName]
           ,[CompanyID]
           ,[CompanyCode]
           ,[BrandID]
           ,[BrandCode]
           ,[ParameterName]
           ,[ParameterValue]
           ,[CloudCompanyID])
     VALUES
           ('mydatacenterspecificmoduleadd'
           ,1
           ,'Aruba'
           ,NULL
           ,NULL
           ,'AuthenticationInfo'
           ,'%authenticationInfo%'
           ,NULL)

	INSERT INTO [dbo].[SSODestinationParameters]
           ([ServiceName]
           ,[CompanyID]
           ,[CompanyCode]
           ,[BrandID]
           ,[BrandCode]
           ,[ParameterName]
           ,[ParameterValue]
           ,[CloudCompanyID])
     VALUES
           ('mydatacenterspecificmoduleadd'
           ,1
           ,'Aruba'
           ,NULL
           ,NULL
           ,'RenewInfo'
           ,'%renewInfo%'
           ,NULL)
GO