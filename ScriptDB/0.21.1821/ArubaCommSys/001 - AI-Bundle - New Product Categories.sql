  Use ArubaCommSys
  GO

  DECLARE @CategoryCode nvarchar(20)
  DECLARE @ParentCategory nvarchar(20)
  DECLARE @ParentCategoryID int

  SET @CategoryCode = 'GPUNV'
  SET @ParentCategory = 'ACCESSORIESNV'

  SELECT @ParentCategoryID = ProductCategoryId from [ArubaCommSys].[dbo].[COMM_ProductCategories] where ProductCategoryCode = @ParentCategory

  If NOT EXISTS(select 1 from [ArubaCommSys].[dbo].[COMM_ProductCategories] where ProductCategoryCode = @CategoryCode and ParentCategoryID = @ParentCategoryID)
  BEGIN

	  INSERT INTO [ArubaCommSys].[dbo].[COMM_ProductCategories] (ProductCategoryCode, Name, ParentCategoryID, SellerSubjectID)
	  VALUES(@CategoryCode, 'GPU (Base)', @ParentCategoryID, 1)
  END

  SET @CategoryCode = 'GPU'
  SET @ParentCategory = 'ACCESSORIES'

  SELECT @ParentCategoryID = ProductCategoryId from [ArubaCommSys].[dbo].[COMM_ProductCategories] where ProductCategoryCode = @ParentCategory

  If NOT EXISTS(select 1 from [ArubaCommSys].[dbo].[COMM_ProductCategories] where ProductCategoryCode = @CategoryCode and ParentCategoryID = @ParentCategoryID)
  BEGIN

	  INSERT INTO [ArubaCommSys].[dbo].[COMM_ProductCategories] (ProductCategoryCode, Name, ParentCategoryID, SellerSubjectID)
	  VALUES(@CategoryCode, 'GPU', @ParentCategoryID, 1)
  END


  SET @CategoryCode = 'AI-BUNDLE'
  SET @ParentCategory = 'SERVER'

  SELECT @ParentCategoryID = ProductCategoryId from [ArubaCommSys].[dbo].[COMM_ProductCategories] where ProductCategoryCode = @ParentCategory

  If NOT EXISTS(select 1 from [ArubaCommSys].[dbo].[COMM_ProductCategories] where ProductCategoryCode = @CategoryCode and ParentCategoryID = @ParentCategoryID)
  BEGIN

	  INSERT INTO [ArubaCommSys].[dbo].[COMM_ProductCategories] (ProductCategoryCode, Name, ParentCategoryID, SellerSubjectID)
	  VALUES(@CategoryCode, 'Server AI-BUNDLE', @ParentCategoryID, 1)
  END
  GO
