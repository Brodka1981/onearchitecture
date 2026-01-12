USE `webapilogdb`;

CREATE TABLE IF NOT EXISTS `webapilog` (
LogId int(11) NOT NULL AUTO_INCREMENT,
LogDate datetime(6) DEFAULT NULL,
LogLevel varchar(50) DEFAULT NULL,

LogType varchar(255) DEFAULT NULL,

Request_Date datetime(6) DEFAULT NULL,
Request_RequestUri text,
Request_Controller varchar(255) DEFAULT NULL,
Request_Action varchar(255) DEFAULT NULL,
Request_Method varchar(255) DEFAULT NULL,
Request_QueryString text,
Request_Body text,
Request_ContextUsername varchar(255) DEFAULT NULL,
Request_ImpersonationLogin varchar(255) null,
Request_CompanyID int DEFAULT NULL,
Request_CompanyCode varchar(255) DEFAULT NULL,

Response_Date datetime(6) DEFAULT NULL,
Response_Success bit DEFAULT NULL,
Response_ResultCode varchar(255) DEFAULT NULL,
Response_ResultMessage text,
Response_ExceptionMessage text,
Response_ValidationResultSummary text,
Response_MessageId int DEFAULT NULL,
Response_Body text,

Response_HttpIsSuccessStatusCode bit DEFAULT NULL,
Response_HttpStatusCode varchar(255) DEFAULT NULL,
Response_HttpReasonPhrase varchar(255) DEFAULT NULL,
Response_ContentType varchar(255) DEFAULT NULL,
Response_ContentLength varchar(255) DEFAULT NULL,

Request_ContentType  varchar(255) DEFAULT NULL,
Request_ContentLength  varchar(255) DEFAULT NULL,
Request_Headers text,
Request_IsAsync bit DEFAULT NULL,
Request_ClientIP varchar(255) DEFAULT NULL,
Request_AppName varchar(255) DEFAULT NULL,
Request_SessionID varchar(255) DEFAULT NULL,
Request_RequestID varchar(255) DEFAULT NULL,
Request_Version varchar(255) DEFAULT NULL,

Response_IsAsync bit DEFAULT NULL,
Response_Version varchar(255) DEFAULT NULL,

ServerIp varchar(255) DEFAULT NULL,

IsDebug bit null,

`Thread` varchar(255) DEFAULT NULL,
`Logger` varchar(255) DEFAULT NULL,
`Message` varchar(4000) DEFAULT NULL,
LogException text,

  PRIMARY KEY (`LogId`)
) ENGINE=InnoDB AUTO_INCREMENT=1 DEFAULT CHARSET=utf8;


