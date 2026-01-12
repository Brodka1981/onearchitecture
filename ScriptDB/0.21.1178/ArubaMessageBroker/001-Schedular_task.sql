USE [ArubaMessageBroker]
BEGIN TRANSACTION;
GO
IF NOT EXISTS ( SELECT 1 FROM [ArubaMessageBroker].[dbo].[Scheduler] WHERE Name = 'SMS_IMMIGRATION_TRENDOO_PASSWORDS_TO_CERBERO')
BEGIN
  insert into [ArubaMessageBroker].[dbo].[Scheduler](SchedulerID,

             Name,

             ConsoleID,

             CompanyID,

             BrandID,

             WorkflowClassAssembly,

             WorkflowClassName,

             MessageBrokerRequest,

             Enabled,

             InitialDate,

             NextDate,

             ExpiryDate,

             UM,

             NextQuantity,

             IsRunning)

             VALUES (((select max (SchedulerID)

           FROM [ArubaMessageBroker].[dbo].[Scheduler])+1),'SMS_IMMIGRATION_TRENDOO_PASSWORDS_TO_CERBERO',1,1,2,'Aruba.Workflow.Sms','Aruba.Workflow.Sms.WFImmigrationTrendooPasswordsCerbero','{

 "IsAsync" : false,

 "MessageId" : null,

 "ParentMessageId" : null,

 "WorkflowClassAssembly" : null,

 "WorkflowClassName" : null,

 "QueueConfigName" : null,

    "WorkflowParameters": [

{         "Name": "Boolean",         "Value": true     }
],

 "ReferenceId" : null,

 "ReferenceValue" : null,

 "ClientIP" : "127.0.0.1",

 "AppName" : "Unit Test",

 "SessionID" : "4edc34ae-54a8-4632-a400-fff91ef5ed49",

 "RequestID" : "48597afe-50bb-4bf4-ac2c-1b1578e5814e",

 "Controller" : null,

 "Action" : null,

 "Version" : "0.1.23",

 "UserContext" :

{   "UserID" : 23,   "UserName" : "admin-infrastructure@aruba.it",   "UserStatus" : 1,   "Provider" : null,   "ProviderLogin" : null,   "SubjectID" : 1,   "SubjectCode" : "ARUBA",   "SubjectTypeID" : 2,   "SubjectType" : 2,   "SubjectStatusID" : 1,   "CompanyID" : 1,   "CompanyCode" : "ARUBA",   "CompanyTypeID" : 2,   "CompanyType" : 2,   "CompanyStatusID" : 1,   "CompanyCompatibilityLevelId" : 2,   "CompanyCompatibilityLevel" : 2,   "CompanyCerberoCompanyId" : 1,   "ParentCompanyBrandID" : 0,   "ParentCompanyBrandCode" : "PLATFORM",   "IDAnagraficaTechnorail" : null,   "IDLoginTechnorail" : null,   "UseCache" : false  }
,

 "Login" : "admin-infrastructure@aruba.it",

 "CompanyID" : 1

}',0,getDate(),getDate()+1,getDate()+15,'DD',1,0);
END
ElSE
BEGIN
  update [ArubaMessageBroker].[dbo].[Scheduler]
  set
             ConsoleID=1,
             CompanyID=1,
             Enabled=0,
             InitialDate=getDate(),
             NextDate=getDate()+1,
             ExpiryDate=getDate()+15,
             UM='DD',
             NextQuantity=1,
             IsRunning=0
			 where [ArubaMessageBroker].[dbo].[Scheduler].Name = 'SMS_IMMIGRATION_TRENDOO_PASSWORDS_TO_CERBERO'      
END
GO

COMMIT TRANSACTION;