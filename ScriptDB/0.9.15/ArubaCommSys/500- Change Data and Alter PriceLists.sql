use ArubaCommSys
SET XACT_ABORT ON
begin tran

IF NOT EXISTS (select * from sys.columns where  Name = N'ProductCategoryID' and Object_ID = Object_ID(N'COMM_PriceLists'))
BEGIN
	
	--Add field to PriceLists table
	alter table COMM_PriceLists add ProductCategoryID int null 	
END
GO

--Assign SD category to PriceLists default SD
update COMM_PriceLists
	set ProductCategoryID = (select ProductCategoryID from COMM_ProductCategories where ProductCategoryCode='DED-SRV')	 
    where ProductCategoryID is null

if not exists(select * from COMM_PriceLists where PriceListCode = 'MSO365_2015')
BEGIN
	
	------------------------------------------------------------------------------------------------------------------------	
	--Create new priceList for Office
	declare @OfficeCategoryId int
	declare @PriceListCode varchar(50)
	
	select @OfficeCategoryId=ProductCategoryID  from COMM_ProductCategories	 where ProductCategoryCode='MSO365'	 
	set @PriceListCode='MSO365_2015'
	
	INSERT INTO [dbo].[COMM_PriceLists]
		([PriceListCode],[Name],[CurrencyID],[BrandID],[CompanyID],[CreatedOnUtc],[CreatedBy],[ModifyOnUtc],[ModifiedBy],[ValidityBeginUtc],[ProductCategoryID])
	VALUES
		(@PriceListCode,@PriceListCode,2,2,1,GETDATE(),'system',null,null,'1900-01-01',@OfficeCategoryId)

	------------------------------------------------------------------------------------------------------------------------
	--Insert elements of Office with new prices
			declare @PriceListID int 
			declare @CompanyID int 
			declare @BrandID int 

			select @CompanyID = SubjectId from CUST_Subjects where SubjectCode='Aruba' and SubjectTypeId = 2
			select @BrandID = BrandId from COMM_Brands where BrandCode='Aruba'
			select @PriceListID=PriceListID from COMM_PriceLists where PriceListCode=@PriceListCode

			declare @MSOPROD_Ess_Id int
			select @MSOPROD_Ess_Id=ProductId from COMM_Products where ProductCode='MSO365-ESS' AND SellerSubjectID = @CompanyID
			declare @MSOPROD_Bus_Id int
			select @MSOPROD_Bus_Id=ProductId from COMM_Products where ProductCode='MSO365-BUS' AND SellerSubjectID = @CompanyID
			declare @MSOPROD_Pre_Id int
			select @MSOPROD_Pre_Id=ProductId from COMM_Products where ProductCode='MSO365-PRE' AND SellerSubjectID = @CompanyID

			--First purchase Essential
			IF NOT EXISTS (SELECT TOP 1 1 AS 'X' 
					 FROM [dbo].[COMM_PriceListElements] 
					WHERE ProductID = @MSOPROD_Ess_Id 
					  and PriceListID = @PriceListID 
					  and PricingTypeID = 2 ) 
				INSERT INTO [dbo].[COMM_PriceListElements] ([Price], [MaxDurationPeriods], [DurationPeriods], [PeriodTypeID], [PricingTypeID], [ProductID], [StatusID], [PriceListID], [CreatedOnUtc], [CreatedBy], [ModifyOnUtc], [ModifiedBy], [ModifierCallback]) 
				VALUES(3.37, 12, 1, 15, 2, @MSOPROD_Ess_Id, 1, @PriceListID, GETUTCDATE(), 'system', NULL, NULL, NULL)        

			--Renew Essential
			IF NOT EXISTS (SELECT TOP 1 1 AS 'X' 
					 FROM [dbo].[COMM_PriceListElements] 
					WHERE ProductID = @MSOPROD_Ess_Id 
					  and PriceListID = @PriceListID 
					  and PricingTypeID = 3 ) 
				INSERT INTO [dbo].[COMM_PriceListElements] ([Price], [MaxDurationPeriods], [DurationPeriods], [PeriodTypeID], [PricingTypeID], [ProductID], [StatusID], [PriceListID], [CreatedOnUtc], [CreatedBy], [ModifyOnUtc], [ModifiedBy], [ModifierCallback]) 
				VALUES(3.37, 12, 1, 15, 3, @MSOPROD_Ess_Id, 1, @PriceListID, GETUTCDATE(), 'system', NULL, NULL, NULL)        

			--First purchase Business
			IF NOT EXISTS (SELECT TOP 1 1 AS 'X' 
					 FROM [dbo].[COMM_PriceListElements] 
					WHERE ProductID = @MSOPROD_Bus_Id 
					  and PriceListID = @PriceListID 
					  and PricingTypeID = 2 ) 
				INSERT INTO [dbo].[COMM_PriceListElements] ([Price], [MaxDurationPeriods], [DurationPeriods], [PeriodTypeID], [PricingTypeID], [ProductID], [StatusID], [PriceListID], [CreatedOnUtc], [CreatedBy], [ModifyOnUtc], [ModifiedBy], [ModifierCallback]) 
				VALUES(7.07, 12, 1, 15, 2, @MSOPROD_Bus_Id, 1, @PriceListID, GETUTCDATE(), 'system', NULL, NULL, NULL)        	

			--Renew Business
			IF NOT EXISTS (SELECT TOP 1 1 AS 'X' 
					 FROM [dbo].[COMM_PriceListElements] 
					WHERE ProductID = @MSOPROD_Bus_Id 
					  and PriceListID = @PriceListID 
					  and PricingTypeID = 3 ) 
				INSERT INTO [dbo].[COMM_PriceListElements] ([Price], [MaxDurationPeriods], [DurationPeriods], [PeriodTypeID], [PricingTypeID], [ProductID], [StatusID], [PriceListID], [CreatedOnUtc], [CreatedBy], [ModifyOnUtc], [ModifiedBy], [ModifierCallback]) 
				VALUES(7.07, 12, 1, 15, 3, @MSOPROD_Bus_Id, 1, @PriceListID, GETUTCDATE(), 'system', NULL, NULL, NULL)    

			--First purchase Premium	
			IF NOT EXISTS (SELECT TOP 1 1 AS 'X' 
					 FROM [dbo].[COMM_PriceListElements] 
					WHERE ProductID = @MSOPROD_Pre_Id
					  and PriceListID = @PriceListID 
					  and PricingTypeID = 2 ) 
				INSERT INTO [dbo].[COMM_PriceListElements] ([Price], [MaxDurationPeriods], [DurationPeriods], [PeriodTypeID], [PricingTypeID], [ProductID], [StatusID], [PriceListID], [CreatedOnUtc], [CreatedBy], [ModifyOnUtc], [ModifiedBy], [ModifierCallback]) 
				VALUES(8.44, 12, 1, 15, 2, @MSOPROD_Pre_Id, 1, @PriceListID, GETUTCDATE(), 'system', NULL, NULL, NULL)        	

			--First purchase Premium	
			IF NOT EXISTS (SELECT TOP 1 1 AS 'X' 
					 FROM [dbo].[COMM_PriceListElements] 
					WHERE ProductID = @MSOPROD_Pre_Id
					  and PriceListID = @PriceListID 
					  and PricingTypeID = 3 ) 
				INSERT INTO [dbo].[COMM_PriceListElements] ([Price], [MaxDurationPeriods], [DurationPeriods], [PeriodTypeID], [PricingTypeID], [ProductID], [StatusID], [PriceListID], [CreatedOnUtc], [CreatedBy], [ModifyOnUtc], [ModifiedBy], [ModifierCallback]) 
				VALUES(8.44, 12, 1, 15, 3, @MSOPROD_Pre_Id, 1, @PriceListID, GETUTCDATE(), 'system', NULL, NULL, NULL)      

	
	
	
	
	
	------------------------------------------------------------------------------------------------------------------------
	--Delete office from other pricelist
	--Delete From COMM_PriceListElements where ProductID in 
	--	(select ProductID 
	--		from COMM_Products
	--		where ProductCategoryID=@OfficeCategoryId)
	--	and PriceListID <> @PriceListID





END
GO

--Set not null field
ALTER TABLE COMM_PriceLists ALTER COLUMN ProductCategoryID int not null 
GO

--Add FK		
IF NOT EXISTS(SELECT * FROM sys.foreign_keys WHERE name = 'FK_COMM_PriceLists_COMM_ProductCategories')
BEGIN
	ALTER TABLE [dbo].[COMM_PriceLists]  WITH CHECK ADD  CONSTRAINT [FK_COMM_PriceLists_COMM_ProductCategories] FOREIGN KEY([ProductCategoryID])
	REFERENCES [dbo].[COMM_ProductCategories] ([ProductCategoryID])
END
GO
	
commit
go