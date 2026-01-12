USE [ArubaCommSys]
GO

IF NOT EXISTS( SELECT 1 FROM sys.columns WHERE Name = N'FromQuantity' AND Object_ID = Object_ID(N'COMM_PriceModifierRules'))
BEGIN
    ALTER TABLE dbo.COMM_PriceModifierRules ADD FromQuantity int NULL  
END
GO

if exists (select * from sys.indexes where name ='IX_unique_rule')
begin
	drop index [dbo].[COMM_PriceModifierRules].IX_unique_rule
end

/****** Object:  Index [IX_unique_rule]    Script Date: 27/10/2016 09:27:34 ******/
CREATE UNIQUE NONCLUSTERED INDEX [IX_unique_rule] ON [dbo].[COMM_PriceModifierRules]
(
	[BrandID] ASC,
	[CustomerID] ASC,
	[PriceListID] ASC,
	[ProductID] ASC,
	[CategoryID] ASC,
	[ParentProductID] ASC,
	[ParentCategoryID] ASC,
	[ProvisioningParameterName] ASC,
	[ProvisioningParameterValueExpression] ASC,
	[PricingTypeID] ASC,
	[FromQuantity] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
