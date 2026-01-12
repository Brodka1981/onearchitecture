  Use ArubaCommSys
  GO

  DECLARE @CategoryCode nvarchar(20) = 'SSL'
  DECLARE @ParentCategory nvarchar(20) = 'DED-SRV'

  DECLARE @ParentCategoryID int

  SELECT @ParentCategoryID = ProductCategoryId from [ArubaCommSys].[dbo].[COMM_ProductCategories] where ProductCategoryCode = @ParentCategory

  If NOT EXISTS(select 1 from [ArubaCommSys].[dbo].[COMM_ProductCategories] where ProductCategoryCode = @CategoryCode and ParentCategoryID = @ParentCategoryID)
  BEGIN

	  INSERT INTO [ArubaCommSys].[dbo].[COMM_ProductCategories] (ProductCategoryCode, Name, ParentCategoryID, SellerSubjectID)
	  VALUES(@CategoryCode, 'Certificati SSL', @ParentCategoryID, 1)
  END
  GO