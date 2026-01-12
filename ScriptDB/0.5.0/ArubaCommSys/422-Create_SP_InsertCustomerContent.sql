SET XACT_ABORT ON
BEGIN TRAN
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'InsertCustomerContent')
    DROP PROCEDURE dbo.[InsertCustomerContent]
GO




CREATE PROCEDURE [dbo].[InsertCustomerContent]
	@UserId int,
	@BrandCode varchar(50),
	@StatusId int,
	@PaymentTypeId int,
	@AutomaticRenew bit,
	@FullFillmentAutomaticRenew bit,
	@CreatedBy varchar(64),
	@ModifiedBy varchar(64),
	@UserName nvarchar(50),
	@CompanyCode varchar(64),
	@CustomerID int output,
	@CustomerCode varchar(64) output
AS
BEGIN
	SET NOCOUNT ON
	
	declare @CompanyID as int
	select	@CompanyID=SubjectID
	from	CUST_Subjects 
	where	SubjectCode=@CompanyCode
	and		SubjectTypeId IN (1, 2)
    
    declare @BrandID as int
	select	@BrandID=BrandID
	from	COMM_Brands  
	where	BrandCode=@BrandCode	
	and		OwnerSubjectID = @CompanyID

	--declare @CustomerCode varchar(64)
	exec GetNextNumber null,null,'CUSTOMERS',@ReturnCode = @CustomerCode output --the companyid e brandid MUST be null for customer numerator.
	
	INSERT INTO [dbo].[CUST_Subjects]
           ([UserId]
           ,[ParentSubjectBrandId]
		   ,[SubjectTypeId]
           ,[StatusId]
           ,[PaymentTypeId]
           ,[AutomaticRenew]
           ,[FullFillmentAutomaticRenew]
           ,[CreatedOnUtc]
           ,[CreatedBy]
           ,[ModifyOnUtc]
           ,[ModifiedBy]
           ,[UserName]
           ,[ParentSubjectId]
		   ,[SubjectCode])
     VALUES
           (@UserId 
           ,@BrandId 
           ,4
           ,@StatusId
           ,@PaymentTypeId 
           ,@AutomaticRenew 
           ,@FullFillmentAutomaticRenew
		   ,GETUTCDATE()
           ,@CreatedBy 
           ,GETUTCDATE()
           ,@ModifiedBy 
           ,@UserName 
           ,@CompanyId,
		   @CustomerCode)
          
     set @CustomerID = SCOPE_IDENTITY()
END






GO
COMMIT
GO
