SET XACT_ABORT ON
BEGIN TRAN
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'InsertOrderElementPrevisioningParameter')
    DROP PROCEDURE dbo.[InsertOrderElementPrevisioningParameter]
GO

CREATE PROCEDURE [dbo].[InsertOrderElementPrevisioningParameter]
	@OrderID int,
	@ElementNumber int,
	@ProvisioningTypeID int, 
	@ParameterName varchar(50),
	@ParameterValue nvarchar(50),	
    @CreatedOnUtc datetime, 
	@CreatedBy varchar(64)
AS
BEGIN		
		
	INSERT INTO [COMM_OrderElementProvisioningParameters]
           ([OrderID],[ElementNumber],[ProvisioningTypeID],[ParameterName],[ParameterValue],
            [CreatedOnUtc],[CreatedBy],[ModifyOnUtc],[ModifiedBy])
     VALUES
           (@OrderID,@ElementNumber,@ProvisioningTypeID,@ParameterName,@ParameterValue,
            @CreatedOnUtc,@CreatedBy,@CreatedOnUtc,@CreatedBy)
	
END




GO
COMMIT
GO
