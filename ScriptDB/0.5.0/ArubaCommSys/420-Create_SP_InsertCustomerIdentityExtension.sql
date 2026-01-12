SET XACT_ABORT ON
BEGIN TRAN
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'InsertCustomerIdentityExtension')
    DROP PROCEDURE dbo.[InsertCustomerIdentityExtension]
GO

CREATE PROCEDURE [dbo].[InsertCustomerIdentityExtension]
	@CustomerIdentityId int,
	@SubjectTypeID int,
	@EmailTransferProc nvarchar(255),
	@PreferenceLanguage nvarchar(2)	
AS
BEGIN	

	INSERT INTO [CUST_SubjectIdentityExtensions]
           ([SubjectIdentityID] 
           ,[OwnerTypeID]
           ,[EmailTransferProc]
           ,[PreferenceLanguage])
     VALUES
           (@CustomerIdentityId,
            @SubjectTypeID,
            @EmailTransferProc,
            @PreferenceLanguage)                           

END




GO
COMMIT
GO
