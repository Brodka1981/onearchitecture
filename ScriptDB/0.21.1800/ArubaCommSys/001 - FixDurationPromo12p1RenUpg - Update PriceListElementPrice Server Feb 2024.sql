USE ArubaCommSys
GO

DECLARE @IDProdotto int
DECLARE @IdListino int

BEGIN TRAN

select @IdListino = PriceListID from COMM_PriceLists where PriceListCode = 'DCSERVICE_22D'


select @IDProdotto = ProductID from COMM_Products WHERE ProductCode = 'AVI102_22D'

UPDATE COMM_PriceListElements Set Price = 61.90 WHERE ProductID = @IDProdotto AND PriceListID = @IdListino

select @IDProdotto = ProductID from COMM_Products WHERE ProductCode = 'STI102_22D'

UPDATE COMM_PriceListElements Set Price = 115.90 WHERE ProductID = @IDProdotto AND PriceListID = @IdListino

select @IDProdotto = ProductID from COMM_Products WHERE ProductCode = 'AVA106_22D'

UPDATE COMM_PriceListElements Set Price = 74.90 WHERE ProductID = @IDProdotto AND PriceListID = @IdListino

select @IDProdotto = ProductID from COMM_Products WHERE ProductCode = 'AVA107_22D'

UPDATE COMM_PriceListElements Set Price = 114.90 WHERE ProductID = @IDProdotto AND PriceListID = @IdListino

select @IDProdotto = ProductID from COMM_Products WHERE ProductCode = 'PRI102_22D'

UPDATE COMM_PriceListElements Set Price = 154.90 WHERE ProductID = @IDProdotto AND PriceListID = @IdListino

select @IDProdotto = ProductID from COMM_Products WHERE ProductCode = 'PRA1032_22D'

UPDATE COMM_PriceListElements Set Price = 171.90 WHERE ProductID = @IDProdotto AND PriceListID = @IdListino

COMMIT TRAN