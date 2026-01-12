set XACT_ABORT on
begin tran
go

USE ArubaMessageBroker
GO
declare @SchedulerID int,
	@Name nvarchar(250) = 'ESECURITY_SUBCONSERVATION_RENEW_REMINDER',
	--
	@MessageBrokerRequest	nvarchar(max) = '
	{
   "IsAsync":false,
   "MessageId":null,
   "ParentMessageId":null,
   "WorkflowClassAssembly":null,
   "WorkflowClassName":null,
   "QueueConfigName":null,
   "WorkflowParameters":[
      {
         "Name":"RenewRemainderSetup",
         "Value":{
            "$type":"Aruba.Business.DTO.RenewRemainderSetup, Aruba.Business.DTO",
            "ClassOfServiceID":24,
            "PerformPec":false,
            "Intervals":[
               {
                  "Days":60,
                  "IsExpired":false,
                  "OverrideStatuses":null
               },
               {
                  "Days":30,
                  "IsExpired":false,
                  "OverrideStatuses":null
               },
               {
                  "Days":15,
                  "IsExpired":false,
                  "OverrideStatuses":null
               },
               {
                  "Days":7,
                  "IsExpired":false,
                  "OverrideStatuses":null
               },
               {
                  "Days":2,
                  "IsExpired":false,
                  "OverrideStatuses":null
               },
               {
                  "Days":1,
                  "IsExpired":true,
                  "OverrideStatuses":null
               },			   
               {
                  "Days":7,
                  "IsExpired":true,
                  "OverrideStatuses":null
               },
               {
                  "Days":30,
                  "IsExpired":true,
                  "OverrideStatuses":null
               },
               {
                  "Days":83,
                  "IsExpired":true,
                  "OverrideStatuses":null
               }
            ],
            "RenewRemainders":null
         }
      }
   ],
   "ReferenceId":null,
   "ReferenceValue":null,
   "ClientIP":"127.0.0.1",
   "AppName":"SubConservationRenewRemainder",
   "SessionID":"FCCE0430-FC69-4B3A-B485-703F86495F17",
   "RequestID":"8E349041-957D-47BD-8390-97287A3630BC",
   "Controller":null,
   "Action":null,
   "Version":"0.1.23",
   "UserContext":{
      "UserID":2,
      "UserName":"admin-cart@aruba.it",
      "UserStatus":1,
      "Provider":null,
      "ProviderLogin":null,
      "SubjectID":1,
      "SubjectCode":"ARUBA",
      "SubjectTypeID":2,
      "SubjectType":2,
      "SubjectStatusID":1,
      "CompanyID":1,
      "CompanyCode":"ARUBA",
      "CompanyTypeID":2,
      "CompanyType":2,
      "CompanyStatusID":1,
      "CompanyCompatibilityLevelId":2,
      "CompanyCompatibilityLevel":2,
      "CompanyCerberoCompanyId":1,
      "ParentCompanyBrandID":0,
      "ParentCompanyBrandCode":"PLATFORM",
      "IDAnagraficaTechnorail":null,
      "IDLoginTechnorail":null,
      "UseCache":false
   },
   "Login":"admin-cart@aruba.it",
   "CompanyID":1
	}
	'

-----------------------
select @SchedulerID = SchedulerID
from [ArubaMessageBroker].[dbo].[Scheduler]
where Name = @Name

begin
	update Scheduler 
	  set MessageBrokerRequest = @MessageBrokerRequest
	where SchedulerID = @SchedulerID
end
go

commit
go