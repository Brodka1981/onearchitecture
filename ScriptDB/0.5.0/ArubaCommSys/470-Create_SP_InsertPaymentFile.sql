BEGIN TRAN
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'InsertPaymentFile')
    DROP PROCEDURE dbo.[InsertPaymentFile]
GO

CREATE PROCEDURE [dbo].[InsertPaymentFile]
	@CompanyCode varchar(64),	
	@PaymentFileTypeID int,
	@Filename varchar(max),
	@Size bigint,	
	@PaymentFileStatusID int =1,	
	@CreatedBy varchar(64) =null,
	@PaymentFileID int = NULL output
AS
BEGIN

Declare @CompanyID as int


Select @CompanyID = SubjectID
from CUST_Subjects 
where SubjectCode=@CompanyCode  and SubjectTypeId=2


INSERT INTO [dbo].[COMM_PaymentFile]
           ([CompanyID]
           ,[PaymentFileTypeID]
           ,[Filename]
           ,[Size]
           ,[PaymentFileStatusID]                   
           ,[CreatedBy]           
           )
     VALUES
           (@CompanyID
           ,@PaymentFileTypeID 
           ,@Filename
           ,@Size
           ,@PaymentFileStatusID              
           ,@CreatedBy       
          )
SELECT @PaymentFileID = SCOPE_IDENTITY()

END

GO



COMMIT
GO