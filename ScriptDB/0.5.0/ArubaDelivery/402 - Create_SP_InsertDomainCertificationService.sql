SET XACT_ABORT ON
BEGIN TRAN

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'InsertDomainCertificationService')
	DROP PROCEDURE dbo.[InsertDomainCertificationService]
GO

CREATE PROCEDURE [dbo].[InsertDomainCertificationService]
	@ServiceID INT,
	@DomainName VARCHAR(512),
	@DomainTld VARCHAR(512),
	@DomainCertificationTypeID INT
AS
BEGIN
	INSERT INTO [dbo].[DomainCertificationServices]
	VALUES (@ServiceID, @DomainName, @DomainTld, @DomainCertificationTypeID)
END
GO
COMMIT