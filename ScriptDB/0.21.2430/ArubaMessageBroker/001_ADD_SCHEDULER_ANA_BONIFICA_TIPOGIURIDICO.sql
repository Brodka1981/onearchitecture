SET XACT_ABORT ON

BEGIN TRAN

GO

USE ArubaMessageBroker

GO

DECLARE @SchedulerID           INT,
        @Name                  NVARCHAR(250) = 'ANA_BONIFICA_TIPOGIURIDICO',
        @WorkflowClassAssembly VARCHAR(250) = 'Aruba.Workflow.ArubaWF',
        @WorkflowClassName     VARCHAR(250) = 'Aruba.Workflow.ArubaWF.WFCustomer.WFBonificaTipoGiuridico',
        @InitialDate           DATETIME = Getdate(),
        @ExpiryDate            DATETIME = NULL,
        @UM                    CHAR(2) = 'HH', -- DD -> days / HH -> hours / MI -> minutes / MM -> months / YY -> years  @UM                    CHAR(2) = 'DD', -- DD -> days / HH -> hours / MI -> minutes / MM -> months / YY -> years
        @NextQuantity          INT = 12,
        --
        @ConsoleID             INT = 1, --The environment on which the scheduler will run. In prod it is 1 (unless otherwise specified), for DEV and TEST the value should match the one on which the release is published
        @CompanyID             INT = 1,
        @BrandID               INT = 2,
        @Login                 VARCHAR(64) = NULL,
        @Enabled               BIT = 1,
        @IsRunning             BIT = 0,
        --
        @MessageBrokerRequest  NVARCHAR(max) =  -- Aggiungi i nuovi parametri qui
        '{
	"IsAsync": false,
	"MessageId": null,
	"ParentMessageId": null,
	"WorkflowClassAssembly": null,
	"WorkflowClassName": null,
	"QueueConfigName": null,
	"WorkflowParameters": [{
      "Name": "RequestBonificaTipoGiuridico",
      "Value": {
        "$type": "Aruba.Business.DTO.RequestBonificaTipoGiuridico, Aruba.Business.DTO",
		"MaxRecords": null,                                                              
     	"MaxExecutionTimeMinutes": 60    
      }
    }],
	"ReferenceId": null,
	"ReferenceValue": null,
	"ClientIP": "127.0.0.1",
	"AppName": "Scheduler",
 "RequestID": null,
 "SessionID": null,
	"Controller": null,
	"Action": null,
	"Version": null,
	"UserContext": {
		"UserID": 49,
		"UserName": "admin-cart@aruba.it",
		"UserStatus": 1,
		"SubjectID": 1,
		"SubjectCode": "ARUBA",
		"SubjectTypeID": 2,
		"SubjectType": 2,
		"SubjectStatusID": 1,
		"CompanyID": 1,
		"CompanyCode": "ARUBA",
		"CompanyTypeID": 2,
		"CompanyType": 2,
		"CompanyStatusID": 1,
		"CompanyCompatibilityLevelId": 2,
		"CompanyCompatibilityLevel": 2,
		"CompanyCerberoCompanyId": 1,
		"ParentCompanyBrandID": 0,
		"ParentCompanyBrandCode": "PLATFORM",
		"IDAnagraficaTechnorail": null,
		"UseCache": false
	},
	"Login": "admin-cart@aruba.it",
	"CompanyID": 1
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

GO

COMMIT

GO