
USE ArubaMessageBroker
GO

SET XACT_ABORT ON
GO

declare 
    @SchedulerID int = null,
	@Name nvarchar(250) = 'ESECURITY_SPID_ORDERS_PAYMENT',
	@WorkflowClassAssembly varchar(250) = 'Aruba.Workflow.ESecurity',
	@WorkflowClassName varchar(250) = 'Aruba.Workflow.ESecurity.WFOrder.WFSetPaymentOnOrders',
	@InitialDate datetime = CONVERT(DATETIME, CONVERT(DATE, GETDATE()) + CONVERT(DATETIME, '03:00:00')),
	@ExpiryDate	datetime = null,
	@UM	char(2) = 'MI',
	@NextQuantity int = 15,
	--
	@ConsoleID	int = 1,
	@CompanyID	int = 1,
	@BrandID	int = 2,
	@Login	varchar(64) = null,
	@Enabled	bit = 1,
	@IsRunning	bit = 0,
	--
	@MessageBrokerRequest nvarchar(max) = '
{
  "IsAsync": false,
  "MessageId": null,
  "ParentMessageId": null,
  "WorkflowClassAssembly": null,
  "WorkflowClassName": null,
  "QueueConfigName": null,
  "WorkflowParameters": [
    {
      "Name": "OrdersToPaySetup",
      "Value": {
        "$type": "Aruba.Business.DTO.TECHNORAIL.ESecurity.Order.OrdersToPaySetup, Aruba.Business.DTO",
		"ClassOfService": 25,
		"IDPrincipalTechnorailArticle": 3879,
		"LastDaysQty": -7
      }
    }
  ],
  "ReferenceId": null,
  "ReferenceValue": null,
  "ClientIP": "127.0.0.1",
  "AppName": "ESECURITY_SPID_ORDERS_PAYMENT",
  "SessionID": "AA522405-E4E5-4672-9255-01D21249D7B1",
  "RequestID": "2A3AA445-1DCB-4999-A9C3-432C26ACC5C2",
  "Controller": null,
  "Action": null,
  "Version": "0.1.23",
  "UserContext": {
    "UserID": 2,
    "UserName": "admin-cart@aruba.it",
    "UserStatus": 1,
    "Provider": null,
    "ProviderLogin": null,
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
    "IDLoginTechnorail": null,
    "UseCache": false
  },
  "Login": "admin-cart@aruba.it",
  "CompanyID": 1
}';
	
select @SchedulerID = SchedulerID
from [ArubaMessageBroker].[dbo].[Scheduler]
where Name = @Name

begin tran

if (@SchedulerID is null) 
begin
	select @SchedulerID = MAX(SchedulerID)
	from [ArubaMessageBroker].[dbo].[Scheduler]
	
	set @SchedulerID = isnull(@SchedulerID, 0) + 1
	
	INSERT INTO Scheduler
		(SchedulerID,
		Name,
		WorkflowClassAssembly,
		WorkflowClassName,
		InitialDate,
		ExpiryDate,
		UM,
		NextQuantity,
		ConsoleID,
		CompanyID,
		BrandID,
		Login,
		Enabled,
		IsRunning,
		MessageBrokerRequest)
	VALUES
		(@SchedulerID,
		@Name,
		@WorkflowClassAssembly,
		@WorkflowClassName,
		@InitialDate,
		@ExpiryDate,
		@UM,
		@NextQuantity,
		@ConsoleID,
		@CompanyID,
		@BrandID,
		@Login,
		@Enabled,
		@IsRunning,
		@MessageBrokerRequest)
end
else 
begin
	update Scheduler set
		WorkflowClassAssembly = @WorkflowClassAssembly,
		WorkflowClassName = @WorkflowClassName,
		InitialDate = @InitialDate,
		ExpiryDate = @ExpiryDate,
		UM = @UM,
		NextQuantity = @NextQuantity,		
		CompanyID = @CompanyID,
		BrandID = @BrandID,
		Login = @Login,
		MessageBrokerRequest = @MessageBrokerRequest
	where SchedulerID = @SchedulerID
end

commit tran

