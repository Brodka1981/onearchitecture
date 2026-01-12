USE [ArubaWebApiLog]
GO

if exists(select 1 from sys.views where name = 'ViewLastWebApiLog')
	drop view ViewLastWebApiLog
go

create view [dbo].[ViewLastWebApiLog] as
	select	top 100
		LogId Id,
		LogLevel Level,
		Request_Date Date,
		
		cast(datediff(millisecond, Request_Date, Response_Date) as decimal(19, 2)) / 1000 Sec,
		
		Request_Controller Controller,
		Request_Action Action,
		Request_QueryString Query,
		Request_Method Method,
		Request_ContextUsername [User],
		Request_ImpersonationLogin [UserImpers],
		Request_CompanyCode Company,
		Request_Body ReqBody,
		Request_ContentLength ReqLen,
		
		Response_Success RespOk,
		Response_ResultCode RespCode,
		Response_ResultMessage RespMsg,
		Response_ExceptionMessage RespEx,
		Response_ValidationResultSummary RespValid,
		Response_Body RespBody,
		Response_MessageId RespMsgId,
		Response_ContentLength RespLen,
		
		Request_Headers Headers,
		Request_AppName + ' (' + Request_ClientIP + ')' Client,
		Request_SessionID [Session],
		Request_RequestUri ReqUri,
		Request_IsAsync ReqIsAsync,
		ServerIp,
		MsgProvider,
		AuthCacheUsed,
		AuthProvider,
		AuthProviderLogin,
		
		LogException,
		IsDebug
	from	WebApiLog with (nolock)
	where	LogType = 'RESPONSE'
	order by LogId desc



GO


