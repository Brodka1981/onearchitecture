USE [ArubaCommSys]
GO

/****** Object:  Table [dbo].[COMM_Discounts]    Script Date: 28/02/2017 15:10:54 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[COMM_Discounts]') AND type in (N'U'))
BEGIN

	CREATE TABLE [dbo].[COMM_Discounts](
		[DiscountID] [int] IDENTITY(1,1) NOT NULL,
		[DiscountCode] [varchar](50) NOT NULL,
		[DiscountDescription] [varchar](250) NULL,
		[BrandID] [int] NOT NULL,
		[PriceListID] [int] NOT NULL,
		[ProductID] [int] NULL,
		[CategoryID] [int] NULL,
		[PricingTypeID] [int] NULL,
		[ProvisioningParameterName] [nvarchar](50) NULL,
		[ProvisioningParameterValueExpression] [nvarchar](50) NULL,
		[Context] [nvarchar](50) NULL,		
		[FromQuantity] [int] NULL,
		[ToQuantity] [int] NULL,
		[FromDuration] [int] NULL,
		[ToDuration] [int] NULL,
		[Discount] [decimal](18, 2) NULL,
		[DiscountRate] [decimal](18, 2) NULL,		
		[BehaviourType] [int] NOT NULL,
		[ProductIdDiscount] [int] NULL,
		[ApplyDuration] [int] NULL,
		[ApplyQuantity] [int] NULL,
		[OrderIndex] [int] NULL,
		[ValidityBeginUtc] [datetime] NOT NULL,
		[ValidityEndUtc] [datetime] NULL,
	 CONSTRAINT [PK_COMM_Discounts] PRIMARY KEY CLUSTERED 
	(
		[DiscountID] ASC
	)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = ON, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90) ON [PRIMARY]
	) ON [PRIMARY]	

	ALTER TABLE [dbo].[COMM_Discounts]  WITH CHECK ADD  CONSTRAINT [FK_COMM_Discounts_COMM_Brands] FOREIGN KEY([BrandID])
	REFERENCES [dbo].[COMM_Brands] ([BrandId])
	

	ALTER TABLE [dbo].[COMM_Discounts] CHECK CONSTRAINT [FK_COMM_Discounts_COMM_Brands]
	

	ALTER TABLE [dbo].[COMM_Discounts]  WITH CHECK ADD  CONSTRAINT [FK_COMM_Discounts_COMM_PricingTypes] FOREIGN KEY([PricingTypeID])
	REFERENCES [dbo].[COMM_PricingTypes] ([PricingTypeID])
	

	ALTER TABLE [dbo].[COMM_Discounts] CHECK CONSTRAINT [FK_COMM_Discounts_COMM_PricingTypes]
	

	ALTER TABLE [dbo].[COMM_Discounts]  WITH CHECK ADD  CONSTRAINT [FK_COMM_Discounts_COMM_ProductCategories] FOREIGN KEY([CategoryID])
	REFERENCES [dbo].[COMM_ProductCategories] ([ProductCategoryID])
	

	ALTER TABLE [dbo].[COMM_Discounts] CHECK CONSTRAINT [FK_COMM_Discounts_COMM_ProductCategories]
	

	ALTER TABLE [dbo].[COMM_Discounts]  WITH CHECK ADD  CONSTRAINT [FK_COMM_Discounts_COMM_Products] FOREIGN KEY([ProductID])
	REFERENCES [dbo].[COMM_Products] ([ProductID])
	

	ALTER TABLE [dbo].[COMM_Discounts] CHECK CONSTRAINT [FK_COMM_Discounts_COMM_Products]
	

	ALTER TABLE [dbo].[COMM_Discounts]  WITH CHECK ADD  CONSTRAINT [FK_COMM_Discounts_COMM_Products1] FOREIGN KEY([ProductIdDiscount])
	REFERENCES [dbo].[COMM_Products] ([ProductID])
	

	ALTER TABLE [dbo].[COMM_Discounts] CHECK CONSTRAINT [FK_COMM_Discounts_COMM_Products1]
	



	ALTER TABLE [dbo].[COMM_Discounts]  WITH CHECK ADD  CONSTRAINT [FK_COMM_Discounts_COMM_PriceLists] FOREIGN KEY([PriceListID])
	REFERENCES [dbo].[COMM_PriceLists] ([PriceListId])
	

	ALTER TABLE [dbo].[COMM_Discounts] CHECK CONSTRAINT [FK_COMM_Discounts_COMM_PriceLists]

	CREATE UNIQUE INDEX IDX_COMM_Discounts_DiscountCode ON COMM_Discounts(DiscountCode);   
END
