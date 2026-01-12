USE ArubaCommSys
GO

ALTER TABLE COMM_DISCOUNTS ALTER COLUMN DiscountRate decimal(18,6)

update COMM_Discounts SET DiscountRate = 0.028041 where discountCode like '%CONSIP%1Y%'

update COMM_Discounts SET DiscountRate = 0.125236 where discountCode like '%CONSIP%3Y%'

GO