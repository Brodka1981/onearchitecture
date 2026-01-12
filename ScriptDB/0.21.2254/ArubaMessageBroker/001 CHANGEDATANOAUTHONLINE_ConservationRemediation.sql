SET XACT_ABORT ON

BEGIN TRAN

GO

USE ArubaMessageBroker

GO

DECLARE @SchedulerID           INT,
        @Name                  NVARCHAR(250) = 'CHANGEDATANOAUTHONLINE_ConservationRemediation',
        @WorkflowClassAssembly VARCHAR(250) = 'Aruba.Workflow.Operator',
        @WorkflowClassName     VARCHAR(250) = 'Aruba.Workflow.Operator.WFConservationRemediationRequestChangeDataNoAuth',
        @InitialDate           DATETIME = Getdate(),
        @ExpiryDate            DATETIME = NULL,
        @UM                    CHAR(2) = 'HH', -- DD -> days / HH -> hours / MI -> minutes / MM -> months / YY -> years
        @NextQuantity          INT = 1,
        --
        @ConsoleID             INT = 1, --The environment on which the scheduler will run. In prod it is 1 (unless otherwise specified), for DEV and TEST the value should match the one on which the release is published
        @CompanyID             INT = 1,
        @BrandID               INT = 2,
        @Login                 VARCHAR(64) = NULL,
        @Enabled               BIT = 0,
        @IsRunning             BIT = 0,
        --
        @MessageBrokerRequest  NVARCHAR(max)

-- Genera il JSON con la data corrente formattata in ISO 8601
SET @MessageBrokerRequest = 
'{
            "Action": null,
            "AppName": "Scheduler",
            "ClientIP": "127.0.0.1",
            "CompanyID": 1,
            "Controller": null,
            "IsAsync": false,
            "Login": "admin-cart@aruba.it",
            "MessageId": null,
            "ParentMessageId": null,
            "QueueConfigName": null,
            "ReferenceId": null,
            "ReferenceValue": null,
            "RequestID": null,
            "SessionID": null,
            "UserContext": {
                "CompanyCerberoCompanyId": 1,
                "CompanyCode": "ARUBA",
                "CompanyCompatibilityLevel": 2,
                "CompanyCompatibilityLevelId": 2,
                "CompanyID": 1,
                "CompanyStatusID": 1,
                "CompanyType": 2,
                "CompanyTypeID": 2,
                "IDAnagraficaTechnorail": null,
                "ParentCompanyBrandCode": "PLATFORM",
                "ParentCompanyBrandID": 0,
                "SubjectCode": "ARUBA",
                "SubjectID": 1,
                "SubjectStatusID": 1,
                "SubjectType": 2,
                "SubjectTypeID": 2,
                "UseCache": false,
                "UserID": 49,
                "UserName": "admin-cart@aruba.it",
                "UserStatus": 1
            },
            "Version": null,
            "WorkflowClassAssembly": null,
            "WorkflowClassName": null,
            "WorkflowParameters" : [{
                "Name": "bool",
                "Value": true
            }],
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
                  (SchedulerID, NAME, WorkflowClassAssembly, WorkflowClassName, InitialDate, ExpiryDate, UM, NextQuantity, ConsoleID, CompanyID, BrandID, Login, Enabled, IsRunning, MessageBrokerRequest)
      VALUES      (@SchedulerID, @Name, @WorkflowClassAssembly, @WorkflowClassName, @InitialDate, @ExpiryDate, @UM, @NextQuantity, @ConsoleID, @CompanyID, @BrandID, @Login, @Enabled, @IsRunning, @MessageBrokerRequest)
  END
ELSE
  BEGIN
       UPDATE Scheduler
       SET    WorkflowClassAssembly = @WorkflowClassAssembly, WorkflowClassName = @WorkflowClassName, InitialDate = @InitialDate, ExpiryDate = @ExpiryDate, UM = @UM, NextQuantity = @NextQuantity, ConsoleID = @ConsoleID, CompanyID = @CompanyID, BrandID = @BrandID, Login = @Login,
              MessageBrokerRequest = @MessageBrokerRequest
       WHERE  SchedulerID = @SchedulerID
  END

GO

COMMIT

GO 