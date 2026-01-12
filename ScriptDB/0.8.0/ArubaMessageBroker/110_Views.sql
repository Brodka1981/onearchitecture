use ArubaMessageBroker
go

if exists (select 1 from sys.views where name = 'ViewLastMessageQueueLog')
	drop view [dbo].[ViewLastMessageQueueLog]
go

create view [dbo].[ViewLastMessageQueueLog]
as
select top (100) MessageID,
	ParentMessageID,
	WorkflowClassName,
	MessageBrokerRequest,
	IsAsync,
	IsSuccess,
	CurrentAttemp Retry,
	StartDate,
	CAST(DATEDIFF(millisecond, StartDate, EndDate) as decimal(19, 2)) / 1000 as Sec,
	Error,
	SysError,
	Result,
	Controller,
	Action,
	AppName,
	login,
	CompanyID,
	IsProcessed,
	IsRunning,
	IsToRetry,
	NextAttempDelaySec,
	CurrentStep,
	TotalSteps,
	CurrentAttemp,
	MaxAttemps,
	CanReverse,
	CanRetry,
	IsReversing,
	HasError,
	HasReverseError,
	ReverseError,
	IsReversed,
	InsertDate,
	UpdateDate,
	EndDate,
	ClientIP,
	SessionID,
	RequestID,
	ReferenceID,
	ReferenceValue,
	Version,
	QueueConfigName,
	WorkflowClassAssembly,
	WorkflowParameters,
	ServerIP,
	MsgProvider,
	ConsoleID,
	CallerIP
from dbo.MessageQueue with (nolock)
order by MessageID desc

go

if exists (select 1 from sys.views where name = 'ViewAllMessageQueueLog')
	drop view [dbo].[ViewAllMessageQueueLog]
go

create view [dbo].[ViewAllMessageQueueLog]
as
select MessageID,
	ParentMessageID,
	WorkflowClassName,
	MessageBrokerRequest,
	IsAsync,
	IsSuccess,
	CurrentAttemp Retry,
	StartDate,
	CAST(DATEDIFF(millisecond, StartDate, EndDate) as decimal(19, 2)) / 1000 as Sec,
	Error,
	SysError,
	Result,
	Controller,
	Action,
	AppName,
	login,
	CompanyID,
	IsProcessed,
	IsRunning,
	IsToRetry,
	NextAttempDelaySec,
	CurrentStep,
	TotalSteps,
	MaxAttemps,
	CanReverse,
	CanRetry,
	IsReversing,
	HasError,
	HasReverseError,
	ReverseError,
	IsReversed,
	InsertDate,
	UpdateDate,
	EndDate,
	ClientIP,
	SessionID,
	RequestID,
	ReferenceID,
	ReferenceValue,
	Version,
	QueueConfigName,
	WorkflowClassAssembly,
	WorkflowParameters,
	ServerIP,
	MsgProvider,
	ConsoleID,
	CallerIP
from dbo.MessageQueue with (nolock)

go

