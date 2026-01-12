SET XACT_ABORT ON
BEGIN TRAN

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'InsertDomainService')
	DROP PROCEDURE dbo.[InsertDomainService]
GO

CREATE PROCEDURE [dbo].[InsertDomainService]
	@ServiceID INT,
	@DomainName NVARCHAR(512),
    @DomainTld VARCHAR(512),
    @AuthoritativeDNS1 VARCHAR(512),
    @AuthoritativeDNS2 VARCHAR(512),
    @AuthoritativeDNS3 VARCHAR(512),
    @AuthoritativeDNS4 VARCHAR(512),
    @IsParked BIT
AS
BEGIN
	INSERT INTO [dbo].[DomainServices]
	VALUES (@ServiceID, @DomainName, @DomainTld, @AuthoritativeDNS1, @AuthoritativeDNS2, @AuthoritativeDNS3, @AuthoritativeDNS4, @IsParked)
END
GO
COMMIT