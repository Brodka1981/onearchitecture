use ArubaCommSys

declare @id int;
declare @idcatA1 int;
declare @idcatA2 int;
declare @idcatA3 int;
declare @idcatB1 int;
declare @idcatB2 int;

IF NOT EXISTS ( select * from COMM_ProductCategories where productcategorycode = 'OS-Ubuntu')
BEGIN
    INSERT INTO COMM_ProductCategories (productcategorycode, [Name], ParentCategoryID, SellerSubjectID) VALUES ('OS-Ubuntu', 'Sistema Operativo Ubuntu', (select top 1 productcategoryid from COMM_ProductCategories where productcategorycode = 'OS-Linux'), 1)

	SET @id=SCOPE_IDENTITY()
END
ELSE
BEGIN 
    SET @id = (select top 1 productcategoryid from COMM_ProductCategories where productcategorycode = 'OS-Ubuntu')
END

SET @idcatA1 = (select top 1 productcategoryid from COMM_ProductCategories where productcategoryCode = 'PSKW')
SET @idcatA2 = (select top 1 productcategoryid from COMM_ProductCategories where productcategoryCode = 'PSKMW')
SET @idcatA3 = (select top 1 productcategoryid from COMM_ProductCategories where productcategoryCode = 'PSKLPW')

SET @idcatB1 = (select top 1 productcategoryid from COMM_ProductCategories where productcategoryCode = 'DB-MSSQL')
SET @idcatB2 = (select top 1 productcategoryid from COMM_ProductCategories where productcategoryCode = 'OSL')

IF NOT EXISTS ( select * from COMM_CatalogRules where ProductCategoryBID = @id and ProductCategoryAID = @idcatA1)
BEGIN
    INSERT INTO COMM_CatalogRules (CatalogRuleTypeID, BrandID, ProductCategoryAID, ProductCategoryBID, Locked) VALUES (3, 2, @idcatA1, @id, 0)
END

IF NOT EXISTS ( select * from COMM_CatalogRules where ProductCategoryBID = @id and ProductCategoryAID = @idcatA2)
BEGIN
    INSERT INTO COMM_CatalogRules (CatalogRuleTypeID, BrandID, ProductCategoryAID, ProductCategoryBID, Locked) VALUES (3, 2, @idcatA2, @id, 0)
END

IF NOT EXISTS ( select * from COMM_CatalogRules where ProductCategoryBID = @id and ProductCategoryAID = @idcatA3)
BEGIN
    INSERT INTO COMM_CatalogRules (CatalogRuleTypeID, BrandID, ProductCategoryAID, ProductCategoryBID, Locked) VALUES (3, 2, @idcatA3, @id, 0)
END

IF NOT EXISTS ( select * from COMM_CatalogRules where ProductCategoryBID = @idcatB1 and ProductCategoryAID = @id)
BEGIN
    INSERT INTO COMM_CatalogRules (CatalogRuleTypeID, BrandID, ProductCategoryAID, ProductCategoryBID, Locked) VALUES (3, 2, @id, @idcatB1, 0)
END

IF NOT EXISTS ( select * from COMM_CatalogRules where ProductCategoryBID = @idcatB2 and ProductCategoryAID = @id)
BEGIN
    INSERT INTO COMM_CatalogRules (CatalogRuleTypeID, BrandID, ProductCategoryAID, ProductCategoryBID, Locked) VALUES (3, 2, @id, @idcatB2, 0)
END

update COMM_Products set ProductCategoryID = @id where ProductCode = 'OS2_19A'
