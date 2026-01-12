SET XACT_ABORT ON
BEGIN TRAN

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'CheckPECDomainCertificationService')
	DROP PROCEDURE dbo.[CheckPECDomainCertificationService]
GO

CREATE PROCEDURE [dbo].[CheckPECDomainCertificationService]	
	@DomainName varchar(512),
	@CustomerID int
AS
BEGIN
	SELECT COUNT(1)
	  FROM [DomainCertificationServices] d
	       inner join [Services] s on d.ServiceID=s.ServiceID
	 WHERE d.DomainName = @DomainName
	   AND s.CustomerID = @CustomerID    
	   AND s.ExpiresOnUtc > GETUTCDATE() 
END
GO
COMMIT
GO
