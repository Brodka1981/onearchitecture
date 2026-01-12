USE [ArubaCommSys]
GO

IF NOT EXISTS (SELECT * FROM [dbo].[COMM_Discounts] WHERE [DiscountCode] = 'SPID_IDENTIFICATION_DEVISU_ONLINE_DISC')
	BEGIN
		INSERT INTO [dbo].[COMM_Discounts]
				   ([DiscountCode]
				   ,[DiscountDescription]
				   ,[BrandID]
				   ,[PriceListID]
				   ,[ProductID]
				   ,[CategoryID]
				   ,[PricingTypeID]
				   ,[ProvisioningParameterName]
				   ,[ProvisioningParameterValueExpression]
				   ,[Context]
				   ,[FromQuantity]
				   ,[ToQuantity]
				   ,[FromDuration]
				   ,[ToDuration]
				   ,[Discount]
				   ,[DiscountRate]
				   ,[BehaviourType]
				   ,[ProductIdDiscount]
				   ,[ApplyDuration]
				   ,[ApplyQuantity]
				   ,[OrderIndex]
				   ,[ValidityBeginUtc]
				   ,[ValidityEndUtc])
			 VALUES
				   ('SPID_IDENTIFICATION_DEVISU_ONLINE_DISC'
				   ,'Discount for SPID devisu online'
				   ,2
				   ,12
				   ,1911
				   ,NULL
				   ,1
				   ,NULL
				   ,NULL
				   ,NULL
				   ,NULL
				   ,NULL
				   ,NULL
				   ,NULL
				   ,5.00
				   ,NULL
				   ,1
				   ,NULL
				   ,NULL
				   ,NULL
				   ,NULL
				   ,GETUTCDATE()
				   ,'2018-07-31 23:59:59.000')
	END
ELSE
	BEGIN
		UPDATE [dbo].[COMM_Discounts]
		   SET		 [DiscountDescription] = 'Discount for SPID devisu online'
					,[BrandID] = 2
					,[PriceListID] = 12
					,[ProductID] = 1911
					,[CategoryID] = NULL
					,[PricingTypeID] = 1
					,[ProvisioningParameterName] = NULL
					,[ProvisioningParameterValueExpression] = NULL
					,[Context] = NULL
					,[FromQuantity] = NULL
					,[ToQuantity] = NULL
					,[FromDuration] = NULL
					,[ToDuration] = NULL
					,[Discount] = 5.00
					,[DiscountRate] = NULL
					,[BehaviourType] = 1
					,[ProductIdDiscount] = NULL
					,[ApplyDuration] = NULL
					,[ApplyQuantity] = NULL
					,[OrderIndex] = NULL
					,[ValidityBeginUtc] = GETUTCDATE()
					,[ValidityEndUtc] = '2018-07-31 23:59:59.000'
			   WHERE [DiscountCode] = 'SPID_IDENTIFICATION_DEVISU_ONLINE_DISC'
	END
GO


