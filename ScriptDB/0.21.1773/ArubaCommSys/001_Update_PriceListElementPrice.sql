USE ArubaCommSys
GO

DECLARE @IDProdotto int
DECLARE @IdListino int

BEGIN TRAN

select @IdListino = PriceListID from COMM_PriceLists where PriceListCode = 'DCSERVICE_22D'


select @IDProdotto = ProductID from COMM_Products WHERE ProductCode = 'AVI102_22D'

UPDATE COMM_PriceListElements Set Price = 66.90 WHERE ProductID = @IDProdotto AND PriceListID = @IdListino

select @IDProdotto = ProductID from COMM_Products WHERE ProductCode = 'STI102_22D'

UPDATE COMM_PriceListElements Set Price = 125.90 WHERE ProductID = @IDProdotto AND PriceListID = @IdListino

select @IDProdotto = ProductID from COMM_Products WHERE ProductCode = 'AVA106_22D'

UPDATE COMM_PriceListElements Set Price = 79.90 WHERE ProductID = @IDProdotto AND PriceListID = @IdListino

select @IDProdotto = ProductID from COMM_Products WHERE ProductCode = 'AVA107_22D'

UPDATE COMM_PriceListElements Set Price = 124.90 WHERE ProductID = @IDProdotto AND PriceListID = @IdListino

select @IDProdotto = ProductID from COMM_Products WHERE ProductCode = 'PRI102_22D'

UPDATE COMM_PriceListElements Set Price = 159.90 WHERE ProductID = @IDProdotto AND PriceListID = @IdListino

select @IDProdotto = ProductID from COMM_Products WHERE ProductCode = 'PRA1032_22D'

UPDATE COMM_PriceListElements Set Price = 176.90 WHERE ProductID = @IDProdotto AND PriceListID = @IdListino

COMMIT TRAN