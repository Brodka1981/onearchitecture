USE [ArubaDelivery]
GO

/****** Object:  StoredProcedure [dbo].[GetSslCertificateToBeRevoke]    Script Date: 12/12/2017 12:10:10 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[GetSslCertificateToBeRevoke]') AND type in (N'P', N'PC'))
BEGIN
EXEC dbo.sp_executesql @statement = N'CREATE PROCEDURE [dbo].[GetSslCertificateToBeRevoke] AS' 
END
GO


ALTER PROCEDURE [dbo].[GetSslCertificateToBeRevoke]
	
AS

	DECLARE @TableServicesId TABLE(ServiceId int)
	DECLARE @TableServices TABLE(ServiceId int,ServiceId_Uninstalling int, DomainName varchar(255),SkipEmailNotification int)

	Insert into @TableServicesId (ServiceId)
	Select Distinct 
		ServiceId 
	from 
		[dbo].[SslCertificateToRevoke] 
	where  
		SslcertificateServiceStatusId = 13 and ServiceId not in 
			(
				Select 	Distinct 
					ServiceId 
				from 
					[dbo].[SslCertificateToRevoke] 
				where 					
					(SslcertificateServiceStatusId <> 13 and dateadd(minute,90,RequestInsertOnUtc ) > GetDate())
					/* After 5 hour from request time we must send always a revoke WF */
				
			)
	
	INSERT INTO @TableServices(ServiceId,ServiceId_Uninstalling,DomainName,SkipEmailNotification)
	Select 
		a.ServiceId,a.ServiceId_Uninstalling,a.DomainName,a.SkipEmailNotification
	from 
		[SslCertificateToRevoke] a 
	Inner Join 
		@TableServicesId b on a.ServiceId = b.ServiceId
	where a.SchedulerEnqueueTime is null

	Update SslCertificateToRevoke
	set SchedulerEnqueueTime = getdate()
	from SslCertificateToRevoke a 
	inner join @TableServices b on a.ServiceId_Uninstalling = b.ServiceId_Uninstalling

	Select * from @TableServices
GO


