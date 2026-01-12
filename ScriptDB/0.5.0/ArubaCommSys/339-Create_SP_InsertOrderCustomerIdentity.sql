SET XACT_ABORT ON
BEGIN TRAN
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'InsertOrderCustomerIdentity')
    DROP PROCEDURE dbo.[InsertOrderCustomerIdentity]
GO

CREATE PROCEDURE [dbo].[InsertOrderCustomerIdentity]
	@OrderID int,	
	@CustomerIdentityID int, 	
    @CreatedOnUtc datetime, 
	@CreatedBy varchar(64)
AS
BEGIN
	
	INSERT INTO [COMM_OrderCustomerIdentities]
           ([OrderID],[CustomerIdentityID],
            [CreatedOnUtc],[CreatedBy],[ModifyOnUtc],[ModifiedBy])
     VALUES
           (@OrderID,@CustomerIdentityID,
            @CreatedOnUtc,@CreatedBy,@CreatedOnUtc,@CreatedBy)
	
END



GO
COMMIT
GO
