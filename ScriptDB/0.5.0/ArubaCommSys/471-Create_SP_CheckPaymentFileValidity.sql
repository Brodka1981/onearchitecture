BEGIN TRAN
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'CheckPaymentFileValidity')
    DROP PROCEDURE dbo.[CheckPaymentFileValidity]
GO

CREATE procedure [dbo].[CheckPaymentFileValidity] 

	@PaymentFileTypeID as int,
	@PaymentFileSize as bigint,
	@PaymentFileName as varchar(max),
	@CompanyCode as varchar(64),
	@Result as int OUTPUT
AS

BEGIN
	
	-- @Result 
	-- 1 --OK
	-- 1001 --- Filename already exists for company IN DB
	-- 2001 --- invalid file size
	-- 3001 --- invalid extension for the filetype
	-- 4001 --- invalid file type
	 
	declare @Size as bigint
	declare @Extension as varchar(50)
	declare @CompanyID as int 
	declare @PaymentFileExtension as varchar(50)
	declare @FileCount as int 
	declare @FileTypeCount as int 
	

	set @Size = 0
	set @Extension = null
	set @Result = 0
	set @FileCount = 0
	set @FileTypeCount = 0
	
	Select @CompanyID = SubjectID
	from CUST_Subjects 
	where SubjectCode=@CompanyCode  and SubjectTypeId=2

	--Checking if its a valid PaymentfileType
	
	Select @FileTypeCount = 1
	from [dbo].[COMM_PaymentFileType]
	where PaymentFileTypeID =@PaymentFileTypeID
	
	if @FileTypeCount = 0 begin
		set @Result = 4001
        return
    end



	--checking if the filename already exists for the company
	Select @FileCount = count(*)
	from [dbo].[COMM_PaymentFile]
	where [CompanyID] = @CompanyID
	and [Filename] = @PaymentFileName

	
	if @FileCount = 0 
	
	BEGIN
		print ' in filecount = 0'
		Select @Size = [MaxSize]
		from [dbo].[COMM_PaymentFileType]
		where PaymentFileTypeID =@PaymentFileTypeID

		Select @Extension =[Extension]
		from [dbo].[COMM_PaymentFileType]
		where PaymentFileTypeID =@PaymentFileTypeID

		-- getting the file extension from the filename
		select @PaymentFileExtension= reverse(left(reverse(@PaymentFileName),charindex('.',reverse(@PaymentFileName))))

		--Checking the conditions : size ,ext
		if (@PaymentFileSize > @size or @PaymentFileSize < 0) begin
			set @result = 2001			
			return
		end
		else
			set @result = 1

		if  @PaymentFileExtension =@Extension begin			
			set @result = 1
		end
		else
			set @result = 3001
    END	
	else
	 set @result = 1001
	
END


GO


COMMIT
GO