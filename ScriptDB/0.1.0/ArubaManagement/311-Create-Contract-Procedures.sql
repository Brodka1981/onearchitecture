if exists (select 1 from sys.procedures where name = 'InsertContractContent')
	drop proc [InsertContractContent]
go

CREATE PROCEDURE [dbo].[InsertContractContent]
	@ContractCode varchar(32), 
	@CompanyID int, 
	@Version int, 
	@LanguageID int = null,
	@Text nvarchar(max),
	@DownloadUrl nvarchar(128) = null,
	@LanguageIsoCode nvarchar(3) = 'IT'
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

    SET XACT_ABORT ON
	BEGIN TRANSACTION

	IF @LanguageIsoCode IS NULL
	BEGIN
		SET @LanguageIsoCode = 'IT'
	END
		

	DECLARE @SelectedLanguageID int
	SET @SelectedLanguageID = @LanguageID
	

	IF @LanguageID IS NULL 
	BEGIN
		SELECT @SelectedLanguageID = LanguageID  FROM [dbo].[SYST_Languages] WHERE IsoCode = @LanguageIsoCode
	END	
	

	--save content
	INSERT INTO [dbo].[LEGL_ContractContents]
			(ContractCode, CompanyID, [Version], LanguageID, [Text], DownloadUrl)
		VALUES
			(@ContractCode, @CompanyID, @Version, @SelectedLanguageID, @Text, @DownloadUrl)
	
	COMMIT TRANSACTION
	
END

GO

if exists (select 1 from sys.procedures where name = 'InsertProductContract')
	drop proc [InsertProductContract]
go
CREATE PROCEDURE [dbo].[InsertProductContract]
	@ContractCode varchar(32), 
	@CompanyID int, 
	@Version int, 
	@CreatedOnUtc datetime, 
	@CreatedBy varchar(64),
	@ProductFamilyID int = null,
	@ProductID int = null,
	@ArticleID int = null,
	@RelativeIndex int,
	@IsMandatory bit,
	@IsPreselected bit,
	@IsLinkOnly bit,
    @AvailableOptions int
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

    SET XACT_ABORT ON
	BEGIN TRANSACTION

		--insert Contract
		INSERT INTO [dbo].[LEGL_Contracts]
			   ([ContractCode], [CompanyID], [Version], [CreatedOnUtc], [CreatedBy])
		 VALUES
			   (@ContractCode, @CompanyID, @Version, @CreatedOnUtc, @CreatedBy)


		--insert ProductContract
		INSERT INTO [dbo].[LEGL_ProductContracts]
			(ProductFamilyID, ProductID, ArticleID, RelativeIndex, IsMandatory, IsPreselected, IsLinkOnly, CratedOnUtc, CreatedBy, AvailableOptions)
		VALUES
			(@ProductFamilyID, @ProductID, @ArticleID, @RelativeIndex, @IsMandatory, @IsPreselected, @IsLinkOnly, @CreatedOnUtc, @CreatedBy, @AvailableOptions)
	
		DECLARE @ProductContractID int
		SELECT @ProductContractID = scope_identity()
	
		--insert relation Contract-ProductContract
		INSERT INTO [dbo].[LEGL_ProductContractRelations]
			(ContractCode, CompanyID, Version, ProductContractID)
		VALUES
			(@ContractCode, @CompanyID, @Version, @ProductContractID)
	
	COMMIT TRANSACTION
	
END

GO



if exists (select 1 from sys.procedures where name = 'InsertWorkflowContract')
	drop proc [InsertWorkflowContract]
go
CREATE PROCEDURE [dbo].[InsertWorkflowContract]
	@ContractCode varchar(32), 
	@CompanyID int, 
	@Version int, 
	@CreatedOnUtc datetime, 
	@CreatedBy varchar(64),
	@WorkflowID varchar(64),
	@StepID int = null,
	@RelativeIndex int,
	@IsMandatory bit,
	@IsPreselected bit,
	@IsLinkOnly bit,
    @AvailableOptions int
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

    SET XACT_ABORT ON
	BEGIN TRANSACTION

		--insert Contract
		INSERT INTO [dbo].[LEGL_Contracts]
			   ([ContractCode], [CompanyID], [Version], [CreatedOnUtc], [CreatedBy])
		 VALUES
			   (@ContractCode, @CompanyID, @Version, @CreatedOnUtc, @CreatedBy)


		--insert WorkflowContract
		INSERT INTO [dbo].[LEGL_WorkflowContracts]
			(WorkflowID, StepID, RelativeIndex, IsMandatory, IsPreselected, IsLinkOnly, CreatedOnUtc, CreatedBy, AvailableOptions)
		VALUES
			(@WorkflowID, @StepID, @RelativeIndex, @IsMandatory, @IsPreselected, @IsLinkOnly, @CreatedOnUtc, @CreatedBy, @AvailableOptions)
	
		DECLARE @WorkflowContractID int
		SELECT @WorkflowContractID = scope_identity()
	
		--insert relation Contract-WorkflowContract
		INSERT INTO [dbo].[LEGL_WorkflowContractRelations]
			(ContractCode, CompanyID, Version, WorkflowContractID)
		VALUES
			(@ContractCode, @CompanyID, @Version, @WorkflowContractID)
	
	COMMIT TRANSACTION
	
END

GO





