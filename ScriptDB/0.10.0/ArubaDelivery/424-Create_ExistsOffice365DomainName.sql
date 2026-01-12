use ArubaDelivery
go

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'CheckOffice365DomainName')
	DROP PROCEDURE dbo.[CheckOffice365DomainName]
GO


CREATE PROCEDURE [dbo].[CheckOffice365DomainName]	
	@PrimaryDomainName varchar(100),
	@ArticleID int
AS
BEGIN
	declare @ServiceID int
	Select @ServiceID = S.ServiceID
	from Office365Services OS
	     inner join Services S on S.ServiceID = OS.ServiceID 
	     inner join ClassOfServiceMappings m on m.ClassOfServiceId = s.ClassOfServiceID and m.CompanyID = s.CompanyID
	where PrimaryDomainName = @primaryDomainName 	  
	  AND m.TechnorailArticleId = @ArticleID
	  AND S.ServiceStatusID in (2,8,9)
	
	if @ServiceID is null
	begin
		Select 1 as Result
	end
	else
	begin
		Select 0 as Result
	end
END