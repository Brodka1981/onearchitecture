SET XACT_ABORT ON
 
BEGIN TRAN
 
go
 
USE ArubaMessageBroker
 
GO
 
DECLARE @SchedulerID           INT,
        @Name                  NVARCHAR(250) = 'CLOUD_REVFREECREDIT_USERSWITHOUTAUTORECHARGE',
        @WorkflowClassAssembly VARCHAR(250) = 'Aruba.Workflow.Cloud',
        @WorkflowClassName     VARCHAR(250) = 'Aruba.Workflow.Cloud.WFInactiveUserManagement',
        @InitialDate           DATETIME = CAST('2026-12-31 02:10' AS DATETIME), -- va configurato al minuto 10 per evitare sovrapposizioni con la materializzazione del billing
        @ExpiryDate            DATETIME = NULL,
        @UM                    CHAR(2) = 'DD', -- DD -> days / HH -> hours / MI -> minutes / MM -> months / YY -> years
        @NextQuantity          INT = 1,
        --
        @ConsoleID             INT = 1, --The environment on which the scheduler will run. In prod it is 1 (unless otherwise specified), for DEV and TEST the value should match the one on which the release is published
        @CompanyID             INT = 1,
        @BrandID               INT = 2,
        @Login                 VARCHAR(64) = NULL,
        @Enabled               BIT = 0,
        @IsRunning             BIT = 0,
        --
        @MessageBrokerRequest  NVARCHAR(max) = 
        '{
            "Action": null,
            "AppName": "Scheduler",
            "ClientIP": "127.0.0.1",
            "CompanyID": 1,
            "Controller": null,
            "IsAsync": false,
            "Login": "admin-infrastructure@aruba.it",
            "MessageId": null,
            "ParentMessageId": null,
            "QueueConfigName": null,
            "ReferenceId": null,
            "ReferenceValue": null,
            "RequestID": null,
            "SessionID": null,
            "UserContext": {
                "UserID" : 23,
				"UserName" : "admin-infrastructure@aruba.it",
				"UserStatus" : 1,
				"Provider" : null,
				"ProviderLogin" : null,
				"SubjectID" : 1,
				"SubjectCode" : "ARUBA",
				"SubjectTypeID" : 2,
				"SubjectType" : 2,
				"SubjectStatusID" : 1,
				"CompanyID" : 1,
				"CompanyCode" : "ARUBA",
				"CompanyTypeID" : 2,
				"CompanyType" : 2,
				"CompanyStatusID" : 1,
				"CompanyCompatibilityLevelId" : 2,
				"CompanyCompatibilityLevel" : 2,
				"CompanyCerberoCompanyId" : 1,
				"ParentCompanyBrandID" : 0,
				"ParentCompanyBrandCode" : "PLATFORM",
				"IDAnagraficaTechnorail" : null,
				"IDLoginTechnorail" : null,
				"UseCache" : false
            },
            "Version": null,
            "WorkflowClassAssembly": null,
            "WorkflowClassName": null,
            "WorkflowParameters" : [{
                "Name": "InactiveUserManagement",
                "Value": {
					"$type" : "Aruba.Business.DTO.InactiveUserManagement, Aruba.Business.DTO",
					"FlowType" : "Autorecharge"
				}
            }]
        }'
 
-------  
SELECT @SchedulerID = SchedulerID
FROM   [ArubaMessageBroker].[dbo].[Scheduler]
WHERE  NAME = @Name
 
IF @SchedulerID IS NULL
  BEGIN
      SELECT @SchedulerID = Max(SchedulerID)
      FROM   [ArubaMessageBroker].[dbo].[Scheduler]
 
      SET @SchedulerID = Isnull(@SchedulerID, 0) + 1
 
      INSERT INTO Scheduler
                  (SchedulerID,NAME,WorkflowClassAssembly,WorkflowClassName,InitialDate,ExpiryDate,UM,NextQuantity,ConsoleID,CompanyID,BrandID,Login,Enabled,IsRunning,MessageBrokerRequest)
      VALUES      (@SchedulerID,@Name,@WorkflowClassAssembly,@WorkflowClassName,@InitialDate,@ExpiryDate,@UM,@NextQuantity,@ConsoleID,@CompanyID,@BrandID,@Login,@Enabled,@IsRunning,@MessageBrokerRequest)
  END
ELSE
  BEGIN
       UPDATE Scheduler
       SET    WorkflowClassAssembly = @WorkflowClassAssembly,WorkflowClassName = @WorkflowClassName,InitialDate = @InitialDate,ExpiryDate = @ExpiryDate,UM = @UM,NextQuantity = @NextQuantity,ConsoleID = @ConsoleID,CompanyID = @CompanyID,BrandID = @BrandID,Login = @Login,
              MessageBrokerRequest = @MessageBrokerRequest
       WHERE  SchedulerID = @SchedulerID
  END
 
go
 
COMMIT
 
go 