USE [ArubaDelivery]
GO

/****** Object:  StoredProcedure [dbo].[USP_Ssl_InsertLogRenew]    Script Date: 23/11/2017 18:20:41 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[USP_Ssl_InsertLogRenew]') AND type in (N'P', N'PC'))
BEGIN
EXEC dbo.sp_executesql @statement = N'CREATE PROCEDURE [dbo].[USP_Ssl_InsertLogRenew] AS' 
END
GO

ALTER PROCEDURE [dbo].[USP_Ssl_InsertLogRenew]
	@ProcessId varchar(36),
	@StartTime datetime,
	@EndTime datetime,
	@ServiceId int,
	@OrderId int,
	@DomainName varchar(255),
	@ExpiryDate datetime,
	@HasInstallation bit,
	@DomainExpiredOrNotValidOrder bit,
	@ObjectSerialized varchar(max), 
	@HasError bit, 
	@Error varchar(max)
AS
BEGIN
	Insert into [dbo].[SslCertificateRenewLog]( [ProcessId],[StartTime],[EndTime],[ServiceId],[DomainName],[OrderId],[ExpiryDate],[HasInstallation],[DomainExpiredOrNotValidOrder],[ObjectSerialized],[HasError],[Error])
	values(@ProcessId,@StartTime,@EndTime,@ServiceId,@DomainName,@OrderId,@ExpiryDate,@HasInstallation,@DomainExpiredOrNotValidOrder,@ObjectSerialized,@HasError, @Error)
END
GO


