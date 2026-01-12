BEGIN TRANSACTION

if not exists (SELECT *  FROM INFORMATION_SCHEMA.REFERENTIAL_CONSTRAINTS 
    WHERE CONSTRAINT_NAME = 'FK_COMM_ArticleConfigs_COMM_Articles')
begin
	ALTER TABLE [dbo].[COMM_ArticleConfigs]  WITH CHECK ADD  CONSTRAINT [FK_COMM_ArticleConfigs_COMM_Articles] FOREIGN KEY([ArticleID])
	REFERENCES [dbo].[COMM_Articles] ([ArticleID])
	

	ALTER TABLE [dbo].[COMM_ArticleConfigs] CHECK CONSTRAINT [FK_COMM_ArticleConfigs_COMM_Articles]
end 
GO
	
if not exists (SELECT *  FROM INFORMATION_SCHEMA.REFERENTIAL_CONSTRAINTS 
    WHERE CONSTRAINT_NAME = 'FK_COMM_ArticleConfigs_COMM_Categories')
begin	
	
	ALTER TABLE [dbo].[COMM_ArticleConfigs]  WITH CHECK ADD  CONSTRAINT [FK_COMM_ArticleConfigs_COMM_Categories] FOREIGN KEY([CategoryID])
	REFERENCES [dbo].[COMM_Categories] ([CategoryID])	

	ALTER TABLE [dbo].[COMM_ArticleConfigs] CHECK CONSTRAINT [FK_COMM_ArticleConfigs_COMM_Categories]
end

GO

if not exists (SELECT *  FROM INFORMATION_SCHEMA.REFERENTIAL_CONSTRAINTS 
    WHERE CONSTRAINT_NAME = 'FK_COMM_ArticleRelations_COMM_Packages')
begin

	ALTER TABLE [dbo].[COMM_ArticleRelations]  WITH CHECK ADD  CONSTRAINT [FK_COMM_ArticleRelations_COMM_Packages] FOREIGN KEY([PackageID])
	REFERENCES [dbo].[COMM_Packages] ([PackageID])

	ALTER TABLE [dbo].[COMM_ArticleRelations] CHECK CONSTRAINT [FK_COMM_ArticleRelations_COMM_Packages]

end

GO

if not exists (SELECT *  FROM INFORMATION_SCHEMA.REFERENTIAL_CONSTRAINTS 
    WHERE CONSTRAINT_NAME = 'FK_COMM_ArticleRelations_COMM_Packages1')
begin

	ALTER TABLE [dbo].[COMM_ArticleRelations]  WITH CHECK ADD  CONSTRAINT [FK_COMM_ArticleRelations_COMM_Packages1] FOREIGN KEY([ReplacementPackageID])
	REFERENCES [dbo].[COMM_Packages] ([PackageID])

	ALTER TABLE [dbo].[COMM_ArticleRelations] CHECK CONSTRAINT [FK_COMM_ArticleRelations_COMM_Packages1]

end

GO

if not exists (SELECT *  FROM INFORMATION_SCHEMA.REFERENTIAL_CONSTRAINTS 
    WHERE CONSTRAINT_NAME = 'FK_COMM_Articles_COMM_Categories')
begin

	ALTER TABLE [dbo].[COMM_Articles]  WITH CHECK ADD  CONSTRAINT [FK_COMM_Articles_COMM_Categories] FOREIGN KEY([CategoryID])
	REFERENCES [dbo].[COMM_Categories] ([CategoryID])

	ALTER TABLE [dbo].[COMM_Articles] CHECK CONSTRAINT [FK_COMM_Articles_COMM_Categories]

end

GO

if not exists (SELECT *  FROM INFORMATION_SCHEMA.REFERENTIAL_CONSTRAINTS 
    WHERE CONSTRAINT_NAME = 'FK_COMM_DiscountPlansPackages_COMM_DiscountPlans')
begin

	ALTER TABLE [dbo].[COMM_DiscountPlansPackages]  WITH CHECK ADD  CONSTRAINT [FK_COMM_DiscountPlansPackages_COMM_DiscountPlans] FOREIGN KEY([DiscountPlanID])
	REFERENCES [dbo].[COMM_DiscountPlans] ([DiscountPlanID])

	ALTER TABLE [dbo].[COMM_DiscountPlansPackages] CHECK CONSTRAINT [FK_COMM_DiscountPlansPackages_COMM_DiscountPlans]
end

GO

if not exists (SELECT *  FROM INFORMATION_SCHEMA.REFERENTIAL_CONSTRAINTS 
    WHERE CONSTRAINT_NAME = 'FK_COMM_DiscountPlansPackages_COMM_Packages')
begin

	ALTER TABLE [dbo].[COMM_DiscountPlansPackages]  WITH CHECK ADD  CONSTRAINT [FK_COMM_DiscountPlansPackages_COMM_Packages] FOREIGN KEY([PackageID])
	REFERENCES [dbo].[COMM_Packages] ([PackageID])

	ALTER TABLE [dbo].[COMM_DiscountPlansPackages] CHECK CONSTRAINT [FK_COMM_DiscountPlansPackages_COMM_Packages]
end

GO

if not exists (SELECT *  FROM INFORMATION_SCHEMA.REFERENTIAL_CONSTRAINTS 
    WHERE CONSTRAINT_NAME = 'FK_COMM_PackageRelations_COMM_Packages')
begin

	ALTER TABLE [dbo].[COMM_PackageRelations]  WITH CHECK ADD  CONSTRAINT [FK_COMM_PackageRelations_COMM_Packages] FOREIGN KEY([PackageID_From])
	REFERENCES [dbo].[COMM_Packages] ([PackageID])

	ALTER TABLE [dbo].[COMM_PackageRelations] CHECK CONSTRAINT [FK_COMM_PackageRelations_COMM_Packages]
end

GO

if not exists (SELECT *  FROM INFORMATION_SCHEMA.REFERENTIAL_CONSTRAINTS 
    WHERE CONSTRAINT_NAME = 'FK_COMM_PackageRelations_COMM_Packages1')
begin

	ALTER TABLE [dbo].[COMM_PackageRelations]  WITH CHECK ADD  CONSTRAINT [FK_COMM_PackageRelations_COMM_Packages1] FOREIGN KEY([PackageID_To])
	REFERENCES [dbo].[COMM_Packages] ([PackageID])

	ALTER TABLE [dbo].[COMM_PackageRelations] CHECK CONSTRAINT [FK_COMM_PackageRelations_COMM_Packages1]
end

GO
	
if not exists (SELECT *  FROM INFORMATION_SCHEMA.REFERENTIAL_CONSTRAINTS 
    WHERE CONSTRAINT_NAME = 'FK_COMM_PackagesArticles_COMM_Articles')
begin

	ALTER TABLE [dbo].[COMM_PackagesArticles]  WITH CHECK ADD  CONSTRAINT [FK_COMM_PackagesArticles_COMM_Articles] FOREIGN KEY([ArticleID])
	REFERENCES [dbo].[COMM_Articles] ([ArticleID])

	ALTER TABLE [dbo].[COMM_PackagesArticles] CHECK CONSTRAINT [FK_COMM_PackagesArticles_COMM_Articles]
end

GO

if not exists (SELECT *  FROM INFORMATION_SCHEMA.REFERENTIAL_CONSTRAINTS 
    WHERE CONSTRAINT_NAME = 'FK_COMM_PackagesArticles_COMM_Packages')
begin

	ALTER TABLE [dbo].[COMM_PackagesArticles]  WITH CHECK ADD  CONSTRAINT [FK_COMM_PackagesArticles_COMM_Packages] FOREIGN KEY([PackegeID])
	REFERENCES [dbo].[COMM_Packages] ([PackageID])

	ALTER TABLE [dbo].[COMM_PackagesArticles] CHECK CONSTRAINT [FK_COMM_PackagesArticles_COMM_Packages]
end

GO

if not exists (SELECT *  FROM INFORMATION_SCHEMA.REFERENTIAL_CONSTRAINTS 
    WHERE CONSTRAINT_NAME = 'FK_COMM_PackagesArticles_COMM_Packages1')
begin

	ALTER TABLE [dbo].[COMM_PackagesArticles]  WITH CHECK ADD  CONSTRAINT [FK_COMM_PackagesArticles_COMM_Packages1] FOREIGN KEY([ReferencePackageID])
	REFERENCES [dbo].[COMM_Packages] ([PackageID])

	ALTER TABLE [dbo].[COMM_PackagesArticles] CHECK CONSTRAINT [FK_COMM_PackagesArticles_COMM_Packages1]

end

GO

if not exists (SELECT *  FROM INFORMATION_SCHEMA.REFERENTIAL_CONSTRAINTS 
    WHERE CONSTRAINT_NAME = 'FK_COMM_PriceListElements_COMM_Packages')
begin

	ALTER TABLE [dbo].[COMM_PriceListElements]  WITH CHECK ADD  CONSTRAINT [FK_COMM_PriceListElements_COMM_Packages] FOREIGN KEY([PackageID])
	REFERENCES [dbo].[COMM_Packages] ([PackageID])

	ALTER TABLE [dbo].[COMM_PriceListElements] CHECK CONSTRAINT [FK_COMM_PriceListElements_COMM_Packages]
end

GO

if not exists (SELECT *  FROM INFORMATION_SCHEMA.REFERENTIAL_CONSTRAINTS 
    WHERE CONSTRAINT_NAME = 'FK_COMM_PriceListElements_COMM_PriceLists')
begin

	ALTER TABLE [dbo].[COMM_PriceListElements]  WITH CHECK ADD  CONSTRAINT [FK_COMM_PriceListElements_COMM_PriceLists] FOREIGN KEY([PriceListID])
	REFERENCES [dbo].[COMM_PriceLists] ([PriceListID])

	ALTER TABLE [dbo].[COMM_PriceListElements] CHECK CONSTRAINT [FK_COMM_PriceListElements_COMM_PriceLists]
end

GO

if not exists (SELECT *  FROM INFORMATION_SCHEMA.REFERENTIAL_CONSTRAINTS 
    WHERE CONSTRAINT_NAME = 'FK_COMM_PriceListElementsDiscountPlans_COMM_DiscountPlans')
begin

	ALTER TABLE [dbo].[COMM_PriceListElementsDiscountPlans]  WITH CHECK ADD  CONSTRAINT [FK_COMM_PriceListElementsDiscountPlans_COMM_DiscountPlans] FOREIGN KEY([DiscountPlanID])
	REFERENCES [dbo].[COMM_DiscountPlans] ([DiscountPlanID])

	ALTER TABLE [dbo].[COMM_PriceListElementsDiscountPlans] CHECK CONSTRAINT [FK_COMM_PriceListElementsDiscountPlans_COMM_DiscountPlans]
end

GO

if not exists (SELECT *  FROM INFORMATION_SCHEMA.REFERENTIAL_CONSTRAINTS 
    WHERE CONSTRAINT_NAME = 'FK_COMM_PriceListElementsDiscountPlans_COMM_PriceListElements')
begin

	ALTER TABLE [dbo].[COMM_PriceListElementsDiscountPlans]  WITH CHECK ADD  CONSTRAINT [FK_COMM_PriceListElementsDiscountPlans_COMM_PriceListElements] FOREIGN KEY([PriceListElementID])
	REFERENCES [dbo].[COMM_PriceListElements] ([PriceListelementID])

	ALTER TABLE [dbo].[COMM_PriceListElementsDiscountPlans] CHECK CONSTRAINT [FK_COMM_PriceListElementsDiscountPlans_COMM_PriceListElements]
end 

GO

if not exists (SELECT *  FROM INFORMATION_SCHEMA.REFERENTIAL_CONSTRAINTS 
    WHERE CONSTRAINT_NAME = 'FK_COMM_PriceListsDiscountPlans_COMM_DiscountPlans')
begin

	ALTER TABLE [dbo].[COMM_PriceListsDiscountPlans]  WITH CHECK ADD  CONSTRAINT [FK_COMM_PriceListsDiscountPlans_COMM_DiscountPlans] FOREIGN KEY([DiscountPlanID])
	REFERENCES [dbo].[COMM_DiscountPlans] ([DiscountPlanID])

	ALTER TABLE [dbo].[COMM_PriceListsDiscountPlans] CHECK CONSTRAINT [FK_COMM_PriceListsDiscountPlans_COMM_DiscountPlans]
end

GO

if not exists (SELECT *  FROM INFORMATION_SCHEMA.REFERENTIAL_CONSTRAINTS 
    WHERE CONSTRAINT_NAME = 'FK_COMM_PriceListsDiscountPlans_COMM_PriceLists')
begin
	ALTER TABLE [dbo].[COMM_PriceListsDiscountPlans]  WITH CHECK ADD  CONSTRAINT [FK_COMM_PriceListsDiscountPlans_COMM_PriceLists] FOREIGN KEY([PriceListID])
	REFERENCES [dbo].[COMM_PriceLists] ([PriceListID])

	ALTER TABLE [dbo].[COMM_PriceListsDiscountPlans] CHECK CONSTRAINT [FK_COMM_PriceListsDiscountPlans_COMM_PriceLists]
end

GO

if not exists (SELECT *  FROM INFORMATION_SCHEMA.REFERENTIAL_CONSTRAINTS 
    WHERE CONSTRAINT_NAME = 'FK_COMM_Products_COMM_Packages')
begin

	ALTER TABLE [dbo].[COMM_Products]  WITH CHECK ADD  CONSTRAINT [FK_COMM_Products_COMM_Packages] FOREIGN KEY([PackageID])
	REFERENCES [dbo].[COMM_Packages] ([PackageID])

	ALTER TABLE [dbo].[COMM_Products] CHECK CONSTRAINT [FK_COMM_Products_COMM_Packages]
end

GO

if not exists (SELECT *  FROM INFORMATION_SCHEMA.REFERENTIAL_CONSTRAINTS 
    WHERE CONSTRAINT_NAME = 'FK_COMM_Products_COMM_ProductFamilies')
begin

	ALTER TABLE [dbo].[COMM_Products]  WITH CHECK ADD  CONSTRAINT [FK_COMM_Products_COMM_ProductFamilies] FOREIGN KEY([ProductFamilyID])
	REFERENCES [dbo].[COMM_ProductFamilies] ([ProductFamilyID])

	ALTER TABLE [dbo].[COMM_Products] CHECK CONSTRAINT [FK_COMM_Products_COMM_ProductFamilies]
end

GO

if not exists (SELECT *  FROM INFORMATION_SCHEMA.REFERENTIAL_CONSTRAINTS 
    WHERE CONSTRAINT_NAME = 'FK_COMM_Articles_COMM_Status')
begin

	ALTER TABLE [dbo].[COMM_Articles]  WITH CHECK ADD  CONSTRAINT [FK_COMM_Articles_COMM_Status] FOREIGN KEY([StatusID])
	REFERENCES [dbo].[COMM_Status] ([StatusID])

	ALTER TABLE [dbo].[COMM_Articles] CHECK CONSTRAINT [FK_COMM_Articles_COMM_Status]

end

GO

if not exists (SELECT *  FROM INFORMATION_SCHEMA.REFERENTIAL_CONSTRAINTS 
    WHERE CONSTRAINT_NAME = 'FK_COMM_Packages_COMM_Status')
begin

	ALTER TABLE [dbo].[COMM_Packages]  WITH CHECK ADD  CONSTRAINT [FK_COMM_Packages_COMM_Status] FOREIGN KEY([StatusID])
	REFERENCES [dbo].[COMM_Status] ([StatusID])

	ALTER TABLE [dbo].[COMM_Packages] CHECK CONSTRAINT [FK_COMM_Packages_COMM_Status]

end

GO

if not exists (SELECT *  FROM INFORMATION_SCHEMA.REFERENTIAL_CONSTRAINTS 
    WHERE CONSTRAINT_NAME = 'FK_COMM_PriceListElements_COMM_Status')
begin

	ALTER TABLE [dbo].[COMM_PriceListElements]  WITH CHECK ADD  CONSTRAINT [FK_COMM_PriceListElements_COMM_Status] FOREIGN KEY([StatusID])
	REFERENCES [dbo].[COMM_Status] ([StatusID])

	ALTER TABLE [dbo].[COMM_PriceListElements] CHECK CONSTRAINT [FK_COMM_PriceListElements_COMM_Status]

end

GO

if not exists (SELECT *  FROM INFORMATION_SCHEMA.REFERENTIAL_CONSTRAINTS 
    WHERE CONSTRAINT_NAME = 'FK_COMM_ProductFamilies_COMM_Status')
begin

	ALTER TABLE [dbo].[COMM_ProductFamilies]  WITH CHECK ADD  CONSTRAINT [FK_COMM_ProductFamilies_COMM_Status] FOREIGN KEY([StatusID])
	REFERENCES [dbo].[COMM_Status] ([StatusID])

	ALTER TABLE [dbo].[COMM_ProductFamilies] CHECK CONSTRAINT [FK_COMM_ProductFamilies_COMM_Status]

end

GO

if not exists (SELECT *  FROM INFORMATION_SCHEMA.REFERENTIAL_CONSTRAINTS 
    WHERE CONSTRAINT_NAME = 'FK_COMM_Products_COMM_Status')
begin
	
	ALTER TABLE [dbo].[COMM_Products]  WITH CHECK ADD  CONSTRAINT [FK_COMM_Products_COMM_Status] FOREIGN KEY([StatusID])
	REFERENCES [dbo].[COMM_Status] ([StatusID])

	ALTER TABLE [dbo].[COMM_Products] CHECK CONSTRAINT [FK_COMM_Products_COMM_Status]

end

GO

if not exists (SELECT *  FROM INFORMATION_SCHEMA.REFERENTIAL_CONSTRAINTS 
    WHERE CONSTRAINT_NAME = 'FK_COMM_Categories_COMM_Categories')
begin
	
	ALTER TABLE [dbo].[COMM_Categories]  WITH CHECK ADD  CONSTRAINT [FK_COMM_Categories_COMM_Categories] FOREIGN KEY([ParentCategoryID])
	REFERENCES [dbo].[COMM_Categories] ([CategoryID])

	ALTER TABLE [dbo].[COMM_Categories] CHECK CONSTRAINT [FK_COMM_Categories_COMM_Categories]

end


GO

COMMIT

GO