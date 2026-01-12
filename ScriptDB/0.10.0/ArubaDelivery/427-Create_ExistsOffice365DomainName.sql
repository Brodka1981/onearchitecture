use ArubaDelivery
go

IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[ExistsOffice365DomainName]') AND type in (N'P', N'PC'))
DROP PROCEDURE [dbo].[ExistsOffice365DomainName]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO



CREATE PROCEDURE [dbo].[ExistsOffice365DomainName]	
	@PrimaryDomainName varchar(100)
AS
BEGIN
	Select CAST(case when max(OS.ServiceID) is null then 0 else 1 end as bit) ExistDomainName  
	  from Office365Services OS
	 inner join Services S on S.ServiceID = OS.ServiceID 	     
	 where PrimaryDomainName = @PrimaryDomainName 	  
	   and ServiceStatusId <> 10
END
GO


